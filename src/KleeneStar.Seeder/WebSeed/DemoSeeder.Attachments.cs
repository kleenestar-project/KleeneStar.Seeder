using KleeneStar.Model;
using KleeneStar.Model.Entities;
using System;
using System.Linq;
using System.Text;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds downloadable evidence for pilot, company and personnel records.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Lists the downloadable evidence used by the Hamburg and Rotterdam sample trials.
        /// </summary>
        private static (string Title, Guid Author, string Name, string Type, string Description, string Body)[] SamplePilotAttachments =>
        [
            (Title: Scenarios["Incident"][0].Title, Author: SupportId, Name: "hamburg-a03-timeline.txt",
                Type: "text/plain", Description: "Service desk timeline transcribed from the reception rehearsal sheet.",
                Body: "14:02 Flag returned to the A03 station post.\r\n14:03 Tablet reconnected.\r\n14:05 Host confirmed one lap on paper.\r\n14:10 Waiting for ParadeDesk reconciliation.\r\n"),
            (Title: Scenarios["Documentation"][1].Title, Author: LinaId, Name: "felt-drop-inspection.csv",
                Type: "text/csv", Description: "Shade and seam checks for three felt drop sleeves.",
                Body: "sleeve,shade_card,seam,result\r\nBW-4024,pale-blue,intact,released\r\nBW-4025,pale-blue,intact,released\r\nBW-4026,missing,intact,held\r\n"),
            (Title: Scenarios["PurchaseOrder"][0].Title, Author: HenkId, Name: "bracken-first-consignment.csv",
                Type: "text/csv", Description: "Received quantities and evidence status for the first Rotterdam delivery.",
                Body: "consignment,received,shade_cards_received,held_sleeve\r\n1,12,11,BW-4026\r\n")
        ];

        /// <summary>
        /// Writes source documents and measurements referenced by the sample conversations.
        /// </summary>
        /// <param name="db">The database context with the pilot records and their authors.</param>
        private static void SeedAttachments(KleeneStarDbContext db)
        {
            var files = SamplePilotAttachments.Concat(new[]
            {
                (Title: Scenarios["Improvement"][0].Title, Author: NadineId, Name: "equipment-return-checklist.txt",
                    Type: "text/plain", Description: "Pilot worksheet for two equipment returns.",
                    Body: "ACME EQUIPMENT RETURN PILOT\r\nRecord the ticket reference and receiving colleague.\r\n[ ] Laptop and charger returned to Service Desk.\r\n[ ] Lab pass handed to reception.\r\n[ ] Spare kit counted with Field Operations.\r\nRecord any missing items and minutes spent following up.\r\n"),
                (Title: Scenarios["ProductNews"][4].Title, Author: MaraId, Name: "puddle-patrol-instruction-card.txt",
                    Type: "text/plain", Description: "The complete instructions for the tabletop watchdog.",
                    Body: "ACME PUDDLE PATROL\r\n1. Place an empty coaster on a flat desk.\r\n2. Stand the dog beside it.\r\n3. Press the paw button once for one wag.\r\nThe dog is a desk toy. It detects nothing and provides no security.\r\n")
            });

            var titles = files.Select(file => file.Title).ToArray();
            var objects = db.Objects.Where(obj => titles.Contains(obj.Summary)).ToLookup(obj => obj.Summary);
            var authors = db.Identities.Select(x => x.Id).ToHashSet();
            foreach (var file in files.Where(file => authors.Contains(file.Author)))
            {
                foreach (var obj in objects[file.Title])
                {
                    var id = Guid.NewGuid();
                    var content = Encoding.UTF8.GetBytes(file.Body);
                    db.Attachments.Add(new Attachment
                    {
                        Id = id,
                        ObjectId = obj.Id,
                        UploaderId = file.Author,
                        FileName = file.Name,
                        ContentType = file.Type,
                        Version = 1,
                        Size = content.LongLength,
                        StoragePath = $"attachments/{obj.Key}/{id}/{file.Name}",
                        Content = content,
                        Description = file.Description,
                        State = AttachmentState.Active,
                        Created = obj.Created.AddHours(2),
                        Updated = obj.Created.AddHours(2)
                    });
                }
            }
        }
    }
}
