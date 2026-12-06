using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Introduces the Desk Workflow Collection in ACME's company news.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// The stable title used by the launch announcement and its seed discussion.
        /// </summary>
        private const string DeskWorkflowCollectionTitle = "Meet the ACME Desk Workflow Collection";

        /// <summary>
        /// The summary of ACME Headquarters in workspace listings.
        /// </summary>
        private const string AcmeWorkspaceDescription = "ACME product news, the organisation chart and internal decisions for the company that makes playful desk objects inspired by KleeneStar.";

        /// <summary>
        /// Describes the product news and demonstration projects published by ACME.
        /// </summary>
        private const string AcmeProductNewsDescription = "ACME announcements about its physical desk products and showroom trials.";

        /// <summary>
        /// Identifies the ACME launch in fresh and earlier demonstration databases.
        /// </summary>
        private static readonly Guid DeskWorkflowCollectionId = Guid.Parse("930AA3E1-1D23-4B44-83D4-A79727D2371F");

        /// <summary>
        /// Identifies the seeded classes that publish ACME product announcements.
        /// </summary>
        private static readonly Guid AcmeProductNewsClassId = Guid.Parse("8ADCA916-65C7-48CE-AFDA-B96EC78C9853");

        /// <summary>
        /// Updates untouched company pages to describe ACME’s physical desk products.
        /// </summary>
        /// <param name="db">The database context containing an earlier ACME workspace.</param>
        private static void RefreshAcmeProductPages(KleeneStarDbContext db)
        {
            var id = Guid.Parse(AcmeWorkspaceKeyId);
            var workspace = db.Workspaces.AsNoTracking().SingleOrDefault(candidate => candidate.Id == id);
            if (workspace is null)
            {
                return;
            }

            var updates = new Dictionary<Model.Entities.Object, (string Summary, string Description)>();
            var original = new Dictionary<string, string[]>(StringComparer.Ordinal)
            {
                ["ACME organisation chart"] =
                    ["EA6F37809ADA11B652999CD4159524F6F3E4EEC4B75BD865FFD8BC7BF8DB8505", "8D31B3B03C2F3EDF613AD87B842D84D4759E272DF47DC8E1E485952EACCC255D"],
                ["The ACME standard for delightful desk objects"] =
                    ["FF4C7274A9D170F8617F2CD75517AA232A45D38C65FF38F8AB20FB22B4777BED", "EAF2976D48E30EBFED34929EC76613CBFB51B4A737CE88264FD92DDDA22C5A4B"]
            };
            var titles = original.Keys.ToArray();
            var objects = db.Objects.Where(record => record.WorkspaceId == id && record.Kind == ObjectKind.Document &&
                record.State == WorkspaceState.Active && (record.Id == workspace.HomeId || titles.Contains(record.Summary))).ToList();

            foreach (var record in objects.Where(record => record.Description is not null))
            {
                var checksum = PilotFingerprint(record.Description);
                if (record.Id == workspace.HomeId && checksum is "874C557E36A241A6D08DF8FAD0AA31CB2888E9C81B62C6075BC86AF7EACF7FDF" or
                    "2A0115472C76AE8057D6434AF41259FC8A35029031B5E7E7BF59D73A89F1795A")
                {
                    var template = WorkspaceHomes.Single(candidate => candidate.WorkspaceId == AcmeWorkspaceKeyId);
                    updates.Add(record, (record.Summary, ExpandedWorkspaceHome(template.Body, template.PageIcon)));
                }
                else if (original.TryGetValue(record.Summary, out var fingerprints) && fingerprints.Contains(checksum))
                {
                    var story = Scenarios["CorporateHandbook"].Single(story => story.Title == record.Summary);
                    updates.Add(record, (record.Summary, SeedProse(story.Lead, story.Detail, story, true, null)));
                }
            }

            if (updates.Count > 0)
            {
                ApplySeedContentUpdates(db, updates);
            }
        }

        /// <summary>
        /// Seeds or updates the physical collection’s launch, including its field values, history and discussion.
        /// </summary>
        /// <param name="db">The database context containing the ACME workspace.</param>
        private static void SeedDeskWorkflowCollection(KleeneStarDbContext db)
        {
            var cls = db.Classes.Include(candidate => candidate.Workspace)
                .SingleOrDefault(candidate => candidate.Id == AcmeProductNewsClassId);
            if (cls is null || cls.Kind != ObjectKind.Blog)
            {
                return;
            }

            if (cls.Description is "Corporate announcements for ACME's ceremonial desk products." or
                "ACME announcements for the KleeneStar portfolio and its demonstration projects.")
            {
                cls.Description = AcmeProductNewsDescription;
            }

            if (cls.Workspace.Description is "Company news, the organisation chart and internal decisions under the executive direction of Dr. Vesper Null." or
                "KleeneStar product news, the organisation chart and internal decisions for ACME, the developer and publisher of KleeneStar.")
            {
                cls.Workspace.Description = AcmeWorkspaceDescription;
            }

            var announcement = new Scenario(DeskWorkflowCollectionTitle,
                "ACME makes playful physical desk objects inspired by KleeneStar. Dr. Vesper Null introduced the Desk Workflow Collection at the Hamburg showroom. Each object turns an ordinary office ritual into a small moment of delight.",
                "Queue Carousel is a walnut and brass ticket wheel. Turn its knob to move the first of three blank tickets to the back. The next ticket is always just as blank.\n" +
                "Approval Stamp has a plum enamel collar and exactly one job. Press it onto its own ivory saucer and it leaves a little violet star. Wipe the saucer clean for the next very important approval.\n" +
                "Insight Prism is a fixed chart made of three translucent glass bars. Set it where the afternoon sun can colour the desk. The bars have no scale and never report a result.",
                "acme-desk-workflow", "A brass ticket carousel, a plum desk stamp with its saucer and a decorative glass bar chart.");
            var description = SeedProse(announcement.Lead, announcement.Detail, announcement, false, null);
            var prior = db.Objects.Include(record => record.Workspace).SingleOrDefault(record => record.Id == DeskWorkflowCollectionId);
            if (prior is not null)
            {
                RefreshDeskWorkflowAnnouncement(db, prior, description);
                return;
            }

            var keyPrefix = cls.Workspace.Key + "-";
            var reserved = db.Objects.Where(record => record.Key.StartsWith(keyPrefix)).Select(record => record.Key)
                .Concat(db.ObjectKeyAliases.Where(alias => alias.Key.StartsWith(keyPrefix)).Select(alias => alias.Key))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var position = 1005;
            while (reserved.Contains(keyPrefix + position.ToString(CultureInfo.InvariantCulture)))
            {
                position++;
            }

            var rank = db.Objects.Where(candidate => candidate.WorkspaceId == cls.WorkspaceId && candidate.SprintId == null)
                .Select(candidate => (int?)candidate.SprintRank).Max() ?? 0;
            var created = DateTime.UtcNow.AddHours(-6);
            var author = db.Identities.Any(identity => identity.Id == VesperId) ? VesperId : (Guid?)null;
            var record = new Model.Entities.Object
            {
                Id = DeskWorkflowCollectionId,
                Key = keyPrefix + position.ToString(CultureInfo.InvariantCulture),
                ClassId = cls.Id,
                WorkspaceId = cls.WorkspaceId,
                Workspace = cls.Workspace,
                Kind = ObjectKind.Blog,
                SprintRank = rank + 1,
                State = WorkspaceState.Active,
                Icon = cls.Icon,
                Summary = announcement.Title,
                Description = description,
                CreatorId = author,
                UpdaterId = author,
                Created = created,
                Updated = created.AddHours(5)
            };

            db.Objects.Add(record);
            SeedValues(db, [record]);
            SeedCommits(db, [record], db.Values.Local.Where(value => value.ObjectId == record.Id));
            SeedComments(db, [record]);
        }

        /// <summary>
        /// Replaces the original launch copy and comments when they still match the software fixture.
        /// </summary>
        /// <param name="db">The database context containing the original launch.</param>
        /// <param name="post">The tracked blog post with its workspace loaded.</param>
        /// <param name="description">The current physical product announcement.</param>
        private static void RefreshDeskWorkflowAnnouncement(KleeneStarDbContext db, Model.Entities.Object post, string description)
        {
            if (post.State != WorkspaceState.Active || post.Summary != "Meet the KleeneStar software portfolio" ||
                post.Description is null || PilotFingerprint(post.Description) != "BD8CC340B8D95661BDCC9CA89A42E28F7A1EB603C470A9037094272B0A2D3063")
            {
                return;
            }

            var updated = ApplySeedContentUpdates(db, new() { [post] = (DeskWorkflowCollectionTitle, description) });
            if (updated.Count > 0)
            {
                var earlier = new Dictionary<Guid, string[]>
                {
                    [post.Id] = "2AC4240D7A06FAC33261D48F946326FDCB2E0FBBD409477B39803FB4DF7CD666|6520743237E078B5D8363D90D6B6AD1389CD55C35274AA4E96371EC2DFE1020C|60FA0B95BD4F242501130A03B6277DEA43709AD564F6D3B9B12F26A0E5D04074|F0C55FBDDEE3662B1C734FBA0571A7A368A0E5835ADFFE1EAA65B40F5B642174".Split('|')
                };
                UpdatePilotNotes(db, updated, earlier);
            }
        }
    }
}
