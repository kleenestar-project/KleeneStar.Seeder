using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using SeedObject = KleeneStar.Model.Entities.Object;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Replaces the original ACME desk collection in existing demonstration stores.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Identifies records from the original collection by class, title and exact description fingerprint.
        /// </summary>
        private static readonly (string Class, string Title, string Fingerprint, int ScenarioIndex)[] EarlierProductRecords =
        [
            ("ProductNews", "ACME presents Status Stone, the pebble with a status",
                "0D58A27F8E58C1364A08A9E73A90D4E3D11DCED1783414342AB0C9C3088D820C", 0),
            ("ProductNews", "Meet Null Notebook Pro, now with absolutely nothing inside",
                "BD8E84D4CB9354EB2E3EB3D4603F31486675EE9128C26D58E14B3C08B2DC265D", 1),
            ("ProductNews", "QuietBell Reserve rings in a new era of silence",
                "28D18F5663568978FD912723CA70EED420750C7F915F7E1C75A5847366990658", 2),
            ("ProductNews", "LoopDesk Signature hands your paperclip right back",
                "498ECC194958EE98A708CD3981CF8B014951308706442731CB1DDD60832F9E5A", 3),
            ("CorporateDecision", "Approve the pigeon-free launch table",
                "5D113639939C631245DDAAA5D6E21A9A647073E155CADE329A3F28053C507E20", 0),
            ("CorporateDecision", "Set the office rule for silent desk bell demonstrations",
                "3523F0FD09E49E04FD0EE8F234762CA67319BF0FAB434582B496B31A4B1C55B5", 1),
            ("Improvement", "Make right and left QuietBell sample trays easy to tell apart",
                "3316EDD840F0D07F8776884F17F81E351C3D8A371B914FF0553CAEB09E23E5E8", 1)
        ];

        /// <summary>
        /// Replaces untouched launches and the records that refer to them while keeping their identifiers and history.
        /// </summary>
        /// <param name="db">The database context containing an earlier ACME demo.</param>
        private static void UpgradeAcmeProducts(KleeneStarDbContext db)
        {
            var references = EarlierProductRecords.ToDictionary(entry => entry.Title);
            var titles = references.Keys.ToArray();
            var workspaceIds = DemoWorkspaceIds;
            var updates = new Dictionary<SeedObject, (string Summary, string Description)>();
            var notesBefore = new Dictionary<Guid, IReadOnlyList<SeedNote>>();

            foreach (var record in db.Objects.Include(record => record.Class).Include(record => record.Workspace)
                .Where(record => workspaceIds.Contains(record.WorkspaceId) && record.State == WorkspaceState.Active &&
                    titles.Contains(record.Summary)).ToList())
            {
                var earlier = references[record.Summary];
                if (record.Class.Name != earlier.Class || record.Description is null ||
                    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(record.Description))) != earlier.Fingerprint)
                {
                    continue;
                }

                var current = Scenarios[earlier.Class][earlier.ScenarioIndex];
                updates.Add(record, (current.Title, SeedProse(current.Lead, current.Detail, current, false, null)));
                notesBefore.Add(record.Id, BuildSeedThread(record));
            }

            if (updates.Count > 0)
            {
                var applied = ApplySeedContentUpdates(db, updates);
                UpdateProductDiscussion(db, applied, notesBefore);
            }
        }

        /// <summary>
        /// Refreshes the untouched seed notes of the records that were updated.
        /// </summary>
        /// <param name="db">The database context containing the discussion threads.</param>
        /// <param name="updated">The records whose content was replaced.</param>
        /// <param name="earlierNotes">The original authored notes by record.</param>
        private static void UpdateProductDiscussion(KleeneStarDbContext db, List<SeedObject> updated,
            Dictionary<Guid, IReadOnlyList<SeedNote>> earlierNotes)
        {
            var ids = updated.Select(record => record.Id).ToArray();
            var comments = db.Comments.Where(comment => ids.Contains(comment.ObjectId) && comment.State == CommentState.Active)
                .Include(comment => comment.Author).ToLookup(comment => comment.ObjectId);

            foreach (var record in updated)
            {
                var replacements = earlierNotes[record.Id].Zip(BuildSeedThread(record))
                    .Where(pair => pair.First.Author == pair.Second.Author && pair.First.Body != pair.Second.Body)
                    .ToDictionary(pair => (pair.First.Author, SeedContentKey(pair.First.Body)), pair => pair.Second.Body);
                foreach (var comment in comments[record.Id])
                {
                    if (replacements.TryGetValue((comment.Author.UserName, SeedContentKey(comment.Content)), out var text))
                    {
                        comment.Content = text;
                    }
                }
            }
        }
    }
}
