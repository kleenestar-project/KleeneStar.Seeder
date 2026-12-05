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
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Populates the <c>Commit</c> and <c>Change</c> tables with a plausible history for every
        /// seeded object, so the version history dialog has a chain to show from the very first
        /// launch instead of a single entry that demonstrates nothing.
        /// </summary>
        /// <remarks>
        /// The chains are constructed backwards from the state the objects were seeded in, which
        /// is the property that matters: replaying a chain must arrive at exactly the object's
        /// current <see cref="Value"/> rows and system properties, or the history would be lying
        /// about the present. Each object therefore gets
        /// <list type="number">
        /// <item>a genesis commit carrying its full state as it would have been created —
        /// unassigned, and at the entry status of its workflow;</item>
        /// <item>a transition commit for each step from intake to its current status;</item>
        /// <item>an update commit whenever the object has an assignee.</item>
        /// </list>
        /// A commit that would carry no change is not written, so an object that was seeded
        /// unassigned and at its entry status simply has a chain of one.
        /// </remarks>
        /// <param name="db">The database context used for adding the new commits.</param>
        private static void SeedCommits(KleeneStarDbContext db)
        {
            var objects = db.Objects
                .AsNoTracking()
                .OrderBy(o => o.Created)
                .ThenBy(o => o.Key)
                .ToList();

            if (objects.Count > 0)
            {
                SeedCommits(db, objects, db.Values.AsNoTracking().ToList());
            }
        }

        /// <summary>
        /// Builds history for a supplied group of records from their current field values.
        /// </summary>
        /// <param name="db">The database context receiving the commits.</param>
        /// <param name="objects">The objects whose history is being seeded.</param>
        /// <param name="currentValues">The persisted or newly added values of those objects.</param>
        private static void SeedCommits(KleeneStarDbContext db, IReadOnlyList<Model.Entities.Object> objects, IEnumerable<Value> currentValues)
        {
            var identities = db.Identities
                .AsNoTracking()
                .ToDictionary(x => x.Id, x => x.Name);

            var fields = db.Fields
                .AsNoTracking()
                .Where(f => f.State == FieldState.Active && !f.Deprecated)
                .ToList();

            var fieldsById = fields.ToDictionary(x => x.Id, x => x);

            var valuesByObject = currentValues
                .GroupBy(x => x.ObjectId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var statusPaths = WorkflowStatusNames(db);

            foreach (var entity in objects)
            {
                var values = valuesByObject.TryGetValue(entity.Id, out var rows) ? rows : [];
                var workflowValue = values.FirstOrDefault(x =>
                    fieldsById.TryGetValue(x.FieldId, out var field) &&
                    field.FieldType == FieldType.Workflow);

                var path = statusPaths.GetValueOrDefault(entity.ClassId, []);
                var currentStatus = workflowValue is null ? -1 : Array.IndexOf(path, workflowValue.Data);
                var entryStatus = currentStatus >= 0 ? path[0] : null;

                var author = entity.CreatorId;
                var authorName = author.HasValue && identities.TryGetValue(author.Value, out var name) ? name : null;

                var number = 0;
                Guid? parent = null;

                // 1 - the genesis commit: everything the object carries, but as it would have
                // looked at creation time
                var genesis = NewCommit(entity, ref number, ref parent, CommitType.Created, author, authorName, entity.Created, null);

                AddSystemChange(genesis, "key", null, entity.Key);
                AddSystemChange(genesis, "summary", null, entity.Summary);
                AddSystemChange(genesis, "description", null, entity.Description);
                AddSystemChange(genesis, "state", null, entity.State.ToString());
                AddSystemChange(genesis, "kind", null, entity.Kind);
                AddSystemChange(genesis, "parent", null, entity.ParentId?.ToString());
                AddSystemChange(genesis, "sprint", null, entity.SprintId?.ToString());
                AddSystemChange(genesis, "storypoints", null, entity.StoryPoints?.ToString(CultureInfo.InvariantCulture));

                foreach (var value in values.OrderBy(x => fieldsById.TryGetValue(x.FieldId, out var f) ? f.Name : string.Empty))
                {
                    if (!fieldsById.TryGetValue(value.FieldId, out var field))
                    {
                        continue;
                    }

                    // the workflow field starts at the entry status; the transition below moves
                    // it to where the object actually stands
                    var initial = value == workflowValue && entryStatus is not null ? entryStatus : value.Data;

                    AddFieldChange(genesis, field, null, initial);
                }

                db.Commits.Add(genesis);

                // each transition follows the next allowed edge toward the current status
                for (var i = 1; i <= currentStatus; i++)
                {
                    var transition = NewCommit(entity, ref number, ref parent, CommitType.Transitioned,
                        author, authorName, Later(entity, i), null);
                    AddFieldChange(transition, fieldsById[workflowValue.FieldId], path[i - 1], path[i]);
                    db.Commits.Add(transition);
                }

                // 3 - the edit that put the object in someone's hands
                if (entity.AssigneeId.HasValue)
                {
                    var assignedBy = entity.UpdaterId ?? author;
                    var assignedByName = assignedBy.HasValue && identities.TryGetValue(assignedBy.Value, out var updater) ? updater : null;

                    var assignment = NewCommit(entity, ref number, ref parent, CommitType.Updated, assignedBy, assignedByName, Later(entity, Math.Max(0, currentStatus) + 1), null);

                    AddSystemChange(assignment, "assignee", null, entity.AssigneeId.Value.ToString());

                    db.Commits.Add(assignment);
                }
            }
        }

        /// <summary>
        /// Creates the next commit of an object's chain, advancing the running number and the
        /// predecessor the caller carries.
        /// </summary>
        /// <param name="entity">The object the chain belongs to.</param>
        /// <param name="number">The running revision number.</param>
        /// <param name="parent">The running predecessor id.</param>
        /// <param name="type">The action the commit records.</param>
        /// <param name="authorId">The author id.</param>
        /// <param name="authorName">The author name snapshot.</param>
        /// <param name="timestamp">The commit timestamp.</param>
        /// <param name="message">The commit message.</param>
        /// <returns>The commit.</returns>
        private static Commit NewCommit(Model.Entities.Object entity, ref int number, ref Guid? parent, CommitType type, Guid? authorId, string authorName, DateTime timestamp, string message)
        {
            var commit = new Commit
            {
                ObjectId = entity.Id,
                ObjectKey = entity.Key,
                ParentId = parent,
                Number = ++number,
                Type = type,
                CreatedById = authorId,
                CreatedByName = authorName,
                Created = timestamp,
                Updated = timestamp,
                Message = message,
                Changes = []
            };

            parent = commit.Id;

            return commit;
        }

        /// <summary>
        /// Appends a change describing a system property of the object, skipping the entry when
        /// the property never held anything.
        /// </summary>
        /// <param name="commit">The commit the change is appended to.</param>
        /// <param name="name">The property name.</param>
        /// <param name="oldValue">The value before.</param>
        /// <param name="newValue">The value after.</param>
        private static void AddSystemChange(Commit commit, string name, string oldValue, string newValue)
        {
            if (string.Equals(oldValue, newValue, StringComparison.Ordinal))
            {
                return;
            }

            commit.Changes.Add(new Change
            {
                CommitId = commit.Id,
                Name = name,
                OldValue = oldValue,
                NewValue = newValue,
                Ordinal = commit.Changes.Count
            });
        }

        /// <summary>
        /// Appends a change describing a class field of the object, skipping the entry when the
        /// field never held anything.
        /// </summary>
        /// <param name="commit">The commit the change is appended to.</param>
        /// <param name="field">The field.</param>
        /// <param name="oldValue">The payload before.</param>
        /// <param name="newValue">The payload after.</param>
        private static void AddFieldChange(Commit commit, Field field, string oldValue, string newValue)
        {
            if (string.Equals(oldValue, newValue, StringComparison.Ordinal))
            {
                return;
            }

            commit.Changes.Add(new Change
            {
                CommitId = commit.Id,
                FieldId = field.Id,
                Name = field.Name,
                OldValue = oldValue,
                NewValue = newValue,
                Ordinal = commit.Changes.Count
            });
        }

        /// <summary>
        /// Returns a timestamp a number of hours after the object was created, never later than
        /// the object's own last-updated stamp, so a seeded chain cannot claim to have changed an
        /// object after the object says it last changed.
        /// </summary>
        /// <param name="entity">The object.</param>
        /// <param name="hours">The offset in hours.</param>
        /// <returns>The timestamp.</returns>
        private static DateTime Later(Model.Entities.Object entity, int hours)
        {
            var candidate = entity.Created.AddHours(hours);

            return entity.Updated > entity.Created && candidate > entity.Updated
                ? entity.Updated
                : candidate;
        }
    }
}
