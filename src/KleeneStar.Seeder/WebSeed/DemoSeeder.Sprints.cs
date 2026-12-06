using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds demo <see cref="Sprint"/> iterations for every workspace and commits a
    /// share of each workspace's objects to them, so the Scrum backlog and sprint
    /// views are populated from the very first launch.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Story-point scale used to estimate the seeded objects, applied round-robin.
        /// </summary>
        private static readonly int[] _storyPointScale = [1, 2, 3, 5, 8, 13];

        /// <summary>
        /// Creates one completed, one active and one planned sprint per workspace and
        /// distributes the workspace's objects across the completed sprint, the active
        /// sprint and the product backlog. Ranks are dense and 1-based per group;
        /// most objects receive a story-point estimate, every fifth is left
        /// unestimated so the UI also shows the empty state.
        /// </summary>
        /// <param name="db">The database context. Cannot be null.</param>
        private static void SeedSprints(KleeneStarDbContext db)
        {
            var now = DateTime.UtcNow;
            var today = now.Date;

            foreach (var workspace in db.Workspaces.AsNoTracking().ToList())
            {
                var completed = new Sprint
                {
                    Id = Guid.NewGuid(),
                    Name = "Sprint 1",
                    Goal = $"Foundation work for {workspace.Name}.",
                    State = SprintState.Completed,
                    Start = today.AddDays(-28),
                    End = today.AddDays(-14),
                    Capacity = 40,
                    WorkspaceId = workspace.Id,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                };

                var active = new Sprint
                {
                    Id = Guid.NewGuid(),
                    Name = "Sprint 2",
                    Goal = $"Deliver the current iteration of {workspace.Name}.",
                    State = SprintState.Active,
                    Start = today.AddDays(-7),
                    End = today.AddDays(7),
                    Capacity = 40,
                    WorkspaceId = workspace.Id,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                };

                var planned = new Sprint
                {
                    Id = Guid.NewGuid(),
                    Name = "Sprint 3",
                    Goal = $"Prepare the next increment of {workspace.Name}.",
                    State = SprintState.Planned,
                    Start = today.AddDays(7),
                    End = today.AddDays(21),
                    Capacity = 40,
                    WorkspaceId = workspace.Id,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                };

                db.Sprints.Add(completed);
                db.Sprints.Add(active);
                db.Sprints.Add(planned);

                // deterministic distribution: the first fifth of the objects went into
                // the completed sprint, the next third runs in the active sprint, the
                // rest waits in the product backlog
                var objects = db.Objects
                    .Where(x => x.WorkspaceId == workspace.Id)
                    .OrderBy(x => x.Key)
                    .ToList();

                var completedCount = objects.Count / 5;
                var activeCount = objects.Count / 3;

                var completedRank = 0;
                var activeRank = 0;
                var backlogRank = 0;

                for (var i = 0; i < objects.Count; i++)
                {
                    var entity = objects[i];

                    if (i < completedCount)
                    {
                        entity.SprintId = completed.Id;
                        entity.SprintRank = ++completedRank;
                    }
                    else if (i < completedCount + activeCount)
                    {
                        entity.SprintId = active.Id;
                        entity.SprintRank = ++activeRank;
                    }
                    else
                    {
                        entity.SprintId = null;
                        entity.SprintRank = ++backlogRank;
                    }

                    entity.StoryPoints = i % 5 == 4
                        ? null
                        : _storyPointScale[i % _storyPointScale.Length];
                }

                // issues only: documents and blog posts keep the dates their own seed gave them
                DateSprintHistory(db, completed, [.. objects.Take(completedCount).Where(x => x.Kind == ObjectKind.Issue)], now);
                DateSprintHistory(db, active, [.. objects.Skip(completedCount).Take(activeCount).Where(x => x.Kind == ObjectKind.Issue)], now);
            }
        }

        /// <summary>
        /// Moves the seeded history of a sprint's objects into the sprint: each object was
        /// created the day before the sprint started, and its transitions happened one after
        /// another across the days of the sprint that have passed.
        /// </summary>
        /// <remarks>
        /// The commit chains are written at seeding time, so without this every object of the
        /// active sprint would have reached its status in the same moment and the measured
        /// burndown would drop once, today. Only timestamps move; the chains, their order and
        /// what they replay to stay as they are.
        /// </remarks>
        /// <param name="db">The database context.</param>
        /// <param name="sprint">The sprint.</param>
        /// <param name="objects">The objects of the sprint, in rank order.</param>
        /// <param name="now">The moment of seeding.</param>
        private static void DateSprintHistory(KleeneStarDbContext db, Sprint sprint, IReadOnlyList<Model.Entities.Object> objects, DateTime now)
        {
            if (objects.Count == 0 || sprint.Start is not DateTime start)
            {
                return;
            }

            var until = sprint.End is DateTime end && end < now ? end : now.AddHours(-1);
            var span = until - start;

            if (span <= TimeSpan.Zero)
            {
                return;
            }

            var ids = objects.Select(x => x.Id).ToList();
            var commits = db.Commits
                .Where(x => ids.Contains(x.ObjectId))
                .ToList()
                .GroupBy(x => x.ObjectId)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Number).ToList());

            for (var i = 0; i < objects.Count; i++)
            {
                var entity = objects[i];
                var created = start.AddDays(-1).AddMinutes(i * 7);

                // the transition of the i-th object lands at its share of the sprint so far
                var moved = start + span * ((i + 1d) / (objects.Count + 1d));

                if (entity.Created > created)
                {
                    entity.Created = created;
                }

                if (!commits.TryGetValue(entity.Id, out var chain))
                {
                    continue;
                }

                var hasTransition = chain.Any(commit => commit.Type == CommitType.Transitioned);
                foreach (var commit in chain)
                {
                    var at = commit.Type switch
                    {
                        CommitType.Created => entity.Created,
                        CommitType.Transitioned => moved.AddSeconds(commit.Number),
                        _ when hasTransition => moved.AddSeconds(commit.Number),
                        _ => entity.Created.AddHours(2)
                    };

                    commit.Created = at;
                    commit.Updated = at;
                }
            }
        }
    }
}
