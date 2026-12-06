using KleeneStar.Model;
using KleeneStar.Model.Entities;
using System;
using System.Linq;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Grants workspace access and restricts staffing and commercial records to their teams.
        /// </summary>
        /// <remarks>
        /// The referencing groups and workspaces must already exist. The service desk retains
        /// the normal workspace profiles so the portal can validate external requests.
        /// </remarks>
        /// <param name="db">The database context. Cannot be null.</param>
        private static void SeedWorkspacePermissions(KleeneStarDbContext db)
        {
            var groups = db.Groups.Select(x => x.Id).ToHashSet();
            var created = DateTime.UtcNow;

            foreach (var workspace in db.Workspaces.ToList())
            {
                var editor = RestrictedWorkspaceTeam(workspace.Key) ?? Group.AuthenticatedId;
                foreach (var (groupId, policy) in WorkspacePermissionDefaults.Grants)
                {
                    var assignee = groupId == Group.AuthenticatedId ? editor : groupId;
                    if (!groups.Contains(assignee))
                    {
                        continue;
                    }

                    db.PermissionAssignments.Add(new PermissionAssignment(Guid.NewGuid())
                    {
                        Scope = WorkspacePermissionDefaults.Scope,
                        ScopeId = workspace.Id.ToString(),
                        GroupId = assignee,
                        Policy = policy,
                        Created = created
                    });
                }
            }
        }

        /// <summary>
        /// Returns the responsible team for workspaces restricted to a department.
        /// </summary>
        /// <param name="key">The workspace key.</param>
        /// <returns>The team identifier, or <see langword="null"/> for shared workspaces.</returns>
        private static Guid? RestrictedWorkspaceTeam(string key) => key switch
        {
            "FIN" or "PROC" => FinanceTeamId,
            "HR" => PeopleTeamId,
            _ => null
        };
    }
}
