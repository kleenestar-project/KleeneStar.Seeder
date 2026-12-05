using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the fictional financial reporting tabs of the ACME issue overview.
    /// </summary>
    public static partial class DemoSeeder
    {
        private static readonly Guid AcmeIssuesViewId = Guid.Parse("F3B259D2-6977-4F96-B295-AE2671F59542");
        private static readonly Guid AcmeRevenueViewId = Guid.Parse("5FF6B3FA-E701-4EF9-9853-41CAC90BA2D9");
        private static readonly Guid AcmeForecastViewId = Guid.Parse("2F9F9041-08C4-42E8-A9CD-B97F8BB9BACF");

        /// <summary>
        /// Identifies the chart on each seeded reporting board.
        /// </summary>
        private static readonly Guid AcmeRevenueChartId = Guid.Parse("AD01E7A9-83D1-441B-A7AC-2A46284995F6");
        private static readonly Guid AcmeForecastChartId = Guid.Parse("DA933CCB-1A4F-46A8-AD73-13AC688E1CD7");

        /// <summary>
        /// Lists the exact revenue series shipped with the ACME reporting boards.
        /// </summary>
        private static readonly int[] AcmeRevenueFigures = [620, 710, 805, 970, 1120];

        private static readonly (string Label, int[] Values)[] AcmeForecastSeries =
        [
            ("Queue Carousel", [410, 525, 660]),
            ("Approval Stamp", [340, 370, 405]),
            ("Insight Prism", [275, 298, 320])
        ];

        /// <summary>
        /// Lists published labels for each forecast position, from the earliest collection to the current one.
        /// </summary>
        private static readonly string[][] AcmeForecastLabels =
        [
            ["Puddle Patrol", "Status Stone", "QuietBell Reserve"],
            ["Puddle Patrol", "Cloud Anchor", "Button Bloom"],
            ["KleeneStar Workspaces", "KleeneStar Service Desk", "KleeneStar Insights"],
            ["Queue Carousel", "Approval Stamp", "Insight Prism"]
        ];

        /// <summary>
        /// Adds the ACME reporting tabs and boards without changing existing views or layouts.
        /// </summary>
        /// <param name="db">The database context containing the demo workspaces and views.</param>
        private static void SeedAcmeRevenueDashboards(KleeneStarDbContext db)
        {
            var workspaceId = Guid.Parse(AcmeWorkspaceKeyId);
            if (!db.Workspaces.Any(workspace => workspace.Id == workspaceId))
            {
                return;
            }

            var views = db.ObjectViews.Where(view => view.WorkspaceId == workspaceId && view.Kind == ObjectKind.Issue).ToList();
            RefreshAcmeEnglishLabels(db, workspaceId, views);
            var nextOrder = views.Count == 0 ? 0 : views.Max(view => view.Order) + 1;
            if (views.Count == 0)
            {
                views.Add(AddAcmeView(db, AcmeIssuesViewId, "Issues", "The ACME issue list.", ObjectViewType.Issues, nextOrder++));
            }

            var boardViewIds = db.KindDashboards
                .Where(board => board.WorkspaceId == workspaceId && board.Kind == ObjectKind.Issue)
                .Select(board => board.ViewId).ToHashSet();
            var year = DateTime.UtcNow.Year;

            if (!views.Any(view => view.Id == AcmeRevenueViewId))
            {
                views.Add(AddAcmeView(db, AcmeRevenueViewId, AcmeTabName(views, "Revenue"),
                    "Fictional revenue for the last five completed fiscal years.", ObjectViewType.Dashboard, nextOrder++));
                if (!boardViewIds.Contains(AcmeRevenueViewId))
                {
                    AddAcmeBoard(db, AcmeRevenueViewId, "Revenue History",
                        RevenueChart("Revenue by fiscal year", "bar", Enumerable.Range(year - 5, 5),
                            [("Actual revenue", AcmeRevenueFigures)]),
                        "Fictional revenue for the last five completed calendar fiscal years, in thousands of euros.");
                }
            }

            if (!views.Any(view => view.Id == AcmeForecastViewId))
            {
                AddAcmeView(db, AcmeForecastViewId, AcmeTabName(views, "Product Forecast"),
                    "Fictional revenue forecasts for the three top products.", ObjectViewType.Dashboard, nextOrder);
                if (!boardViewIds.Contains(AcmeForecastViewId))
                {
                    AddAcmeBoard(db, AcmeForecastViewId, "Forecast by Product",
                        RevenueChart("Revenue forecast for the top three products", "line", Enumerable.Range(year, 3), AcmeForecastSeries),
                        "The three products rank highest by forecast revenue in the first year. All figures are fictional forecasts in thousands of euros.");
                }
            }
        }

        /// <summary>
        /// The exact former captions and their English replacements.
        /// </summary>
        private static readonly Dictionary<string, string> AcmeEnglishLabels = new(StringComparer.Ordinal)
        {
            ["Vorgänge"] = "Issues",
            ["Umsatz"] = "Revenue",
            ["Produktprognose"] = "Product Forecast",
            ["Umsatzhistorie"] = "Revenue History",
            ["Umsatz nach Geschäftsjahr"] = "Revenue by fiscal year",
            ["Ist-Umsatz"] = "Actual revenue",
            ["Fiktive Geschäftszahlen für die letzten fünf abgeschlossenen Kalenderjahre. Beträge in Tausend Euro."] = "Fictional revenue for the last five completed calendar fiscal years, in thousands of euros.",
            ["Prognose nach Produkt"] = "Forecast by Product",
            ["Umsatzprognose der drei Top-Produkte"] = "Revenue forecast for the top three products",
            ["Top 3 nach geplantem Umsatz im ersten Prognosejahr. Alle drei Jahre zeigen fiktive Planwerte in Tausend Euro."] = "The three products rank highest by forecast revenue in the first year. All figures are fictional forecasts in thousands of euros.",
            ["Umsatz (Tsd. €)"] = "Revenue (€ thousands)",
            ["Datengrundlage"] = "Data Notes",
        };

        /// <summary>
        /// Translates only the original captions of the ACME reporting tabs and boards.
        /// </summary>
        /// <param name="db">The database context containing the configured boards.</param>
        /// <param name="workspaceId">The identifier of the ACME workspace.</param>
        /// <param name="views">The views of the ACME issue overview.</param>
        private static void RefreshAcmeEnglishLabels(KleeneStarDbContext db, Guid workspaceId, List<ObjectView> views)
        {
            foreach (var view in views.Where(view => view.Id == AcmeIssuesViewId || view.Id == AcmeRevenueViewId || view.Id == AcmeForecastViewId))
            {
                if (AcmeEnglishLabels.TryGetValue(view.Name, out var label))
                {
                    view.Name = AcmeTabName(views, label);
                }
            }

            var boards = db.KindDashboards
                .Where(board => board.WorkspaceId == workspaceId &&
                    (board.ViewId == AcmeRevenueViewId || board.ViewId == AcmeForecastViewId))
                .Include(board => board.Columns).ThenInclude(column => column.Widgets).ToList();

            foreach (var board in boards)
            {
                var forecast = board.ViewId == AcmeForecastViewId;
                var chartId = forecast ? AcmeForecastChartId : AcmeRevenueChartId;
                var columnName = forecast ? "Prognose nach Produkt" : "Umsatzhistorie";
                var widgets = board.Columns.SelectMany(column => column.Widgets).ToList();
                var originalSlots = board.Columns.Where(column => column.Position == 0 &&
                    EnglishSeedLabel(column.Name) == EnglishSeedLabel(columnName)).SelectMany(column => column.Widgets);
                var candidates = widgets.Where(widget => widget.Type == "widget_chart" &&
                    (widget.Id == chartId || widget.Position == 0 && originalSlots.Contains(widget)))
                    .Select(widget => (Widget: widget, Settings: SeedChartSettings(widget, forecast, widget.Id != chartId)))
                    .Where(candidate => candidate.Settings is not null).ToList();
                var original = candidates.FirstOrDefault(candidate => candidate.Widget.Id == chartId);
                if (original.Widget is null && widgets.All(widget => widget.Id != chartId) && candidates.Count == 1)
                {
                    original = candidates[0];
                }

                if (original.Widget is not null)
                {
                    original.Widget.Name = EnglishSeedLabel(original.Widget.Name);
                    original.Widget.Params = original.Settings;
                }

                foreach (var column in board.Columns.Where(column => EnglishSeedLabel(column.Name) == EnglishSeedLabel(columnName) &&
                    original.Widget is not null && column.Widgets.Contains(original.Widget)))
                {
                    column.Name = EnglishSeedLabel(columnName);
                    foreach (var note in column.Widgets.Where(widget => widget.Type == "widget_info" &&
                        widget.Name == "Datengrundlage"))
                    {
                        RefreshAcmeDataNote(note);
                    }
                }
            }
        }

        /// <summary>
        /// Returns the English replacement of an original caption, when one exists.
        /// </summary>
        /// <param name="caption">The configured caption.</param>
        /// <returns>The translated seed caption or the configured text.</returns>
        private static string EnglishSeedLabel(string caption) =>
            caption is null ? null : AcmeEnglishLabels.GetValueOrDefault(caption, caption);

        /// <summary>
        /// Updates an original reporting chart after verifying its title, settings and seeded series.
        /// </summary>
        /// <param name="widget">The chart candidate on the seeded board.</param>
        /// <param name="forecast">Whether the board contains the forecast instead of past revenue.</param>
        /// <param name="requireSeedNumbers">Whether the original series values must match because the chart predates stable identifiers.</param>
        /// <returns>The current settings for a matching chart, or <see langword="null"/> otherwise.</returns>
        private static string SeedChartSettings(KindDashboardWidget widget, bool forecast, bool requireSeedNumbers)
        {
            var currentName = forecast ? "Revenue forecast for the top three products" : "Revenue by fiscal year";
            if (EnglishSeedLabel(widget.Name) != currentName || string.IsNullOrEmpty(widget.Params))
            {
                return null;
            }

            try
            {
                var settings = JsonSerializer.Deserialize<Dictionary<string, string>>(widget.Params);
                if (settings is null || settings.GetValueOrDefault("chartType") != (forecast ? "line" : "bar") ||
                    settings.GetValueOrDefault("datasets") is not { } json ||
                    JsonNode.Parse(json) is not JsonArray series || !MatchesAcmeSeries(series, forecast, requireSeedNumbers))
                {
                    return null;
                }

                var changed = false;
                for (var index = 0; index < series.Count; index++)
                {
                    var current = forecast ? AcmeForecastSeries[index].Label : "Actual revenue";
                    if (series[index]["label"].GetValue<string>() != current)
                    {
                        series[index]["label"] = current;
                        changed = true;
                    }
                }

                if (changed)
                {
                    settings["datasets"] = series.ToJsonString();
                }

                if (settings.GetValueOrDefault("scaleYTitle") is { } axis && EnglishSeedLabel(axis) != axis)
                {
                    settings["scaleYTitle"] = EnglishSeedLabel(axis);
                    changed = true;
                }

                return changed ? JsonSerializer.Serialize(settings) : widget.Params;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        /// <summary>
        /// Checks the data and ordered labels against a released version of the demo chart.
        /// </summary>
        /// <param name="series">The decoded series from the configured chart.</param>
        /// <param name="forecast">Whether to check the forecast series.</param>
        /// <param name="requireSeedNumbers">Whether the figures must also match the original values.</param>
        /// <returns>Whether the series belongs to a shipped demo configuration.</returns>
        private static bool MatchesAcmeSeries(JsonArray series, bool forecast, bool requireSeedNumbers)
        {
            var expected = forecast ? AcmeForecastSeries.Length : 1;
            if (series.Count != expected)
            {
                return false;
            }

            var labels = new List<string>();
            for (var index = 0; index < series.Count; index++)
            {
                if (series[index] is not JsonObject item || item["label"] is not JsonValue title ||
                    !title.TryGetValue<string>(out var label) || item["data"] is not JsonArray data)
                {
                    return false;
                }

                var figures = forecast ? AcmeForecastSeries[index].Values : AcmeRevenueFigures;
                if (requireSeedNumbers && (data.Count != figures.Length || data.Where((value, position) =>
                    value is not JsonValue number || !number.TryGetValue<int>(out var amount) || amount != figures[position]).Any()))
                {
                    return false;
                }

                labels.Add(label);
            }

            return forecast ? AcmeForecastLabels.Any(known => known.SequenceEqual(labels)) :
                labels[0] is "Actual revenue" or "Ist-Umsatz";
        }

        /// <summary>
        /// Translates the explanatory card when it still has the original German text.
        /// </summary>
        /// <param name="note">The original info card candidate beside the seed chart.</param>
        private static void RefreshAcmeDataNote(KindDashboardWidget note)
        {
            if (string.IsNullOrEmpty(note.Params))
            {
                return;
            }

            try
            {
                var settings = JsonSerializer.Deserialize<Dictionary<string, string>>(note.Params);
                if (settings?.GetValueOrDefault("desc") is { } text && EnglishSeedLabel(text) != text)
                {
                    settings["desc"] = EnglishSeedLabel(text);
                    note.Name = EnglishSeedLabel(note.Name);
                    note.Params = JsonSerializer.Serialize(settings);
                }
            }
            catch (JsonException)
            {
                // malformed cards are not seed fixtures
            }
        }

        /// <summary>
        /// Finds a free label without renaming a tab already configured in the workspace.
        /// </summary>
        /// <param name="views">The existing views for the ACME issue overview.</param>
        /// <param name="label">The preferred tab label.</param>
        /// <returns>The preferred label or the first available numbered variant.</returns>
        private static string AcmeTabName(IEnumerable<ObjectView> views, string label)
        {
            var names = views.Select(view => view.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var candidate = label;
            for (var i = 2; names.Contains(candidate); i++)
            {
                candidate = $"{label} ({i})";
            }

            return candidate;
        }

        /// <summary>
        /// Creates one view of the ACME issue overview.
        /// </summary>
        /// <param name="db">The database context receiving the view.</param>
        /// <param name="id">The stable identifier of the view.</param>
        /// <param name="name">The tab label.</param>
        /// <param name="description">The purpose of the view.</param>
        /// <param name="type">The issue or dashboard view type.</param>
        /// <param name="order">The position of the view in the issue overview.</param>
        /// <returns>The view added to the context.</returns>
        private static ObjectView AddAcmeView(KleeneStarDbContext db, Guid id, string name, string description, ObjectViewType type, int order)
        {
            var now = DateTime.UtcNow;
            var view = new ObjectView
            {
                Id = id,
                WorkspaceId = Guid.Parse(AcmeWorkspaceKeyId),
                Kind = ObjectKind.Issue,
                Name = name,
                Description = description,
                ViewType = type,
                Order = order,
                State = ObjectViewState.Active,
                Created = now,
                Updated = now
            };
            db.ObjectViews.Add(view);

            return view;
        }

        /// <summary>
        /// Builds one standard chart widget with fictional revenue in thousands of euros.
        /// </summary>
        /// <param name="title">The chart card title.</param>
        /// <param name="type">The standard WebExpress chart type.</param>
        /// <param name="years">The fiscal years displayed on the category axis.</param>
        /// <param name="series">The labelled revenue series in chart order.</param>
        /// <returns>The configured chart widget.</returns>
        private static KindDashboardWidget RevenueChart(string title, string type, IEnumerable<int> years, IEnumerable<(string Label, int[] Values)> series)
        {
            var datasets = series.Select(item => new { label = item.Label, data = item.Values }).ToArray();

            return new KindDashboardWidget
            {
                Name = title,
                Type = "widget_chart",
                Params = Settings(
                    ("chartType", type),
                    ("labels", JsonSerializer.Serialize(years.Select(year => year.ToString(CultureInfo.InvariantCulture)))),
                    ("datasets", JsonSerializer.Serialize(datasets)),
                    ("titleDisplay", "false"),
                    ("legendDisplay", datasets.Length > 1 ? "true" : "false"),
                    ("scaleYTitle", "Revenue (€ thousands)"),
                    ("height", "340px")),
                Position = 0
            };
        }

        /// <summary>
        /// Seeds a board with one chart and its explanatory note.
        /// </summary>
        /// <param name="db">The database context receiving the board.</param>
        /// <param name="viewId">The dashboard view that owns the board.</param>
        /// <param name="name">The column label.</param>
        /// <param name="chart">The chart widget to insert.</param>
        /// <param name="note">The explanation of the period and currency.</param>
        private static void AddAcmeBoard(KleeneStarDbContext db, Guid viewId, string name, KindDashboardWidget chart, string note)
        {
            chart.Id = viewId == AcmeForecastViewId ? AcmeForecastChartId : AcmeRevenueChartId;
            db.KindDashboards.Add(new KindDashboard
            {
                WorkspaceId = Guid.Parse(AcmeWorkspaceKeyId),
                ViewId = viewId,
                Kind = ObjectKind.Issue,
                Columns =
                [
                    new KindDashboardColumn
                    {
                        Name = name,
                        Size = "100%",
                        Position = 0,
                        Widgets =
                        [
                            chart,
                            new KindDashboardWidget
                            {
                                Name = "Data Notes",
                                Type = "widget_info",
                                Params = Settings(("desc", note)),
                                Position = 1
                            }
                        ]
                    }
                ]
            });
        }
    }
}
