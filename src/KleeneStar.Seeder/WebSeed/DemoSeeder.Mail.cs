using KleeneStar.Core.WebControl;
using KleeneStar.Model;
using KleeneStar.Model.Entities;
using System;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>The mail intake of the service desk.</summary>
        private static readonly Guid DemoMailInboxId = Guid.Parse("5E0A1B7C-2D34-4F58-9A61-7C8D9E0F1A2B");

        /// <summary>
        /// Adds a mail intake of the service desk (incidents) with a mapping and a log of received
        /// mails: one that became an incident, a reply that became its comment, and mails that were
        /// refused or left out and can be processed again. Nothing is waiting, so no mailbox is
        /// needed.
        /// </summary>
        /// <param name="db">The database context to seed. Cannot be null.</param>
        private static void SeedMailIntake(KleeneStarDbContext db)
        {
            var workspaceId = Guid.Parse("F027A791-4219-4B1D-BA7C-2E7757091AAA"); // SD
            var classId = Guid.Parse("D16D1B15-C83F-4489-9B1F-CCC46855D619"); // Incident
            var issue = db.Objects
                .Where(x => x.WorkspaceId == workspaceId && x.ClassId == classId && x.CreatorId != null)
                // the reply adds a comment: the quietest thread takes it
                .OrderBy(x => db.Comments.Count(c => c.ObjectId == x.Id))
                .ThenBy(x => x.Key)
                .FirstOrDefault();

            if (issue is null)
            {
                return;
            }

            var reporter = db.Identities.Where(x => x.Id == issue.CreatorId).Select(x => x.Email).FirstOrDefault()
                ?? "reporter@example.com";
            var now = DateTime.UtcNow;

            db.MailInboxes.Add(new MailInbox
            {
                Id = DemoMailInboxId,
                WorkspaceId = workspaceId,
                ClassId = classId,
                Name = "Service desk",
                Folder = "INBOX",
                Address = "servicedesk@example.com",
                AcceptUnknown = false,
                Enabled = true,
                OwnerId = KleeneStarDbSeeder.AdministratorId,
                Mapping = DemoMailMapping(),
                Created = now,
                Updated = now
            });

            var commentId = Guid.Parse("6F1B2C8D-3E45-4069-AB72-8D9E0F1A2B3C");

            db.Comments.Add(new Comment(commentId)
            {
                ObjectId = issue.Id,
                AuthorId = issue.CreatorId.Value,
                Content = ProseText.ToDocument("It still happens after the restart. I can send the log if that helps."),
                Visibility = CommentVisibility.Public,
                Created = now.AddHours(-2),
                Updated = now.AddHours(-2)
            });

            void add(string id, string sender, string subject, string body, InboundMailState state, string reason, int hoursAgo, Guid? objectId = null, Guid? comment = null)
            {
                var messageId = $"<demo-{id}@example.com>";
                var raw = $"From: {sender}\r\nTo: servicedesk@example.com\r\nSubject: {subject}\r\nMessage-ID: {messageId}\r\n\r\n{body}\r\n";
                var received = now.AddHours(-hoursAgo);

                db.InboundMails.Add(new InboundMail
                {
                    Id = Guid.Parse(id),
                    MessageId = messageId,
                    Folder = "INBOX",
                    Sender = sender,
                    Subject = subject,
                    // a processed mail keeps no source, as after the worker
                    Raw = state == InboundMailState.Processed ? null : Encoding.UTF8.GetBytes(raw),
                    State = state,
                    Reason = reason,
                    InboxId = DemoMailInboxId,
                    ObjectId = objectId,
                    CommentId = comment,
                    NextAttempt = received,
                    Received = received
                });
            }

            add("7A2C3D9E-4F56-417A-BC83-9E0F1A2B3C01", reporter, issue.Summary, "Please have a look.", InboundMailState.Processed, null, 26, issue.Id);
            add("7A2C3D9E-4F56-417A-BC83-9E0F1A2B3C02", reporter, $"Re: [{issue.Key}] {issue.Summary}", "It still happens after the restart.", InboundMailState.Processed, null, 2, issue.Id, commentId);
            add("7A2C3D9E-4F56-417A-BC83-9E0F1A2B3C03", "jordan.blake@example.net", "Urgent: VPN connection fails", "Nobody in our office can connect this morning.", InboundMailState.Rejected, "unknown", 5);
            add("7A2C3D9E-4F56-417A-BC83-9E0F1A2B3C04", reporter, "Newsletter: hardware offers this month", "New docking stations and monitors.", InboundMailState.Ignored, "skipped: Newsletters create no incident.", 9);
            add("7A2C3D9E-4F56-417A-BC83-9E0F1A2B3C05", "noreply@example.org", "Out of office", "I am away until Monday.", InboundMailState.Ignored, "automatic", 20);
        }

        /// <summary>
        /// The mapping of the demo intake: newsletters are left out, urgent mails are marked in
        /// the summary, everything else comes from subject and text.
        /// </summary>
        private static string DemoMailMapping()
        {
            static JsonObject block(string type, JsonObject fields, params JsonNode[] branches) =>
                new() { ["type"] = type, ["fields"] = fields, ["branches"] = new JsonArray(branches) };

            static JsonObject when(string operation, string value, JsonNode body) => new()
            {
                ["key"] = "if",
                ["fields"] = new JsonObject
                {
                    ["condition"] = new JsonObject
                    {
                        ["mode"] = "rules",
                        ["match"] = "all",
                        ["rules"] = new JsonArray(new JsonObject { ["left"] = "row.subject", ["operator"] = operation, ["right"] = value }),
                        ["expression"] = string.Empty
                    }
                },
                ["blocks"] = new JsonArray(body)
            };

            return new JsonArray
            (
                block("if", [], when("startswith", "Newsletter", block("skip", new JsonObject { ["message"] = "Newsletters create no incident." }))),
                block("assign", new JsonObject { ["target"] = "summary", ["column"] = "subject", ["fallback"] = string.Empty }),
                block("assign", new JsonObject { ["target"] = "description", ["column"] = "text", ["fallback"] = string.Empty }),
                block("if", [], when("contains", "urgent", block("compose", new JsonObject { ["target"] = "summary", ["value"] = "[Urgent] {{row.subject}}" })))
            ).ToJsonString();
        }
    }
}
