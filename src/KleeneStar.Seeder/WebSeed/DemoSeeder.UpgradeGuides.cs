using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using SeedObject = KleeneStar.Model.Entities.Object;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Brings untouched prose fixtures forward to the expanded guide format.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Expands the original demo descriptions without changing edited documents or active drafts.
        /// </summary>
        /// <param name="db">The database context containing an existing demo.</param>
        private static void UpgradeSeedGuides(KleeneStarDbContext db)
        {
            var guides = GuideSections.Keys.ToArray();
            var workspaceIds = DemoWorkspaceIds;
            var updates = new Dictionary<SeedObject, (string Summary, string Description)>();

            foreach (var guide in db.Objects.Include(record => record.Class)
                .Where(record => workspaceIds.Contains(record.WorkspaceId) && record.Kind == ObjectKind.Document &&
                    record.State == WorkspaceState.Active && guides.Contains(record.Summary))
                .ToList())
            {
                if (guide.Class.Renderer is not (null or "" or ObjectRenderer.Prose) ||
                    !Scenarios.TryGetValue(guide.Class.Name, out var scenarios))
                {
                    continue;
                }

                var story = scenarios.FirstOrDefault(candidate => candidate.Title == guide.Summary);
                if (story is null)
                {
                    continue;
                }

                var expanded = SeedProse(story.Lead, story.Detail, story, true, null);
                if (guide.Description != expanded &&
                    (MatchesOriginalGuide(guide.Description, story) || MatchesEarlierExpandedGuide(guide.Description, expanded, story)))
                {
                    updates.Add(guide, (guide.Summary, expanded));
                }
            }

            var homeTemplates = WorkspaceHomes.ToDictionary(template => Guid.Parse(template.WorkspaceId));
            var homeWorkspaceIds = homeTemplates.Keys.ToArray();
            var homes = db.Workspaces.AsNoTracking()
                .Where(workspace => homeWorkspaceIds.Contains(workspace.Id) && workspace.HomeId.HasValue)
                .Select(workspace => new { workspace.Id, HomeId = workspace.HomeId.Value })
                .ToDictionary(workspace => workspace.HomeId, workspace => workspace.Id);
            var homeIds = homes.Keys.ToArray();

            foreach (var home in db.Objects.Where(record => homeIds.Contains(record.Id) && record.Kind == ObjectKind.Document).ToList())
            {
                var template = homeTemplates[homes[home.Id]];
                var formerBody = template.Body.Replace(AcmeWelcome, EarlierAcmeWelcome, StringComparison.Ordinal);
                var former = new[] { template.Body, formerBody }
                    .Concat(template.PageIcon == "page-acme" ? [ExpandedWorkspaceHome(formerBody, template.PageIcon)] : []);
                if (former.Any(body => SameSeedContent(home.Description, SeedDocument(body))))
                {
                    var expanded = SeedDocument(ExpandedWorkspaceHome(template.Body, template.PageIcon));
                    if (!SameSeedContent(home.Description, expanded))
                    {
                        updates.TryAdd(home, (home.Summary, expanded));
                    }
                }
            }

            if (updates.Count > 0)
            {
                ApplySeedContentUpdates(db, updates);
            }
        }

        /// <summary>
        /// Recognises the original persisted editor payload, including the first chart illustration caption.
        /// </summary>
        /// <param name="description">The current description in the store.</param>
        /// <param name="story">The authored guide and its current image metadata.</param>
        /// <returns>Whether an earlier seed generated the description exactly.</returns>
        private static bool MatchesOriginalGuide(string description, Scenario story)
        {
            if (description == SeedProse(story.Lead, story.Detail, story, true, null, legacyGuide: true))
            {
                return true;
            }

            if (story.Image != "acme-organisation.svg")
            {
                return false;
            }

            var earlier = story with
            {
                Alt = "Dr. Vesper Null leads six departments: HR Ingrid Falk, SD Owen van Dijk, DEV Ravi Mehta, FIN Henk Bakker, PROD Mara Voss and PROC Willem Smit."
            };
            return description == SeedProse(earlier.Lead, earlier.Detail, earlier, true, null, legacyGuide: true);
        }

        /// <summary>
        /// Checks eligible expanded handbook pages against their earlier seeded text.
        /// </summary>
        /// <param name="description">The current description in the store.</param>
        /// <param name="expanded">The updated handbook document.</param>
        /// <param name="story">The guide and its title.</param>
        /// <returns>Whether the earlier seeded document is still in place.</returns>
        private static bool MatchesEarlierExpandedGuide(string description, string expanded, Scenario story)
        {
            var (current, earlier) = story.Title switch
            {
                "ACME organisation chart" => (ExecutiveGuideIntroduction, EarlierExecutiveGuideIntroduction),
                "The ACME standard for delightful desk objects" => (DeskProductExpectations, EarlierDeskProductExpectations),
                _ => (null, null)
            };

            return current is not null && description == expanded.Replace(
                ProseBlock("p", current).ToJsonString(), ProseBlock("p", earlier).ToJsonString(), StringComparison.Ordinal);
        }

        /// <summary>
        /// Updates eligible seed records and appends the changes to existing revision chains.
        /// </summary>
        /// <param name="db">The database context containing the draft, value and commit rows.</param>
        /// <param name="updates">The replacement summaries and descriptions by tracked record.</param>
        /// <param name="fieldUpdates">The optional authored form values to update in the same commit, keyed by value identifier.</param>
        /// <returns>The records that received the content update.</returns>
        private static List<SeedObject> ApplySeedContentUpdates(
            KleeneStarDbContext db, Dictionary<SeedObject, (string Summary, string Description)> updates,
            Dictionary<Guid, string> fieldUpdates = null)
        {
            var ids = updates.Keys.Select(record => record.Id).ToArray();
            var editing = db.ObjectDrafts.Where(draft => ids.Contains(draft.ObjectId)).Select(draft => draft.ObjectId).ToHashSet();
            var fieldIds = fieldUpdates?.Keys.ToArray() ?? [];
            var valuesByRecord = db.Values.Include(value => value.Field)
                .Where(value => ids.Contains(value.ObjectId) && (value.Field.Name == "Description" || fieldIds.Contains(value.Id)))
                .ToLookup(value => value.ObjectId);
            var heads = db.Commits.AsNoTracking().Where(commit => ids.Contains(commit.ObjectId)).ToList()
                .GroupBy(commit => commit.ObjectId)
                .ToDictionary(chain => chain.Key, chain => chain.MaxBy(commit => commit.Number));

            var now = DateTime.UtcNow;
            var applied = new List<SeedObject>();
            foreach (var (record, replacement) in updates)
            {
                var previous = record.Description;
                var values = valuesByRecord[record.Id];
                if (editing.Contains(record.Id) || values.Any(value => value.Field.Name == "Description" && value.Data != previous))
                {
                    continue;
                }

                var previousSummary = record.Summary;
                record.Summary = replacement.Summary;
                record.Description = replacement.Description;
                record.Updated = now;
                applied.Add(record);
                var head = heads.GetValueOrDefault(record.Id);
                Commit commit = null;
                if (head is not null)
                {
                    var number = head.Number;
                    Guid? parent = head.Id;
                    commit = NewCommit(record, ref number, ref parent, CommitType.Updated, null, "ACME demo seed",
                        now, "Updated the original demo content.");
                    AddSystemChange(commit, "summary", previousSummary, replacement.Summary);
                    AddSystemChange(commit, "description", previous, replacement.Description);
                    db.Commits.Add(commit);
                }

                foreach (var value in values)
                {
                    var oldValue = value.Data;
                    value.Data = value.Field.Name == "Description" ? replacement.Description : fieldUpdates[value.Id];
                    value.Updated = now;
                    if (commit is not null)
                    {
                        AddFieldChange(commit, value.Field, oldValue, value.Data);
                    }
                }
            }
            return applied;
        }
    }
}
