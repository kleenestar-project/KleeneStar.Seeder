using KleeneStar.Model;
using KleeneStar.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Adds the default insights - each with the objects of one demo workspace, its
        /// dashboard and a set of tabs - to the specified database context if none exist.
        /// </summary>
        /// <param name="db">
        /// The database context to which the default insights will be added. Cannot be null.
        /// </param>
        private static void SeedInsights(KleeneStarDbContext db)
        {
            // the demo insights are the administrator's own, so they show in the sidebar's group
            var creatorId = db.Identities.Where(x => x.UserName == "admin").Select(x => (Guid?)x.Id).FirstOrDefault();

            void add(string id, string name, string description, string iconName, string query, string[] views,
             IEnumerable<DashboardColumn> columns, params string[] categories)
            {
                AttachWidgetsToColumns(columns);

                var insightId = Guid.Parse(id);

                db.Insights.Add(new Insight
                {
                    Id = insightId,
                    Name = name,
                    Type = Insight.DashboardType,
                    Query = query,
                    Description = description,
                    Icon = SeedCatalogIcon(iconName),
                    State = InsightState.Active,
                    CreatorId = creatorId,
                    Categories = [.. db.Categories.Where(x => categories.Contains(x.Name))],
                    Columns = [.. columns],
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                });

                SeedInsightViews(db, insightId, views);
                var dashboardView = db.InsightViews.Local.Single(x => x.InsightId == insightId && x.ViewType == InsightViewTypes.Dashboard);
                foreach (var column in columns)
                {
                    column.ViewId = dashboardView.Id;
                }
            }

            add
            (
                "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
                "Operations Overview",
                "Dashboard for monitoring key operational metrics and service health.",
                "insight-operations",
                "Workspace.Key = \"SD\"",
                [InsightViewTypes.Dashboard, InsightViewTypes.Objects, InsightViewTypes.Kanban, InsightViewTypes.Calendar, InsightViewTypes.Reports],
                [
                    new DashboardColumn
                    {
                        Id = Guid.Parse("6571C4F5-242C-42AD-B113-8315C5E2ABBC"),
                        Name = "Service Health",
                        Size = "33%"
                    },
                    new DashboardColumn
                    {
                        Id = Guid.Parse("E718AB7C-D08E-47F1-B752-B6B656D97629"),
                        Name = "Incident Overview",
                        Size = "33%"
                    },
                    new DashboardColumn
                    {
                        Id = Guid.Parse("7C0CC089-B28F-441A-97A0-0086487BA790"),
                        Name = "Support Queue",
                        Size = "33%"
                    }
                ],
                "Operations", "Support"
            );

            add
            (
                "B2C3D4E5-F6A7-8901-BCDE-F12345678901",
                "Engineering Insights",
                "Dashboard for tracking development progress, build pipelines, and code quality.",
                "insight-engineering",
                "Workspace.Key = \"DEV\" OR Workspace.Key = \"DEVSW\" OR Workspace.Key = \"DEVPLAT\" OR Workspace.Key = \"DEVQA\"",
                [InsightViewTypes.Dashboard, InsightViewTypes.Objects, InsightViewTypes.Kanban, InsightViewTypes.Scrum, InsightViewTypes.Gantt, InsightViewTypes.Reports],
                [
                    new DashboardColumn
                    {
                        Id = Guid.Parse("8C36D96D-ED6C-40E4-85B8-86493429C7F9"),
                        Name = "Build Pipelines",
                        Size = "33%"
                    },
                    new DashboardColumn
                    {
                        Id = Guid.Parse("5CC6F5FF-0284-48C4-AACA-D0D704B4DBB2"),
                        Name = "Code Quality",
                        Size = "33%"
                    },
                    new DashboardColumn
                    {
                        Id = Guid.Parse("2A039595-787D-429C-B4AE-126603FBDB55"),
                        Name = "Open Issues",
                        Size = "33%"
                    }
                ],
                "Engineering", "Development"
            );

            add
            (
                "C3D4E5F6-A7B8-9012-CDEF-123456789012",
                "Finance Summary",
                "Dashboard for visualizing budget, costs, and financial KPIs.",
                "insight-finance",
                "Workspace.Key = \"FIN\"",
                [InsightViewTypes.Dashboard, InsightViewTypes.Objects, InsightViewTypes.Calendar, InsightViewTypes.Reports],
                [
                    new DashboardColumn
                    {
                        Id = Guid.Parse("795F7E25-D6CE-4309-A6B7-2B31A36163A5"),
                        Name = "Budget Overview",
                        Size = "33%"
                    },
                    new DashboardColumn
                    {
                        Id = Guid.Parse("ABF4E0E7-F4E6-4FFE-9713-7F6F4F47B250"),
                        Name = "Cost Centers",
                        Size = "33%"
                    },
                    new DashboardColumn
                    {
                        Id = Guid.Parse("E9D9634B-A2CD-4650-BA07-8428EA64333C"),
                        Name = "KPIs",
                        Size = "33%"
                    }
                ],
                "Finance"
            );
        }

        /// <summary>
        /// Adds the tabs of a seeded insight, in the order given, each named after its type.
        /// </summary>
        /// <remarks>
        /// The ids are derived from the insight and the type, so a seeded tab has the same id in
        /// every installation - the way the seeded workspace views do.
        /// </remarks>
        /// <param name="db">The database context.</param>
        /// <param name="insightId">The insight the tabs belong to.</param>
        /// <param name="types">The view type keys, in tab order.</param>
        private static void SeedInsightViews(KleeneStarDbContext db, Guid insightId, IReadOnlyList<string> types)
        {
            for (var i = 0; i < types.Count; i++)
            {
                var type = types[i];
                var seed = System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes($"{insightId:N}:{type}"));

                db.InsightViews.Add(new InsightView(new Guid(seed))
                {
                    Name = InsightViewName(type),
                    ViewType = type,
                    Order = i,
                    State = ObjectViewState.Active,
                    InsightId = insightId,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                });
            }
        }

        /// <summary>
        /// Returns the name a seeded tab of a view type carries.
        /// </summary>
        /// <param name="type">The view type key.</param>
        /// <returns>The tab name.</returns>
        private static string InsightViewName(string type)
        {
            return type switch
            {
                InsightViewTypes.Objects => "Objects",
                InsightViewTypes.Dashboard => "Dashboard",
                InsightViewTypes.Kanban => "Kanban",
                InsightViewTypes.Scrum => "Scrum",
                InsightViewTypes.Gantt => "Gantt",
                InsightViewTypes.Calendar => "Calendar",
                InsightViewTypes.Reports => "Reports",
                _ => type
            };
        }

        /// <summary>
        /// Creates the widgets of a seeded dashboard column: the core's widgets
        /// (<c>kleenestar.core:WebDashboard/Widgets</c>), computed within the insight's objects.
        /// </summary>
        /// <remarks>
        /// The ids are derived from the column and the position, so a seeded widget has the same
        /// id in every installation. The settings are stored as the client writes them: a JSON
        /// object of texts.
        /// </remarks>
        /// <param name="column">The column.</param>
        /// <returns>The widgets, in their order.</returns>
        private static List<Widget> CreateWidgetsForColumn(DashboardColumn column)
        {
            const string issues = "Kind = \"issue\"";

            (string Name, string Type, string Params)[] widgets = column.Name.ToLowerInvariant() switch
            {
                "service health" =>
                [
                    ("Progress", "kleenestar_progress", Settings(("wql", issues))),
                    ("By status", "kleenestar_breakdown", Settings(("wql", issues), ("groupBy", "status")))
                ],
                "incident overview" =>
                [
                    ("Issues", "kleenestar_count", Settings(("wql", issues), ("label", "Issues"))),
                    ("Recently changed", "kleenestar_objects", Settings(("wql", issues), ("limit", "6")))
                ],
                "support queue" =>
                [
                    ("My work", "kleenestar_assigned", Settings(("limit", "6"))),
                    ("By assignee", "kleenestar_breakdown", Settings(("wql", issues), ("groupBy", "assignee")))
                ],
                "build pipelines" =>
                [
                    ("Recently changed", "kleenestar_objects", Settings(("limit", "8")))
                ],
                "code quality" =>
                [
                    ("By class", "kleenestar_breakdown", Settings(("groupBy", "class"))),
                    ("By status category", "kleenestar_breakdown", Settings(("wql", issues), ("groupBy", "category")))
                ],
                "open issues" =>
                [
                    ("Progress", "kleenestar_progress", Settings(("wql", issues))),
                    ("My work", "kleenestar_assigned", Settings(("limit", "6")))
                ],
                "budget overview" =>
                [
                    ("Objects", "kleenestar_count", Settings(("label", "Objects"))),
                    ("News", "kleenestar_news", Settings(("limit", "3")))
                ],
                "cost centers" =>
                [
                    ("By class", "kleenestar_breakdown", Settings(("groupBy", "class")))
                ],
                "kpis" =>
                [
                    ("Progress", "kleenestar_progress", Settings(("wql", issues))),
                    ("Recently changed", "kleenestar_objects", Settings(("limit", "5")))
                ],
                _ => []
            };

            return [.. widgets.Select((x, i) => new Widget
            {
                Id = new Guid(System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes($"{column.Id:N}:widget:{i}"))),
                Name = x.Name,
                Type = x.Type,
                Params = x.Params,
                Position = i,
                ColumnId = column.Id
            })];
        }

        /// <summary>
        /// Writes the settings of a seeded widget the way the client stores them.
        /// </summary>
        /// <param name="settings">The settings, by name.</param>
        /// <returns>The settings as a JSON object of texts.</returns>
        private static string Settings(params (string Key, string Value)[] settings)
        {
            return System.Text.Json.JsonSerializer.Serialize(settings.ToDictionary(x => x.Key, x => x.Value));
        }

        /// <summary>
        /// Attaches widgets to each dashboard column.
        /// </summary>
        private static void AttachWidgetsToColumns(IEnumerable<DashboardColumn> columns)
        {
            foreach (var col in columns)
            {
                col.Widgets = CreateWidgetsForColumn(col);
            }
        }

    }
}
