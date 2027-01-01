using KleeneStar.Core.WebSeed;
using KleeneStar.Model;
using KleeneStar.Model.Entities;
using KleeneStar.Model.Integrity;
using KleeneStar.Seeder.WebSeed;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Xml.Linq;
using WebExpress.WebCore.WebPlugin;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Seeder.Test
{
    /// <summary>
    /// Contains unit tests for the plugin side of the demo data: discovery of
    /// <see cref="DemoSeed"/>, the store check <see cref="DemoSeeder.AppliesTo"/> and the audit
    /// event of a demo run.
    /// </summary>
    public class UnitTestDemoSeed
    {
        /// <summary>
        /// Verifies that the core's catalog of database seeds finds <see cref="DemoSeed"/> in the
        /// plugin assembly under the plugin id.
        /// </summary>
        [Fact]
        public void DemoSeedIsDiscovered()
        {
            using var catalog = new PluginTypeCatalog<IDatabaseSeed>(x => x.Key);

            catalog.Collect(typeof(DemoSeed).Assembly);

            var seed = Assert.Single(catalog.Items, x => x is DemoSeed);

            Assert.Contains(catalog.Items, x => x is ImportSampleSeed && x.Order > seed.Order);
            Assert.Equal(KleeneStarPlugin.Id, seed.Key);
        }

        /// <summary>
        /// Verifies that <see cref="DemoSeeder.DemoWorkspaceIds"/> names exactly the workspaces
        /// the demo seed writes.
        /// </summary>
        [Fact]
        public async Task DemoWorkspaceIdsNameTheSeededWorkspaces()
        {
            await using var db = InMemoryDbContextFactory.Create($"DemoWorkspaceIds_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db);
            await DemoSeeder.SeedAsync(db);

            Assert.Equal
            (
                DemoSeeder.DemoWorkspaceIds.OrderBy(x => x),
                db.Workspaces.Select(x => x.Id).ToList().OrderBy(x => x)
            );
        }

        /// <summary>
        /// Verifies that the service desk has one mail intake with a mapping and a log,
        /// that nothing of it waits for a mailbox, and that a second run adds nothing.
        /// </summary>
        [Fact]
        public async Task DemoSeedAddsAMailIntake()
        {
            await using var db = InMemoryDbContextFactory.Create($"DemoMail_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db);
            await DemoSeeder.SeedAsync(db);
            await DemoSeeder.SeedAsync(db);

            var inbox = Assert.Single(db.MailInboxes.ToList());
            var mails = db.InboundMails.ToList();

            Assert.Equal("SD", db.Workspaces.Single(x => x.Id == inbox.WorkspaceId).Key);
            Assert.Contains("skip", inbox.Mapping);
            Assert.Equal(5, mails.Count);
            Assert.All(mails, x => Assert.Equal(inbox.Id, x.InboxId));
            Assert.DoesNotContain(mails, x => x.State == InboundMailState.Pending);
            Assert.All(mails.Where(x => x.State != InboundMailState.Processed), x => Assert.NotNull(x.Raw));
            Assert.All(mails.Where(x => x.State == InboundMailState.Processed), x => Assert.Equal(inbox.ClassId, db.Objects.Single(o => o.Id == x.ObjectId).ClassId));
        }

        /// <summary>
        /// Verifies that development departments inherit the abstract workspace and hold its operational demo records.
        /// </summary>
        [Fact]
        public async Task DevelopmentDepartmentsInheritFromAbstractDev()
        {
            // arrange
            await using var db = InMemoryDbContextFactory.Create($"DevelopmentDepartments_{Guid.NewGuid()}");
            await KleeneStarDbSeeder.SeedAsync(db);

            // act
            await DemoSeeder.SeedAsync(db);

            // validation
            var development = db.Workspaces.Single(workspace => workspace.Key == "DEV");
            var departments = db.Workspaces.Where(workspace => workspace.InheritedId == development.Id).ToList();
            var baseClassIds = db.Classes.Where(cls => cls.WorkspaceId == development.Id && cls.IsAbstract)
                .Select(cls => cls.Id).ToHashSet();

            Assert.True(development.Abstract);
            Assert.False(development.Sealed);
            Assert.Equal(new[] { "DEVPLAT", "DEVQA", "DEVSW" }, departments.Select(workspace => workspace.Key).Order());
            Assert.Equal(development.HomeId, Assert.Single(db.Objects.Where(record => record.WorkspaceId == development.Id)).Id);
            Assert.All(departments, department =>
            {
                Assert.False(department.Abstract);
                var classes = db.Classes.Where(cls => cls.WorkspaceId == department.Id).ToList();
                var inheritedIds = classes.Where(cls => !cls.IsAbstract && cls.InheritedId.HasValue)
                    .Select(cls => cls.InheritedId.Value).ToList();

                Assert.NotEmpty(inheritedIds);
                Assert.All(inheritedIds, id => Assert.Contains(id, baseClassIds));
                Assert.Contains(db.Objects, record => record.WorkspaceId == department.Id && record.Kind == ObjectKind.Issue);
                Assert.All(db.Objects.Where(record => record.WorkspaceId == department.Id), record =>
                {
                    Assert.StartsWith(department.Key + "-", record.Key);
                    Assert.Contains(classes, cls => cls.Id == record.ClassId);
                });
            });
        }

        /// <summary>
        /// Verifies that the development workspace owns inheritable approval policies, that the
        /// approvals lie on objects of its departments in the state the policy leads to, and that a
        /// second run adds none.
        /// </summary>
        [Fact]
        public async Task DevelopmentApprovalsAreInherited()
        {
            // arrange
            await using var db = InMemoryDbContextFactory.Create($"DevelopmentApprovals_{Guid.NewGuid()}");
            await KleeneStarDbSeeder.SeedAsync(db);

            // act
            await DemoSeeder.SeedAsync(db);
            var count = db.Approvals.Count();
            await DemoSeeder.SeedAsync(db);

            // validation
            var development = db.Workspaces.Single(workspace => workspace.Key == "DEV");
            var policies = db.ApprovalPolicies.ToList();
            var statuses = db.Statuses.ToDictionary(x => x.Id, x => x.Name);

            Assert.Equal(4, policies.Count);
            Assert.Equal(count, db.Approvals.Count());
            Assert.All(policies, policy =>
            {
                Assert.Equal(development.Id, policy.WorkspaceId);
                Assert.Equal(WorkspaceAccessModifier.Protected, policy.AccessModifier);

                var approvals = db.Approvals.Where(x => x.PolicyId == policy.Id).ToList();

                Assert.NotEmpty(approvals);
                Assert.All(approvals, approval =>
                {
                    var record = db.Objects.Single(x => x.Id == approval.ObjectId);
                    var cls = db.Classes.Single(x => x.Id == record.ClassId);
                    var expected = statuses[(approval.State switch
                    {
                        ApprovalState.Pending => policy.RequestStatusId,
                        ApprovalState.Approved => policy.ApprovedStatusId,
                        _ => policy.RejectedStatusId
                    }).Value];

                    Assert.Equal(policy.ClassId, cls.InheritedId);
                    Assert.Equal(development.Id, db.Workspaces.Single(x => x.Id == record.WorkspaceId).InheritedId);
                    Assert.Contains(db.Values, x => x.ObjectId == record.Id && x.Data == expected);
                });
            });
            Assert.Contains(db.Approvals, x => x.State == ApprovalState.Pending);
            Assert.Contains(db.Approvals, x => x.State == ApprovalState.Rejected);
        }

        /// <summary>
        /// Verifies that the demo seed leaves a store alone whose workspaces are all its own: no
        /// demo account, tenant, workspace or object is added.
        /// </summary>
        [Fact]
        public async Task DemoSeedSkipsAProductiveStore()
        {
            await using var db = InMemoryDbContextFactory.Create($"DemoSeedSkipsProductive_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db);

            db.Workspaces.Add(new Workspace(Guid.NewGuid()) { Key = "OWN", Name = "Own" });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            var identities = db.Identities.Count();
            var groups = db.Groups.Count();

            Assert.False(DemoSeeder.AppliesTo(db));
            Assert.False(await DemoSeeder.SeedAsync(db));

            Assert.Equal(identities, db.Identities.Count());
            Assert.Equal(groups, db.Groups.Count());
            Assert.Empty(db.Tenants);
            Assert.Single(db.Workspaces);
            Assert.Empty(db.Objects);
        }

        /// <summary>
        /// Verifies that the run seeding the demo workspaces appends one <c>Seeded</c> event
        /// sealed onto the genesis event of the base seed, and that a later run appends none.
        /// </summary>
        [Fact]
        public async Task DemoSeedAppendsOneAuditEvent()
        {
            var name = $"DemoSeedAudit_{Guid.NewGuid()}";

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db);
                await DemoSeeder.SeedAsync(db);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                await KleeneStarDbSeeder.SeedAsync(db);
                await DemoSeeder.SeedAsync(db);
            }

            await using (var db = InMemoryDbContextFactory.Create(name))
            {
                var events = db.AuditEvents.Include(x => x.Deltas).OrderBy(x => x.Sequence).ToList();

                Assert.Equal(2, events.Count);
                Assert.Equal([1L, 2L], events.Select(x => x.Sequence));
                Assert.Equal(KleeneStarDbSeeder.AuditAgent, events[0].Agent);
                Assert.Equal(KleeneStarPlugin.Id, events[1].Agent);
                Assert.Equal(AuditAction.Seeded, events[1].Action);
                Assert.Equal(events[0].Hash, events[1].PreviousHash);
                Assert.True(AuditSeal.Verify(events[1], events[0].Hash));

                var objects = events[1].Deltas.Single(x => x.Attribute == "objects");

                Assert.Equal(db.Objects.Count().ToString(System.Globalization.CultureInfo.InvariantCulture), objects.NewValue);
            }
        }

        /// <summary>
        /// Verifies that the whole ACME seed is valid against the migrated SQLite schema.
        /// </summary>
        [Fact]
        public async Task DemoSeedWorksWithSqliteConstraints()
        {
            // arrange
            var cancellationToken = TestContext.Current.CancellationToken;
            await using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
            await connection.OpenAsync(cancellationToken);
            var options = new DbContextOptionsBuilder<KleeneStarDbContext>()
                .UseSqlite(connection, config => config.MigrationsAssembly("KleeneStar.Model.Sqlite"))
                .Options;
            await using var db = new KleeneStarDbContext(options);
            await db.Database.MigrateAsync(cancellationToken);
            await KleeneStarDbSeeder.SeedAsync(db);

            // act
            await DemoSeeder.SeedAsync(db);

            // validation
            Assert.Equal(14, await db.Objects.CountAsync(o => o.Kind == ObjectKind.Blog, cancellationToken));
            var samplePosts = await db.Objects.Where(record => record.Kind == ObjectKind.Blog)
                .Select(record => new { record.Summary, record.Description }).ToListAsync(cancellationToken);
            Assert.Contains(samplePosts, post => post.Summary.Contains("Window Parade", StringComparison.Ordinal) &&
                post.Description.Contains("window-parade.jpg", StringComparison.Ordinal));
            Assert.Contains(samplePosts, post => post.Summary.Contains("Pocket Weather", StringComparison.Ordinal) &&
                post.Description.Contains("pocket-weather.jpg", StringComparison.Ordinal));
            Assert.DoesNotContain(samplePosts, post => post.Description.Contains("DockWatch", StringComparison.Ordinal));
            Assert.Equal(23, await db.Identities.CountAsync(x => x.Email.EndsWith("@acme.example"), cancellationToken));
            Assert.True(await db.ObjectRelations.AnyAsync(cancellationToken));
            Assert.True(await db.Comments.AnyAsync(c => c.ParentCommentId.HasValue, cancellationToken));

            var company = await db.Workspaces.SingleAsync(w => w.Key == "ACME", cancellationToken);
            Assert.True(company.HomeId.HasValue);
            Assert.EndsWith("/acme-logo.svg", company.Icon?.Uri?.ToString());

            var acmeViews = await db.ObjectViews.Where(view => view.WorkspaceId == company.Id)
                .OrderBy(view => view.Order).ToListAsync(cancellationToken);
            Assert.Equal(["Issues", "Revenue", "Product Forecast"], acmeViews.Select(view => view.Name));

            var boards = await db.KindDashboards.Where(board => board.WorkspaceId == company.Id)
                .Include(board => board.Columns).ThenInclude(column => column.Widgets).ToListAsync(cancellationToken);
            Assert.Equal(2, boards.Count);
            var revenue = ChartSettings(boards.Single(board => board.ViewId == acmeViews[1].Id));
            var forecast = ChartSettings(boards.Single(board => board.ViewId == acmeViews[2].Id));
            var year = DateTime.UtcNow.Year;
            Assert.Equal("bar", revenue["chartType"]);
            Assert.Equal("Revenue (€ thousands)", revenue["scaleYTitle"]);
            Assert.Contains("Actual revenue", revenue["datasets"]);
            Assert.Equal(Enumerable.Range(year - 5, 5).Select(y => y.ToString()), JsonSerializer.Deserialize<string[]>(revenue["labels"]));
            Assert.Equal("line", forecast["chartType"]);
            Assert.Equal(Enumerable.Range(year, 3).Select(y => y.ToString()), JsonSerializer.Deserialize<string[]>(forecast["labels"]));
            using var series = JsonDocument.Parse(forecast["datasets"]);
            Assert.Equal(["Queue Carousel", "Approval Stamp", "Insight Prism"], series.RootElement.EnumerateArray()
                .Select(product => product.GetProperty("label").GetString()));
            Assert.All(series.RootElement.EnumerateArray(), product => Assert.Equal(3, product.GetProperty("data").GetArrayLength()));
            var productPosts = await db.Objects.Where(o => o.WorkspaceId == company.Id && o.Kind == ObjectKind.Blog)
                .ToListAsync(cancellationToken);
            Assert.Equal(6, productPosts.Count);
            var collection = Assert.Single(productPosts, post => post.Summary == "Meet the ACME Desk Workflow Collection");
            Assert.Contains("ACME makes playful physical desk objects inspired by KleeneStar", collection.Description);
            Assert.Contains("acme-desk-workflow.jpg", collection.Description);
            Assert.All(series.RootElement.EnumerateArray(), product =>
                Assert.Contains(product.GetProperty("label").GetString(), collection.Description, StringComparison.Ordinal));
            Assert.True(await db.Commits.AnyAsync(commit => commit.ObjectId == collection.Id, cancellationToken));
            Assert.True(await db.Comments.AnyAsync(comment => comment.ObjectId == collection.Id, cancellationToken));
            foreach (var (name, image) in new[]
            {
                ("Cloud Anchor", "cloud-anchor.jpg"),
                ("Nap Nook", "nap-nook.jpg"),
                ("Button Bloom", "button-bloom.jpg"),
                ("Moon Mail", "moon-mail.jpg")
            })
            {
                var post = Assert.Single(productPosts, post => post.Summary.Contains(name, StringComparison.Ordinal));
                Assert.Contains(image, post.Description);
                using var asset = typeof(DemoSeeder).Assembly.GetManifestResourceStream($"KleeneStar.Seeder.Assets.img/{image}");
                Assert.NotNull(asset);
            }

            var executive = await db.Identities.SingleAsync(i => i.UserName == "vesper.null", cancellationToken);
            Assert.Equal("Chief Executive", executive.Position);
            Assert.Contains("She welcomes honest feedback", executive.Bio);
            var companyHome = await db.Objects.SingleAsync(record => record.Id == company.HomeId, cancellationToken);
            Assert.Contains("She encourages people to share ideas", companyHome.Description);
            Assert.Contains("ACME makes playful physical desk objects inspired by KleeneStar", companyHome.Description);
            var watchdog = Assert.Single(productPosts, post => post.Summary.StartsWith("Puddle Patrol", StringComparison.Ordinal));
            Assert.Equal(executive.Id, watchdog.CreatorId);
            Assert.Contains("puddle-patrol.jpg", watchdog.Description);
            Assert.True(await db.Attachments.AnyAsync(a => a.ObjectId == watchdog.Id && a.Size > 0, cancellationToken));

            var chart = await db.Objects.SingleAsync(o => o.WorkspaceId == company.Id && o.Summary == "ACME organisation chart",
                cancellationToken);
            Assert.Contains("acme-organisation.svg", chart.Description);
            using var chartAsset = typeof(DemoSeeder).Assembly.GetManifestResourceStream("KleeneStar.Seeder.Assets.img/acme-organisation.svg");
            Assert.NotNull(chartAsset);
            var chartSvg = XDocument.Load(chartAsset);
            XNamespace svg = "http://www.w3.org/2000/svg";
            var portraits = chartSvg.Descendants(svg + "image").ToList();
            Assert.Equal(7, portraits.Count);
            Assert.All(portraits, portrait => Assert.StartsWith("data:image/jpeg;base64,", (string)portrait.Attribute("href")));
            foreach (var department in new[] { "HR", "SD", "DEV", "FIN", "PROD", "PROC" })
            {
                Assert.Contains(department, chart.Description);
            }

            var hr = await db.Workspaces.SingleAsync(w => w.Key == "HR", cancellationToken);
            var caseNames = new[] { "Hiring", "SalaryReview", "SickLeave", "LeaveRequest", "Improvement" };
            var caseClasses = await db.Classes.Where(c => c.WorkspaceId == hr.Id && caseNames.Contains(c.Name))
                .ToListAsync(cancellationToken);
            Assert.Equal(5, caseClasses.Count);
            foreach (var cls in caseClasses)
            {
                Assert.True(await db.Objects.CountAsync(o => o.ClassId == cls.Id, cancellationToken) >= 2);
                Assert.True(await db.Forms.AnyAsync(f => f.ClassId == cls.Id && f.FormType == FormType.Create, cancellationToken));
                Assert.True(await db.Workflows.AnyAsync(w => w.ClassId == cls.Id, cancellationToken));
            }

            var issues = await db.Objects.Where(o => o.Kind == ObjectKind.Issue).ToListAsync(cancellationToken);
            Assert.All(issues.GroupBy(issue => issue.WorkspaceId), workspace =>
                Assert.True(workspace.Where(issue => issue.AssigneeId.HasValue).Select(issue => issue.AssigneeId).Distinct().Count() >= 3));
            Assert.True(issues.Where(issue => issue.AssigneeId.HasValue).Select(issue => issue.AssigneeId).Distinct().Count() >= 20);

            var authoredClasses = new[] { "CorporateHandbook", "Documentation", "Knowledge" };
            var editorial = await db.Objects.Where(o => o.Kind == ObjectKind.Document).Include(o => o.Class)
                .ToListAsync(cancellationToken);
            var structuredGuides = editorial.Where(o => authoredClasses.Contains(o.Class.Name) && !o.Summary.StartsWith("Welcome to ", StringComparison.Ordinal))
                .ToList();
            Assert.Equal(17, structuredGuides.Count);
            Assert.All(structuredGuides, document =>
            {
                using var content = JsonDocument.Parse(document.Description);
                var sections = content.RootElement.GetProperty("doc").GetProperty("children").EnumerateArray().ToArray();
                var headings = sections.Select((block, index) => (Block: block, Index: index))
                    .Where(entry => entry.Block.GetProperty("type").GetString() == "h1").ToList();
                Assert.InRange(headings.Count, 5, 10);
                Assert.All(headings, heading => Assert.Equal("p", sections[heading.Index + 1].GetProperty("type").GetString()));
            });

            var homePages = await db.Workspaces.Where(workspace => workspace.HomeId.HasValue)
                .Select(workspace => workspace.HomeId.Value).ToListAsync(cancellationToken);
            Assert.All(editorial.Where(document => homePages.Contains(document.Id)), document =>
                Assert.InRange(System.Text.RegularExpressions.Regex.Matches(document.Description, "\"type\":\"h2\"").Count, 5, 10));

            var howToTitles = new[]
            {
                "Run a duplicate-lap acceptance test in BayTwin",
                "Hand over a pending reset in ShiftSlate",
                "Import a felt drop lot into BenchLedger",
                "Replace the felt drop in Pocket Weather",
                "Reconcile a sample transfer in StudioRoute",
                "Restore a missing lap entry in ParadeDesk"
            };
            var guides = await db.Objects.Where(o => o.Kind == ObjectKind.Document && howToTitles.Contains(o.Summary))
                .OrderBy(o => o.Summary).ToListAsync(cancellationToken);
            Assert.Equal(howToTitles.Order(StringComparer.Ordinal), guides.Select(guide => guide.Summary));
            Assert.All(guides, guide =>
            {
                using var prose = JsonDocument.Parse(guide.Description);
                var blocks = prose.RootElement.GetProperty("doc").GetProperty("children").EnumerateArray().ToList();
                Assert.Contains(blocks, block => block.GetProperty("type").GetString() == "addon");
                Assert.Contains(blocks, block => block.GetProperty("type").GetString() == "h1" &&
                    block.GetProperty("children")[0].GetProperty("text").GetString() == "Verify the result");
                Assert.Contains(blocks, block => block.ToString().Contains("3. "));
            });

            var originalPortraits = new Dictionary<Guid, string>
            {
                [KleeneStarDbSeeder.AdministratorId] = "demo-administrator.jpg",
                [DemoSeeder.AliceId] = "alice-engineer.jpg",
                [DemoSeeder.MarketerId] = "greta-lindholm.jpg",
                [DemoSeeder.SupportId] = "owen-van-dijk.jpg"
            };
            var originalIds = originalPortraits.Keys.ToArray();
            var identities = await db.Identities.Where(x => originalIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken);
            var resources = typeof(DemoSeeder).Assembly.GetManifestResourceNames();
            foreach (var (id, name) in originalPortraits)
            {
                Assert.EndsWith("/" + name, identities[id].Avatar?.Uri?.ToString());
                Assert.Contains("KleeneStar.Seeder.Assets.img/" + name, resources);
            }

            var classIcons = (await db.Classes.ToListAsync(cancellationToken)).GroupBy(cls => cls.Icon?.Uri?.ToString());
            Assert.All(classIcons, icon =>
            {
                if (icon.Key?.EndsWith("/page-dev.svg", StringComparison.Ordinal) == true)
                {
                    Assert.All(icon, cls => Assert.Equal("Page", cls.Name));
                    return;
                }

                Assert.Single(icon.Select(cls => cls.InheritedId ?? cls.Id).Distinct());
            });

            var insightIcons = (await db.Insights.ToListAsync(cancellationToken)).Select(insight => insight.Icon?.Uri?.ToString());
            var catalogIcons = classIcons.Select(icon => icon.Key).Concat(insightIcons).ToArray();
            Assert.Equal(catalogIcons.Length, catalogIcons.Distinct().Count());
            Assert.All(catalogIcons, icon =>
            {
                Assert.StartsWith("/kleenestar/kleenestar.seeder/assets/icons/", icon);
                Assert.Contains("KleeneStar.Seeder.Assets.icons/" + Path.GetFileName(icon), resources);
            });
        }

        /// <summary>
        /// Reads the persisted WebExpress configuration of the board's chart widget.
        /// </summary>
        /// <param name="board">The board with its columns and widgets loaded.</param>
        /// <returns>The widget settings by attribute name.</returns>
        private static Dictionary<string, string> ChartSettings(KindDashboard board)
        {
            var chart = Assert.Single(Assert.Single(board.Columns).Widgets, widget => widget.Type == "widget_chart");
            return JsonSerializer.Deserialize<Dictionary<string, string>>(chart.Params)!;
        }

        /// <summary>
        /// Verifies that an existing demo store receives missing portraits while keeping uploaded
        /// portraits and leaving accounts outside the demo directory untouched.
        /// </summary>
        [Fact]
        public async Task DemoSeedBackfillsOriginalPortraits()
        {
            // arrange
            var cancellationToken = TestContext.Current.CancellationToken;
            await using var db = InMemoryDbContextFactory.Create($"DemoSeedBackfillPortraits_{Guid.NewGuid()}");
            await KleeneStarDbSeeder.SeedAsync(db);
            await DemoSeeder.SeedAsync(db);

            var company = db.Workspaces.Single(workspace => workspace.Key == "ACME");
            company.Icon = ImageIcon.FromString("/kleenestar/assets/icons/pm.svg");
            var executive = db.Identities.Single(identity => identity.UserName == "vesper.null");
            executive.Position = "Chief Executive and Supervillain";
            executive.Bio = "Plans world domination via impeccably packaged desk objects. Accepts challenges to the plan in triplicate.";
            executive.Avatar = ImageIcon.FromString("/kleenestar/kleenestar.seeder/assets/img/vesper-null.4b6c058d4d81.jpg");
            var revenueTab = db.ObjectViews.Single(view => view.WorkspaceId == company.Id && view.Name == "Revenue");
            revenueTab.Name = "Umsatz";
            var revenueColumn = db.KindDashboards.Include(board => board.Columns).ThenInclude(column => column.Widgets)
                .Single(board => board.ViewId == revenueTab.Id).Columns.Single();
            var revenueWidget = revenueColumn.Widgets.Single(widget => widget.Type == "widget_chart");
            revenueWidget.Name = "Umsatz nach Geschäftsjahr";
            revenueWidget.Params = JsonSerializer.Serialize(new Dictionary<string, string>
            {
                ["chartType"] = "bar",
                ["scaleYTitle"] = "Umsatz (Tsd. €)",
                ["datasets"] = """[{"label":"Ist-Umsatz","data":[12,34]}]"""
            });
            var customSettings = JsonSerializer.Serialize(new Dictionary<string, string>
            {
                ["chartType"] = "bar",
                ["scaleYTitle"] = "Umsatz (Tsd. €)",
                ["datasets"] = """[{"label":"Puddle Patrol","data":[12,34]}]"""
            });
            var customWidget = new KindDashboardWidget
            {
                Id = Guid.NewGuid(),
                Name = "My Puddle Patrol revenue",
                Type = "widget_chart",
                Params = customSettings,
                Position = 2,
                ColumnId = revenueColumn.Id
            };
            db.KindDashboardWidgets.Add(customWidget);

            var jun = db.Identities.Single(identity => identity.UserName == "jun.tanaka");
            jun.Bio = "Records reference readings and releases verified replacement probes.";
            var willem = db.Identities.Single(identity => identity.UserName == "willem.smit");
            willem.Bio = "Reviewed by the local directory editor.";
            var admin = db.Identities.Single(x => x.Id == KleeneStarDbSeeder.AdministratorId);
            var alice = db.Identities.Single(x => x.Id == DemoSeeder.AliceId);
            var greta = db.Identities.Single(x => x.Id == DemoSeeder.MarketerId);
            var colleague = new Identity(Guid.NewGuid())
            {
                Name = "Local account",
                UserName = "local.account",
                Email = "local.account@example.test"
            };
            db.Identities.Add(colleague);

            var customAvatar = $"/kleenestar/assets/avatars/{alice.Id}-custom.jpg";
            admin.Avatar = null;
            alice.Avatar = ImageIcon.FromString(customAvatar);
            greta.Avatar = ImageIcon.FromString($"/kleenestar/assets/avatars/{greta.Id}.svg");
            await db.SaveChangesAsync(cancellationToken);
            db.ChangeTracker.Clear();

            // act
            await DemoSeeder.SeedAsync(db);

            // validation
            Assert.EndsWith("/demo-administrator.jpg", db.Identities.Single(x => x.Id == admin.Id).Avatar?.Uri?.ToString());
            Assert.Equal(customAvatar, db.Identities.Single(x => x.Id == alice.Id).Avatar?.Uri?.ToString());
            Assert.EndsWith("/greta-lindholm.jpg", db.Identities.Single(x => x.Id == greta.Id).Avatar?.Uri?.ToString());
            Assert.Null(db.Identities.Single(x => x.Id == colleague.Id).Avatar);
            Assert.EndsWith("/acme-logo.svg", db.Workspaces.Single(workspace => workspace.Id == company.Id).Icon?.Uri?.ToString());
            Assert.Equal(2, db.KindDashboards.Count(board => board.WorkspaceId == company.Id));
            var refreshedExecutive = db.Identities.Single(identity => identity.Id == executive.Id);
            Assert.Equal("Chief Executive", refreshedExecutive.Position);
            Assert.Contains("She welcomes honest feedback", refreshedExecutive.Bio);
            Assert.EndsWith("/vesper-null.jpg", refreshedExecutive.Avatar?.Uri?.ToString());
            Assert.Equal("Revenue", db.ObjectViews.Single(view => view.Id == revenueTab.Id).Name);
            var updatedWidget = db.KindDashboardWidgets.Single(widget => widget.Id == revenueWidget.Id);
            Assert.Equal("Revenue by fiscal year", updatedWidget.Name);
            var updatedSettings = JsonSerializer.Deserialize<Dictionary<string, string>>(updatedWidget.Params);
            Assert.Equal("Revenue (€ thousands)", updatedSettings["scaleYTitle"]);
            Assert.Equal("""[{"label":"Actual revenue","data":[12,34]}]""", updatedSettings["datasets"]);
            Assert.Equal(customSettings, db.KindDashboardWidgets.Single(widget => widget.Id == customWidget.Id).Params);
            Assert.Contains("Pocket Weather felt drops", db.Identities.Single(identity => identity.Id == jun.Id).Bio);
            Assert.Equal("Reviewed by the local directory editor.", db.Identities.Single(identity => identity.Id == willem.Id).Bio);
        }

        /// <summary>
        /// Verifies that the demo seed preserves the administrator's credentials and names
        /// Alice Engineer as the deputy.
        /// </summary>
        [Fact]
        public async Task DemoSeedKeepsTheBaseAdministrator()
        {
            await using var db = InMemoryDbContextFactory.Create($"DemoSeedAdministrator_{Guid.NewGuid()}");

            await KleeneStarDbSeeder.SeedAsync(db);

            var before = db.Identities.AsNoTracking().Single(x => x.Id == KleeneStarDbSeeder.AdministratorId);

            await DemoSeeder.SeedAsync(db);

            var after = db.Identities.AsNoTracking().Single(x => x.Id == KleeneStarDbSeeder.AdministratorId);

            Assert.Equal(before.Name, after.Name);
            Assert.Equal(before.Email, after.Email);
            Assert.Equal(before.PasswordHash, after.PasswordHash);
            Assert.Equal(DemoSeeder.AliceId, after.DeputyId);
        }
    }
}
