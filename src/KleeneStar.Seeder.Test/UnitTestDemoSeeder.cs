using WebExpress.WebUI.WebEditor;
using KleeneStar.Core.WebControl;
using KleeneStar.Model;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Xml.Linq;

namespace KleeneStar.Seeder.Test
{
    /// <summary>
    /// Contains unit tests for the demo data (<see cref="DemoSeeder"/>) on top of the base seed.
    /// </summary>
    public class UnitTestDemoSeeder
    {
        /// <summary>
        /// Verifies that identity entities and their group assignments are seeded.
        /// </summary>
        [Fact]
        public async Task SeedIdentityEntities()
        {
            // arrange
            var connectionString = $"SeedIdentityEntities_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            // company teams coexist with the original demo and implicit groups
            Assert.Equal(13, db.Groups.Count());
            Assert.Contains(db.Groups, x => x.Id == Model.Entities.Group.AuthenticatedId);
            Assert.Contains(db.Groups, x => x.Id == Model.Entities.Group.AnonymousId);
            Assert.Equal(27, db.Identities.Count());

            var admin = db.Identities
                .Include(x => x.GroupMemberships)
                    .ThenInclude(x => x.Group)
                .Single(x => x.Email == "admin@kleenestar.org");

            Assert.Contains(admin.GroupMemberships, x => x.Group.Name == "Admin");

            var staff = db.Identities.Include(x => x.GroupMemberships).ThenInclude(x => x.Group)
                .Where(x => x.Email.EndsWith("@acme.example")).ToList();
            Assert.Equal(23, staff.Count);
            Assert.Equal(7, staff.Select(x => x.Department).Distinct().Count());
            Assert.All(staff, identity =>
            {
                Assert.NotNull(identity.Avatar);
                Assert.Contains(identity.GroupMemberships, membership => membership.Group != null);
                var portrait = identity.UserName.Replace('.', '-') + ".jpg";
                Assert.Contains("KleeneStar.Seeder.Assets.img/" + portrait, typeof(DemoSeeder).Assembly.GetManifestResourceNames());
            });
        }

        /// <summary>
        /// Verifies that every seeded account is internal and signs in with the demo password.
        /// </summary>
        [Fact]
        public async Task SeedIdentitiesSignInWithTheDemoPassword()
        {
            // arrange
            var connectionString = $"SeedIdentitiesSignInWithTheDemoPassword_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            foreach (var identity in db.Identities.ToList())
            {
                Assert.Null(identity.AuthenticationSource);
                Assert.NotNull(identity.PasswordChanged);
                Assert.NotEqual(Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed, IdentityPassword.Verify(identity, DemoSeeder.DemoPassword));
                Assert.Equal(Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed, IdentityPassword.Verify(identity, "not the demo password"));
            }
        }

        /// <summary>
        /// Verifies that a database seeded before passwords were checked gets the demo password
        /// in place of its placeholders, while a password somebody set is left alone.
        /// </summary>
        [Fact]
        public async Task SeedReplacesPasswordPlaceholders()
        {
            // arrange
            var connectionString = $"SeedReplacesPasswordPlaceholders_{Guid.NewGuid()}";

            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                await SeedAsync(db);

                var admin = db.Identities.Single(x => x.UserName == "admin");
                var alice = db.Identities.Single(x => x.UserName == "alice.engineer");
                admin.PasswordHash = "$seed$v1$fb4e111dbf8b4c1cb95e0f6579f7f72f";
                alice.PasswordHash = IdentityPassword.Hash(alice, "alice's own password");
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            }

            // act
            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                await SeedAsync(db);
            }

            // validation
            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                var admin = db.Identities.Single(x => x.UserName == "admin");
                var alice = db.Identities.Single(x => x.UserName == "alice.engineer");

                Assert.True(IdentityPassword.IsUsable(admin.PasswordHash));
                Assert.NotEqual(Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed, IdentityPassword.Verify(admin, DemoSeeder.DemoPassword));
                Assert.NotEqual(Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed, IdentityPassword.Verify(alice, "alice's own password"));
                Assert.Equal(Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed, IdentityPassword.Verify(alice, DemoSeeder.DemoPassword));
            }
        }

        /// <summary>
        /// Verifies that seeding remains idempotent for identity entities.
        /// </summary>
        [Fact]
        public async Task SeedIdentityEntitiesIsIdempotent()
        {
            // arrange
            var connectionString = $"SeedIdentityEntitiesIsIdempotent_{Guid.NewGuid()}";

            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                await SeedAsync(db);
            }

            // act
            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                await SeedAsync(db);
            }

            // validation
            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                Assert.Equal(13, db.Groups.Count());
                Assert.Equal(27, db.Identities.Count());
                Assert.Equal(37, db.Identities.Include(x => x.GroupMemberships).Sum(x => x.GroupMemberships.Count));
            }
        }

        /// <summary>
        /// Verifies that repeated seeding does not change counts across all core seeded entity sets.
        /// </summary>
        [Fact]
        public async Task SeedAllEntitiesIsIdempotent()
        {
            // arrange
            var connectionString = $"SeedAllEntitiesIsIdempotent_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            var categories = db.Categories.Count();
            var tenants = db.Tenants.Count();
            var groups = db.Groups.Count();
            var identities = db.Identities.Count();
            var workspaces = db.Workspaces.Count();
            var classes = db.Classes.Count();
            var fields = db.Fields.Count();
            var forms = db.Forms.Count();
            var priorities = db.Priorities.Count();
            var statusCategories = db.StatusCategories.Count();
            var statuses = db.Statuses.Count();
            var workflows = db.Workflows.Count();
            var objects = db.Objects.Count();
            var sprints = db.Sprints.Count();
            var insights = db.Insights.Count();
            var slaPolicies = db.SlaPolicies.Count();
            var slaTargets = db.SlaTargets.Count();
            var slaScope = db.SlaScopeRules.Count();
            var slaEscalations = db.SlaEscalationLevels.Count();
            var calendars = db.Calendars.Count();
            var businessHours = db.BusinessHourSlots.Count();
            var holidays = db.Holidays.Count();
            var comments = db.Comments.Count();
            var commentLikes = db.CommentLikes.Count();
            var commentReactions = db.CommentReactions.Count();
            var shares = db.ObjectShares.Count();
            var watchers = db.ObjectWatchers.Count();
            var tags = db.ObjectTags.Count();

            await SeedAsync(db);

            // validation
            Assert.True(categories > 0);
            Assert.True(workspaces > 0);
            Assert.True(objects > 0);

            Assert.Equal(categories, db.Categories.Count());
            Assert.Equal(tenants, db.Tenants.Count());
            Assert.Equal(groups, db.Groups.Count());
            Assert.Equal(identities, db.Identities.Count());
            Assert.Equal(workspaces, db.Workspaces.Count());
            Assert.Equal(classes, db.Classes.Count());
            Assert.Equal(fields, db.Fields.Count());
            Assert.Equal(forms, db.Forms.Count());
            Assert.Equal(priorities, db.Priorities.Count());
            Assert.Equal(statusCategories, db.StatusCategories.Count());
            Assert.Equal(statuses, db.Statuses.Count());
            Assert.Equal(workflows, db.Workflows.Count());
            Assert.Equal(objects, db.Objects.Count());
            Assert.Equal(sprints, db.Sprints.Count());
            Assert.Equal(insights, db.Insights.Count());
            Assert.Equal(slaPolicies, db.SlaPolicies.Count());
            Assert.Equal(slaTargets, db.SlaTargets.Count());
            Assert.Equal(slaScope, db.SlaScopeRules.Count());
            Assert.Equal(slaEscalations, db.SlaEscalationLevels.Count());
            Assert.Equal(calendars, db.Calendars.Count());
            Assert.Equal(businessHours, db.BusinessHourSlots.Count());
            Assert.Equal(holidays, db.Holidays.Count());
            Assert.Equal(comments, db.Comments.Count());
            Assert.Equal(commentLikes, db.CommentLikes.Count());
            Assert.Equal(commentReactions, db.CommentReactions.Count());
            Assert.Equal(shares, db.ObjectShares.Count());
            Assert.Equal(watchers, db.ObjectWatchers.Count());
            Assert.Equal(tags, db.ObjectTags.Count());
        }

        /// <summary>
        /// Verifies that the calendar seeder produces at least one calendar per class,
        /// that each business-hours calendar has seven weekly slots, and that service-desk
        /// style classes additionally get a night-shift calendar.
        /// </summary>
        [Fact]
        public async Task SeedCalendars()
        {
            // arrange
            var connectionString = $"SeedCalendars_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            Assert.True(db.Calendars.Any(), "expected at least one calendar");
            Assert.True(db.BusinessHourSlots.Any(), "expected at least one business-hour slot");

            // every class should have at least one calendar, except the Page classes of the
            // home pages
            var pageClassIds = HomePageClassIds(db);
            var classes = db.Classes.ToList().Where(c => !pageClassIds.Contains(c.Id)).ToList();
            foreach (var cls in classes)
            {
                Assert.True
                (
                    db.Calendars.Any(c => c.ClassId == cls.Id),
                    $"expected at least one calendar for class {cls.Name}"
                );
            }

            // Incident gets three calendars (Standard, 24/7, Night-shift)
            var incident = db.Classes.Single(c => c.Name == "Incident");
            var incidentCalendars = db.Calendars.Where(c => c.ClassId == incident.Id).ToList();
            Assert.Equal(3, incidentCalendars.Count);
            Assert.Contains(incidentCalendars, c => c.Name.Contains("Standard"));
            Assert.Contains(incidentCalendars, c => c.Name.Contains("24 / 7"));
            Assert.Contains(incidentCalendars, c => c.Name.Contains("Night shift"));

            // a Standard calendar should have 7 weekly slots and German holidays
            var standard = db.Calendars
                .Where(c => c.Name == "Standard · Europe/Berlin")
                .Select(c => c.Id)
                .First();
            Assert.Equal(7, db.BusinessHourSlots.Count(b => b.CalendarId == standard));
            Assert.Contains(db.Holidays.Where(h => h.CalendarId == standard).ToList(), h => h.Name == "New Year's Day");
        }

        /// <summary>
        /// Verifies that the SLA seeder produces a class-specific policy catalogue and that
        /// the support-desk style classes get multiple policies (P1, P2, P3, VIP, draft, inactive).
        /// </summary>
        [Fact]
        public async Task SeedSlaPolicies()
        {
            // arrange
            var connectionString = $"SeedSlaPolicies_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            Assert.True(db.SlaPolicies.Any(), "expected at least one SLA policy");
            Assert.True(db.SlaTargets.Any(), "expected at least one SLA target");

            // each seeded class should have at least one policy, except the Page classes of the
            // home pages
            var pageClassIds = HomePageClassIds(db);
            var classes = db.Classes.ToList().Where(c => !pageClassIds.Contains(c.Id)).ToList();
            foreach (var cls in classes)
            {
                Assert.True
                (
                    db.SlaPolicies.Any(p => p.ClassId == cls.Id),
                    $"expected at least one policy for class {cls.Name}"
                );
            }

            // Incident class gets the richer catalogue (6 policies including draft + inactive)
            var incident = db.Classes.Single(c => c.Name == "Incident");
            var incidentPolicies = db.SlaPolicies.Where(p => p.ClassId == incident.Id).ToList();
            Assert.Equal(6, incidentPolicies.Count);
            Assert.Contains(incidentPolicies, p => p.State == Model.Entities.SlaPolicyState.Draft);
            Assert.Contains(incidentPolicies, p => p.State == Model.Entities.SlaPolicyState.Inactive);
            Assert.Contains(incidentPolicies, p => p.State == Model.Entities.SlaPolicyState.Active);

            // every Active/Inactive policy should be linked to a Calendar of its class
            var classCalendarIds = db.Calendars.ToDictionary(c => c.Id, c => c.ClassId);
            foreach (var policy in incidentPolicies)
            {
                Assert.True(policy.CalendarId.HasValue, $"policy {policy.Name} expected to reference a calendar");
                Assert.Equal(incident.Id, classCalendarIds[policy.CalendarId.Value]);
            }
        }

        /// <summary>
        /// Verifies that each record has a conversation and that the pilot incident shows
        /// coordination between the depot and firmware teams.
        /// </summary>
        [Fact]
        public async Task SeedComments()
        {
            // arrange
            var connectionString = $"SeedComments_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            Assert.True(db.Comments.Any(), "expected at least one seeded comment");

            // every seeded object should have at least one top-level comment, except the home
            // pages, which take none
            var homeIds = HomePageIds(db);
            var objects = db.Objects.ToList().Where(o => !homeIds.Contains(o.Id)).ToList();
            foreach (var obj in objects)
            {
                Assert.True
                (
                    db.Comments.Any(c => c.ObjectId == obj.Id && c.ParentCommentId == null),
                    $"expected at least one top-level comment for object {obj.Key}"
                );
            }

            // at least one comment should carry a reply (exercises the parent FK path)
            Assert.True(db.Comments.Any(c => c.ParentCommentId.HasValue), "expected at least one nested reply across all seed threads");

            // at least one comment should be pinned (exercises the IsPinned path)
            Assert.True(db.Comments.Any(c => c.IsPinned), "expected at least one pinned comment");

            // at least one like and one reaction should be seeded (exercises the
            // CommentLike + CommentReaction tables)
            Assert.True(db.CommentLikes.Any(), "expected at least one seeded comment like");
            Assert.True(db.CommentReactions.Any(), "expected at least one seeded comment reaction");

            var incident = db.Objects.Single(o => o.Summary == "Hamburg A03 Window Parade lap missing from ParadeDesk");
            var thread = db.Comments.Where(c => c.ObjectId == incident.Id).ToList();
            var first = Assert.Single(thread, comment => comment.IsPinned);
            Assert.Contains(thread, comment => ProseText.Images(comment.Content).Count > 0);
            Assert.Contains("\"type\":\"ul\"", first.Content);
            Assert.All(db.Comments, comment => Assert.True(EditorState.IsState(comment.Content)));
            var reply = Assert.Single(thread, comment => comment.ParentCommentId == first.Id);
            Assert.Contains("14:02", first.Content);
            Assert.Contains("14:03", reply.Content);
            Assert.Equal(DemoSeeder.AliceId, first.AuthorId);
            Assert.Equal("Engineering", db.Identities.Single(x => x.Id == reply.AuthorId).Department);
            Assert.All(thread, comment => Assert.True(comment.Created > incident.Created));

            var threadSizes = db.Comments.ToList().GroupBy(comment => comment.ObjectId).Select(group => group.Count()).ToHashSet();
            Assert.True(threadSizes.SetEquals([1, 2, 3, 4, 5]));
            Assert.Contains(db.Comments, x => x.Content.Contains("cloud-anchor-press-card.txt"));
            Assert.Contains(db.Attachments, x => x.FileName == "equipment-return-checklist.txt");
        }

        /// <summary>
        /// Verifies that the seeded fields span every <see cref="Model.Entities.FieldType"/> rather
        /// than being all-string, so the forms rendered from seed data show a variety of types.
        /// </summary>
        [Fact]
        public async Task SeedFieldsCoverAllFieldTypes()
        {
            // arrange
            var connectionString = $"SeedFieldTypes_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            var seededTypes = db.Fields.Select(f => f.FieldType).Distinct().ToHashSet();

            foreach (var type in Enum.GetValues<Model.Entities.FieldType>())
            {
                Assert.Contains(type, seededTypes);
            }
        }

        /// <summary>
        /// Verifies that no class receives two fields of the same name.
        /// </summary>
        /// <remarks>
        /// A field is unique per class and name (see the index on <c>ClassId, Name</c>), but
        /// the in-memory provider the seeder tests run against does not enforce a unique
        /// index — a duplicate therefore passes here and only fails on a real database, at
        /// startup, where it takes the whole seeding with it. The invariant is asserted
        /// explicitly instead.
        /// </remarks>
        [Fact]
        public async Task SeedFieldNamesAreUniquePerClass()
        {
            // arrange
            var connectionString = $"SeedFieldNames_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            var duplicates = db.Fields
                .ToList()
                .GroupBy(f => (f.ClassId, f.Name))
                .Where(g => g.Count() > 1)
                .Select(g => $"{g.Key.Name} ({g.Count()}x)")
                .ToList();

            Assert.True(duplicates.Count == 0, $"duplicate field names: {string.Join(", ", duplicates)}");
        }

        /// <summary>
        /// Verifies that the seeded workflow-typed field is linked to a workflow of its class,
        /// i.e. its <see cref="Model.Entities.Field.WorkflowId"/> is populated and references an
        /// existing workflow.
        /// </summary>
        [Fact]
        public async Task SeedWorkflowFieldIsLinkedToWorkflow()
        {
            // arrange
            var connectionString = $"SeedWorkflowField_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            var incident = db.Classes.Single(c => c.Name == "Incident");
            var workflowFields = db.Fields
                .Where(f => f.ClassId == incident.Id && f.FieldType == Model.Entities.FieldType.Workflow)
                .ToList();

            Assert.NotEmpty(workflowFields);

            var workflowIds = db.Workflows
                .Where(w => w.ClassId == incident.Id)
                .Select(w => w.Id)
                .ToHashSet();

            Assert.All(workflowFields, f =>
            {
                Assert.True(f.WorkflowId.HasValue, $"workflow field {f.Name} expected a WorkflowId");
                Assert.Contains(f.WorkflowId.Value, workflowIds);
            });
        }

        /// <summary>
        /// Verifies that intake and operational review forms contain the fields needed
        /// for their phase and that recovery uses the review screen.
        /// </summary>
        [Fact]
        public async Task SeedIncidentIntakeAndRecoveryForms()
        {
            // arrange
            await using var db = InMemoryDbContextFactory.Create($"SeedIncidentForms_{Guid.NewGuid()}");

            // act
            await SeedAsync(db);

            // validation
            var incident = db.Classes.Single(c => c.Name == "Incident");
            var create = db.Forms.Single(f => f.ClassId == incident.Id && f.FormType == Model.Entities.FormType.Create);
            var intake = Assert.Single(db.FormTabs.Where(t => t.FormId == create.Id));
            var fields = db.Fields.Where(f => f.ClassId == incident.Id).ToDictionary(f => f.Id, f => f.Name);
            var intakeNames = db.FormElements.OfType<Model.Entities.FormFieldRefElement>()
                .Where(element => element.FormTabId == intake.Id).OrderBy(element => element.Position)
                .ToList().Select(element => fields[element.FieldId]);
            Assert.Equal(["Description", "Depot", "ObservedSymptom", "Priority"], intakeNames);

            var workflow = db.Workflows.Single(w => w.ClassId == incident.Id);
            var recovery = db.Transitions.Single(t => t.WorkflowId == workflow.Id && t.Name == "Verify recovery");
            var review = db.Forms.Single(f => f.Id == recovery.ScreenFormId);
            var reviewTab = Assert.Single(db.FormTabs.Where(t => t.FormId == review.Id));
            var reviewNames = db.FormElements.OfType<Model.Entities.FormFieldRefElement>()
                .Where(element => element.FormTabId == reviewTab.Id).ToList().Select(element => fields[element.FieldId]);
            Assert.Contains("RecoveryEvidence", reviewNames);
        }

        /// <summary>
        /// Verifies that the objects tab views are seeded per kind: every workspace that
        /// receives views gets one issue tab set (Issues, Dashboard, Kanban, Scrum) and one
        /// asset tab set (Assets, Dashboard, Kanban) — no table or list tab, the asset set
        /// omits the Scrum board — each in its own display
        /// order starting at zero, and that all of them are active.
        /// </summary>
        [Fact]
        public async Task SeedObjectViews()
        {
            // arrange
            var connectionString = $"SeedObjectViews_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            Assert.True(db.ObjectViews.Any(), "expected at least one seeded object view");

            var expectedIssueOrder = new[]
            {
                Model.Entities.ObjectViewType.Issues,
                Model.Entities.ObjectViewType.Dashboard,
                Model.Entities.ObjectViewType.Kanban,

                // the sprint board and the backlog share one seeded tab now; it is persisted
                // as ScrumSprint, and ScrumBacklog is no longer seeded
                Model.Entities.ObjectViewType.ScrumSprint
            };

            var expectedAssetOrder = new[]
            {
                Model.Entities.ObjectViewType.Assets,
                Model.Entities.ObjectViewType.Dashboard,
                Model.Entities.ObjectViewType.Kanban
            };

            var acmeId = db.Workspaces.Single(workspace => workspace.Key == "ACME").Id;
            var expectedAcmeOrder = new[]
            {
                Model.Entities.ObjectViewType.Issues,
                Model.Entities.ObjectViewType.Dashboard,
                Model.Entities.ObjectViewType.Dashboard
            };

            // each kind keeps its own tab set within a workspace
            var byWorkspaceKind = db.ObjectViews
                .ToList()
                .GroupBy(v => (v.WorkspaceId, v.Kind))
                .ToList();

            Assert.NotEmpty(byWorkspaceKind);

            foreach (var group in byWorkspaceKind)
            {
                var ordered = group.OrderBy(v => v.Order).ToList();
                var expectedOrder = group.Key.WorkspaceId == acmeId
                    ? expectedAcmeOrder
                    : group.Key.Kind == Model.Entities.ObjectKind.Asset ? expectedAssetOrder : expectedIssueOrder;

                // one view per type of the kind, in the canonical display order
                Assert.Equal(expectedOrder.Length, ordered.Count);
                Assert.Equal(expectedOrder, ordered.Select(v => v.ViewType).ToArray());
                Assert.Equal(Enumerable.Range(0, expectedOrder.Length).ToArray(), ordered.Select(v => v.Order).ToArray());

                // all seeded views are active and carry a name
                Assert.All(ordered, v => Assert.Equal(Model.Entities.ObjectViewState.Active, v.State));
                Assert.All(ordered, v => Assert.False(string.IsNullOrWhiteSpace(v.Name)));
            }

            // both kinds are represented for every workspace that receives views
            var kindsPerWorkspace = db.ObjectViews
                .ToList()
                .GroupBy(v => v.WorkspaceId)
                .ToList();

            Assert.All(kindsPerWorkspace, g =>
            {
                var kinds = g.Select(v => v.Kind).Distinct().ToList();
                Assert.Contains(Model.Entities.ObjectKind.Issue, kinds);
                if (g.Key != acmeId)
                {
                    Assert.Contains(Model.Entities.ObjectKind.Asset, kinds);
                }
            });
        }

        /// <summary>
        /// Verifies that the sprints are seeded: every concrete workspace gets one completed, one
        /// active and one planned sprint, a share of the workspace issues is committed
        /// to the completed and active sprints through planning rows with dense 1-based
        /// ranks per group, no other kind is planned, and most estimate fields carry
        /// story points.
        /// </summary>
        [Fact]
        public async Task SeedSprints()
        {
            // arrange
            var connectionString = $"SeedSprints_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            Assert.True(db.Sprints.Any(), "expected at least one seeded sprint");

            foreach (var workspace in db.Workspaces.ToList())
            {
                var sprints = db.Sprints.Where(s => s.WorkspaceId == workspace.Id).ToList();

                if (workspace.Abstract)
                {
                    Assert.Empty(sprints);
                    continue;
                }

                // one sprint per lifecycle state, exactly one active
                Assert.Equal(3, sprints.Count);
                Assert.Single(sprints, s => s.State == Model.Entities.SprintState.Completed);
                Assert.Single(sprints, s => s.State == Model.Entities.SprintState.Active);
                Assert.Single(sprints, s => s.State == Model.Entities.SprintState.Planned);
                Assert.All(sprints, s => Assert.False(string.IsNullOrWhiteSpace(s.Name)));
                Assert.All(sprints, s => Assert.True(s.Start.HasValue && s.End.HasValue && s.Start < s.End));

                var active = sprints.Single(s => s.State == Model.Entities.SprintState.Active);

                // only issues are planned work; documents and blog posts have no planning
                var objects = db.Objects.Where(o => o.WorkspaceId == workspace.Id).ToList();
                var plannings = db.ObjectPlannings.ToList()
                    .Where(p => objects.Any(o => o.Id == p.ObjectId))
                    .ToDictionary(p => p.ObjectId);

                Assert.All(plannings.Keys, id => Assert.Equal(Model.Entities.ObjectKind.Issue, objects.Single(o => o.Id == id).Kind));

                if (plannings.Count == 0)
                {
                    continue;
                }

                // the active sprint carries issues, the backlog is non-empty, and the
                // ranks per group are dense and 1-based
                var committed = plannings.Values.Where(p => p.SprintId == active.Id).OrderBy(p => p.Rank).ToList();
                var backlog = plannings.Values.Where(p => p.SprintId == null).OrderBy(p => p.Rank).ToList();

                Assert.NotEmpty(committed);
                Assert.NotEmpty(backlog);
                Assert.Equal(Enumerable.Range(1, committed.Count), committed.Select(p => p.Rank));
                Assert.Equal(Enumerable.Range(1, backlog.Count), backlog.Select(p => p.Rank));

                // the issues of the active sprint changed status one after another within the
                // sprint, so its burndown has a history to measure
                var issueIds = committed.Select(p => p.ObjectId).ToList();
                var moves = db.Commits
                    .Where(c => issueIds.Contains(c.ObjectId) && c.Type == Model.Entities.CommitType.Transitioned)
                    .Select(c => c.Created)
                    .ToList();

                Assert.All(moves, x => Assert.InRange(x, active.Start.Value, DateTime.UtcNow));

                if (moves.Count > 1)
                {
                    Assert.True(moves.Distinct().Count() > 1, "the transitions are spread across the sprint");
                }
            }

            // most estimate fields carry story points, some are deliberately left open
            var estimateFields = db.Fields.Where(f => f.FieldType == Model.Entities.FieldType.Estimate).Select(f => f.Id).ToList();
            var estimates = db.Values.Where(v => estimateFields.Contains(v.FieldId)).Select(v => v.Data).ToList();

            Assert.NotEmpty(estimates);
            Assert.All(estimates, x => Assert.True(int.TryParse(x, out var points) && points > 0, $"'{x}' is no story point estimate"));
        }

        /// <summary>
        /// Verifies that the object-kind partition is seeded: objects of the
        /// documentation-like classes become documents arranged into a page tree, the
        /// release objects become blog posts with creation dates spread over several
        /// months, the Asset class objects become assets, and every other object keeps
        /// the default issue kind.
        /// </summary>
        [Fact]
        public async Task SeedObjectKinds()
        {
            // arrange
            var connectionString = $"SeedObjectKinds_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation — the class is the source of the kind: the documentation-like
            // classes are document classes, the release class is a blog class, and
            // every other class keeps the default issue kind
            var documentClassIds = db.Classes
                .Where(c => c.Name == "Documentation" || c.Name == "Knowledge" || c.Name == "Specification" || c.Name == "Calculation" || c.Name == "Page" || c.Name == "CorporateHandbook")
                .Select(c => c.Id)
                .ToHashSet();

            Assert.NotEmpty(documentClassIds);
            Assert.All(db.Classes.Where(c => documentClassIds.Contains(c.Id)).ToList(),
                c => Assert.Equal(Model.Entities.ObjectKind.Document, c.Kind));
            Assert.All(db.Classes.Where(c => c.Name == "Release" || c.Name == "Announcement" || c.Name == "ProductNews").ToList(),
                c => Assert.Equal(Model.Entities.ObjectKind.Blog, c.Kind));
            Assert.All(db.Classes.Where(c => c.Name == "Asset").ToList(),
                c => Assert.Equal(Model.Entities.ObjectKind.Asset, c.Kind));
            Assert.All(db.Classes.Where(c => c.Name == "Page").ToList(),
                c => Assert.Equal(Model.Entities.ObjectKind.Document, c.Kind));
            Assert.All(db.Classes.Where(c => c.Name != "Documentation" && c.Name != "Knowledge" && c.Name != "Specification" && c.Name != "Calculation" && c.Name != "CorporateHandbook" && c.Name != "ProductNews" && c.Name != "Release" && c.Name != "Announcement" && c.Name != "Asset" && c.Name != "Page").ToList(),
                c => Assert.Equal(Model.Entities.ObjectKind.Issue, c.Kind));

            // the renderer is the other half of the presentation: the seed carries one
            // document class of each, so both surfaces of the document kind are reachable
            // without an administrator having configured anything first. Everything else
            // names none and follows the default of its kind.
            Assert.All(db.Classes.Where(c => c.Name == "Specification").ToList(),
                c => Assert.Equal(Model.Entities.ObjectRenderer.Form, c.Renderer));
            Assert.All(db.Classes.Where(c => c.Name == "Calculation").ToList(),
                c => Assert.Equal(Model.Entities.ObjectRenderer.Spreadsheet, c.Renderer));
            Assert.All(db.Classes.Where(c => c.Name != "Specification" && c.Name != "Calculation").ToList(),
                c => Assert.Null(c.Renderer));

            // a spreadsheet document carries a workbook the framework reads back, with the
            // sheets and the calculated totals the workbook dialog would have saved
            var calculationIds = db.Classes.Where(c => c.Name == "Calculation").Select(c => c.Id).ToHashSet();
            var workbooks = db.Objects.Where(o => calculationIds.Contains(o.ClassId)).ToList();

            Assert.Equal(20, workbooks.Count);
            Assert.All(workbooks, o =>
            {
                Assert.True(WebExpress.WebUI.WebSpreadsheet.SpreadsheetWorkbook.TryParse(o.Description, out var workbook), $"{o.Key} carries no workbook.");
                Assert.Equal(2, workbook.Sheets.Count);
                Assert.Contains(workbook.Sheets[0].EnumerateCells(), x => x.Cell.Formula is not null);
            });

            var documents = db.Objects.Where(o => documentClassIds.Contains(o.ClassId)).ToList();
            Assert.NotEmpty(documents);
            Assert.All(documents, o => Assert.Equal(Model.Entities.ObjectKind.Document, o.Kind));

            // the documents form a tree: some roots, the rest nested beneath them
            var documentIds = documents.Select(o => o.Id).ToHashSet();
            Assert.Contains(documents, o => o.ParentId == null);
            Assert.Contains(documents, o => o.ParentId.HasValue);
            Assert.All(documents.Where(o => o.ParentId.HasValue), o => Assert.Contains(o.ParentId!.Value, documentIds));

            // every issue class owns one small containment group, so the tree the issue
            // overview draws is exercised out of the box rather than only where a user
            // happened to nest something. without it the expander has nothing to draw and
            // the feature is indistinguishable from a broken one
            var issueClassIds = db.Classes
                .Where(c => c.Kind == Model.Entities.ObjectKind.Issue)
                .Select(c => c.Id)
                .ToHashSet();

            Assert.NotEmpty(issueClassIds);

            var issues = db.Objects.Where(o => issueClassIds.Contains(o.ClassId)).ToList();
            var issueIds = issues.Select(o => o.Id).ToHashSet();

            Assert.Contains(issues, o => o.ParentId.HasValue);
            Assert.All(issues.Where(o => o.ParentId.HasValue), o => Assert.Contains(o.ParentId!.Value, issueIds));

            // the group is one parent with children per class, and the parent is itself a
            // root — a chain would page differently than the overview assumes
            foreach (var classId in issueClassIds)
            {
                var owned = issues.Where(o => o.ClassId == classId).ToList();
                if (owned.Count < 20)
                {
                    Assert.All(owned, o => Assert.Null(o.ParentId));
                    continue;
                }

                var parents = owned.Where(o => o.ParentId.HasValue).Select(o => o.ParentId!.Value).Distinct().ToList();

                Assert.Single(parents);
                Assert.Contains(owned, o => o.Id == parents[0] && o.ParentId == null);

                // most of the class stays flat, so the overview is not a wall of nested rows
                Assert.True(owned.Count(o => o.ParentId == null) > owned.Count(o => o.ParentId.HasValue));
            }

            // validation — blog posts: every Release object is a blog post and the
            // staggered creation dates span more than one month (feeding the timeline)
            var blogClassIds = db.Classes
                .Where(c => c.Name == "Release" || c.Name == "Announcement" || c.Name == "ProductNews")
                .Select(c => c.Id)
                .ToHashSet();

            Assert.NotEmpty(blogClassIds);

            var posts = db.Objects.Where(o => blogClassIds.Contains(o.ClassId)).ToList();
            Assert.NotEmpty(posts);
            Assert.All(posts, o => Assert.Equal(Model.Entities.ObjectKind.Blog, o.Kind));
            Assert.Equal(14, posts.Count);
            var resources = typeof(DemoSeeder).Assembly.GetManifestResourceNames();
            Assert.All(posts, post =>
            {
                using var json = JsonDocument.Parse(post.Description);
                var blocks = json.RootElement.GetProperty("doc").GetProperty("children");
                var image = blocks[1].GetProperty("children")[0];
                Assert.Equal("image", image.GetProperty("type").GetString());
                var attributes = image.GetProperty("attrs");
                Assert.Contains("KleeneStar.Seeder.Assets.img/" + Path.GetFileName(attributes.GetProperty("src").GetString()), resources);
                Assert.False(string.IsNullOrWhiteSpace(attributes.GetProperty("alt").GetString()));
            });
            Assert.True(posts.Select(o => (o.Created.Year, o.Created.Month)).Distinct().Count() > 1,
                "expected the blog posts to spread over more than one month");

            // validation — asset objects: the Asset class is an asset class, so every
            // object of it carries the asset kind
            var assetClassIds = db.Classes
                .Where(c => c.Name == "Asset")
                .Select(c => c.Id)
                .ToHashSet();

            Assert.NotEmpty(assetClassIds);

            var assets = db.Objects.Where(o => assetClassIds.Contains(o.ClassId)).ToList();
            Assert.NotEmpty(assets);
            Assert.All(assets, o => Assert.Equal(Model.Entities.ObjectKind.Asset, o.Kind));

            // validation — everything else keeps the default issue kind
            var otherKinds = db.Objects
                .Where(o => !documentClassIds.Contains(o.ClassId) && !blogClassIds.Contains(o.ClassId) && !assetClassIds.Contains(o.ClassId))
                .Select(o => o.Kind)
                .Distinct()
                .ToList();

            Assert.Equal([Model.Entities.ObjectKind.Issue], otherKinds);
        }

        /// <summary>
        /// Verifies that the customer-portal projection flags are seeded: the service-desk
        /// request types (Ticket, Incident, ServiceRequest) are portal-visible while
        /// internal classes are not, and exactly the "Self-Service Form" of each portal
        /// class is offered as a portal template.
        /// </summary>
        [Fact]
        public async Task SeedPortalFlags()
        {
            // arrange
            var connectionString = $"SeedPortalFlags_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation — class flags
            var portalClassNames = db.Classes
                .Where(c => c.PortalVisible)
                .Select(c => c.Name)
                .OrderBy(n => n)
                .ToList();

            Assert.Equal(["Incident", "ServiceRequest", "Ticket"], portalClassNames);

            // validation — template flags: every portal-template form is the
            // "Self-Service Form" and belongs to a service-desk-capable class.
            var portalTemplates = db.Forms
                .Where(f => f.PortalTemplate)
                .ToList();

            Assert.NotEmpty(portalTemplates);
            Assert.All(portalTemplates, f => Assert.Equal("Self-Service Form", f.Name));

            var portalVisibleClassIds = db.Classes
                .Where(c => c.PortalVisible)
                .Select(c => c.Id)
                .ToHashSet();

            // the portal-visible classes each carry exactly one portal template
            foreach (var classId in portalVisibleClassIds)
            {
                Assert.Single(portalTemplates, f => f.ClassId == classId);
            }
        }
        /// <summary>
        /// Verifies that the landing content of the demo is the pinned documents only: the help
        /// pages are seeded by the plugin KleeneStar.Help, so the demo writes no page into the
        /// service desk that carries a help label. Every pinned object is an active document.
        /// </summary>
        [Fact]
        public async Task SeedLandingContent()
        {
            // arrange
            var connectionString = $"SeedLandingContent_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation: no help page and no help label in the demo data
            Assert.False(db.Objects.Any(x => x.Key.StartsWith("SD-9")));
            Assert.False(db.ObjectTags.Any(x => x.Name == "help" || x.Name == "faq" || x.Name == "first steps"));

            // validation: the pinned area has something to show
            var pinned = db.ObjectTags
                .Where(x => x.Name == "pinned")
                .Join(db.Objects, tag => tag.ObjectId, obj => obj.Id, (tag, obj) => obj)
                .ToList();

            Assert.NotEmpty(pinned);
            Assert.All(pinned, x => Assert.Equal(Model.Entities.ObjectKind.Document, x.Kind));
            Assert.All(pinned, x => Assert.Equal(Model.Entities.WorkspaceState.Active, x.State));
        }

        /// <summary>
        /// Verifies that seeding the landing content twice adds nothing the second time: the
        /// step runs on every start.
        /// </summary>
        [Fact]
        public async Task SeedLandingContentIsIdempotent()
        {
            // arrange
            var connectionString = $"SeedLandingContentIsIdempotent_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            await SeedAsync(db);

            var labels = db.ObjectTags.Count(x => x.Name == "Pinned");

            // act
            await SeedAsync(db);

            // validation
            Assert.Equal(labels, db.ObjectTags.Count(x => x.Name == "Pinned"));
        }

        /// <summary>
        /// Verifies that a help page an earlier seed wrote into the service desk is retired: its
        /// help label is removed and it is archived, while a page somebody retitled keeps its
        /// label and state.
        /// </summary>
        [Fact]
        public async Task RetireLandingPagesArchivesTheFormerHelpPages()
        {
            // arrange
            var connectionString = $"RetireLandingPages_{Guid.NewGuid()}";
            var serviceDesk = Guid.Parse("F027A791-4219-4B1D-BA7C-2E7757091AAA");
            var knowledge = Guid.Parse("4F80098A-C986-415A-9288-1C85232C27C9");

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            await SeedAsync(db);

            Model.Entities.Object legacy(string key, string summary) => new()
            {
                Id = Guid.NewGuid(),
                Key = key,
                Summary = summary,
                Description = "Seeded before the help moved.",
                Kind = Model.Entities.ObjectKind.Document,
                State = Model.Entities.WorkspaceState.Active,
                WorkspaceId = serviceDesk,
                ClassId = knowledge,
                Created = DateTime.UtcNow,
                Updated = DateTime.UtcNow
            };

            var seeded = legacy("SD-9000", "Create an issue");
            var rewritten = legacy("SD-9005", "Who may read my ticket?");

            db.Objects.AddRange(seeded, rewritten);
            db.ObjectTags.Add(new Model.Entities.ObjectTag { ObjectId = seeded.Id, Name = "Help", Color = "#0dcaf0", Created = DateTime.UtcNow });
            db.ObjectTags.Add(new Model.Entities.ObjectTag { ObjectId = rewritten.Id, Name = "FAQ", Color = "#0dcaf0", Created = DateTime.UtcNow });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // act
            await SeedAsync(db);

            // validation
            Assert.Equal(Model.Entities.WorkspaceState.Archived, db.Objects.AsNoTracking().Single(x => x.Id == seeded.Id).State);
            Assert.False(db.ObjectTags.Any(x => x.ObjectId == seeded.Id));
            Assert.Equal(Model.Entities.WorkspaceState.Active, db.Objects.AsNoTracking().Single(x => x.Id == rewritten.Id).State);
            Assert.True(db.ObjectTags.Any(x => x.ObjectId == rewritten.Id && x.Name == "faq"));
        }

        /// <summary>
        /// Verifies that shares and watchers are seeded, that every row points at an
        /// existing identity and object, and that the admin identity — whom a demo
        /// installation is normally read as — receives some of each. An entry path that is
        /// empty for whoever is looking demonstrates nothing.
        /// </summary>
        [Fact]
        public async Task SeedSharesAndWatchers()
        {
            // arrange
            var connectionString = $"SeedSharesAndWatchers_{Guid.NewGuid()}";
            var admin = Guid.Parse("77087646-B13A-44B1-9BAC-6E66443CEDFD");

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation — both sets are populated
            var shares = db.ObjectShares.ToList();
            var watchers = db.ObjectWatchers.ToList();

            Assert.NotEmpty(shares);
            Assert.NotEmpty(watchers);

            // validation — every row points at rows that exist
            var objectIds = db.Objects.Select(x => x.Id).ToHashSet();
            var identityIds = db.Identities.Select(x => x.Id).ToHashSet();

            Assert.All(shares, x => Assert.Contains(x.ObjectId, objectIds));
            Assert.All(shares, x => Assert.Contains(x.IdentityId, identityIds));
            Assert.All(watchers, x => Assert.Contains(x.ObjectId, objectIds));
            Assert.All(watchers, x => Assert.Contains(x.IdentityId, identityIds));

            // validation — the admin sees both entry paths populated
            Assert.Contains(shares, x => x.IdentityId == admin);
            Assert.Contains(watchers, x => x.IdentityId == admin);

            // validation — shares and watches land on different objects, so the two paths
            // are not two names for the same list
            var sharedObjects = shares.Select(x => x.ObjectId).ToHashSet();
            var watchedObjects = watchers.Select(x => x.ObjectId).ToHashSet();

            Assert.False(sharedObjects.SetEquals(watchedObjects));
        }

        /// <summary>
        /// Verifies that every preset a seeded template carries names a field of the
        /// template's class, and a value that field offers where it offers a fixed set - a
        /// priority of the class for a priority field, one of the options for a selection.
        /// A preset on a field the class lacks is dropped on creation, and one naming a value
        /// the input does not offer selects nothing in the create form; either way the object
        /// comes out without the value the template was picked for.
        /// </summary>
        [Fact]
        public async Task SeedTemplatePresetsNameFieldsAndValuesOfTheirClass()
        {
            // arrange
            var connectionString = $"SeedTemplatePresetsNameFieldsAndValuesOfTheirClass_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            var templates = db.Templates
                .Where(x => x.Presets != null)
                .ToList();

            Assert.NotEmpty(templates);

            foreach (var template in templates)
            {
                var fields = db.Fields
                    .Where(x => x.ClassId == template.ClassId)
                    .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);
                var priorities = db.Priorities
                    .Where(x => x.ClassId == template.ClassId)
                    .Select(x => x.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                var presets = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(template.Presets);

                Assert.NotNull(presets);

                foreach (var (name, value) in presets!)
                {
                    Assert.True(fields.TryGetValue(name, out var field), $"{template.Name}: presets '{name}', which its class has no field for.");

                    switch (field!.FieldType)
                    {
                        case Model.Entities.FieldType.Priority:
                            Assert.True(priorities.Contains(value), $"{template.Name}: presets priority '{value}', which its class does not define.");
                            break;

                        case Model.Entities.FieldType.Selection:
                            Assert.Contains(value, field.Options);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Verifies that HR and commercial workspaces are reserved for the responsible
        /// teams, while shared workspaces retain the normal signed-in access profile.
        /// </summary>
        [Fact]
        public async Task SeedWorkspacePermissions()
        {
            // arrange
            var connectionString = $"SeedWorkspacePermissions_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            var grants = db.PermissionAssignments.ToList();

            Assert.NotEmpty(db.Workspaces);

            foreach (var workspace in db.Workspaces.ToList())
            {
                var mine = grants.Where(x => x.Scope == WorkspacePermissionDefaults.Scope && x.ScopeId == workspace.Id.ToString()).ToList();

                Assert.Contains(mine, x => x.GroupId == Model.Entities.Group.AdministratorsId && x.Policy == WorkspacePermissionDefaults.AdminPolicy);
                var editor = Assert.Single(mine, x => x.Policy == WorkspacePermissionDefaults.EditPolicy);
                var group = db.Groups.Single(x => x.Id == editor.GroupId);
                switch (workspace.Key)
                {
                    case "HR":
                        Assert.Equal("People Operations", group.Name);
                        break;
                    case "FIN":
                    case "PROC":
                        Assert.Equal("Finance & Procurement", group.Name);
                        break;
                    default:
                        Assert.Equal(Model.Entities.Group.AuthenticatedId, group.Id);
                        break;
                }
            }

            Assert.DoesNotContain(grants, x => x.GroupId == Model.Entities.Group.AnonymousId);
        }

        /// <summary>
        /// Verifies that a store seeded earlier gets the built-in groups on the next start - a
        /// template needs them to grant to - but keeps the grants (or the lack of them) its
        /// administrators left it with: the defaults are written only in the run that seeds the
        /// workspaces.
        /// </summary>
        [Fact]
        public async Task SeedBuiltInGroupsIntoAnEarlierStoreWithoutGranting()
        {
            // arrange
            var connectionString = $"SeedBuiltInGroupsIntoAnEarlierStore_{Guid.NewGuid()}";

            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                await SeedAsync(db);

                // the state of a store seeded before either existed
                db.PermissionAssignments.RemoveRange(db.PermissionAssignments);
                db.Groups.RemoveRange(db.Groups.Where(x => x.Id == Model.Entities.Group.AuthenticatedId || x.Id == Model.Entities.Group.AnonymousId));
                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            }

            // act
            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                await SeedAsync(db);
            }

            // validation
            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                Assert.Contains(db.Groups, x => x.Id == Model.Entities.Group.AuthenticatedId);
                Assert.Contains(db.Groups, x => x.Id == Model.Entities.Group.AnonymousId);
                Assert.Empty(db.PermissionAssignments);
            }
        }


        /// <summary>
        /// Verifies that every seeded workspace gets its home page: a document of its own, named
        /// by the workspace, outside the page tree, without comments, in a class rendered as
        /// prose. Each page begins with its own banner, and another seed run backfills only the
        /// banner of an untouched page without a draft.
        /// </summary>
        [Fact]
        public async Task SeedWorkspaceHomes()
        {
            // arrange
            var connectionString = $"SeedWorkspaceHomes_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            // act
            await SeedAsync(db);

            // validation
            var workspaces = db.Workspaces.ToList();

            Assert.NotEmpty(workspaces);

            var banners = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var workspace in workspaces)
            {
                Assert.True(workspace.HomeId.HasValue, $"expected a home page for workspace {workspace.Key}");

                var home = db.Objects.Single(o => o.Id == workspace.HomeId);
                var host = db.Classes.Single(c => c.Id == home.ClassId);

                Assert.Equal(workspace.Id, home.WorkspaceId);
                Assert.Equal(Model.Entities.ObjectKind.Document, home.Kind);
                Assert.Null(home.ParentId);
                Assert.False(db.Objects.Any(o => o.ParentId == home.Id));
                Assert.False(db.Comments.Any(c => c.ObjectId == home.Id));
                Assert.StartsWith(workspace.Key + "-", home.Key);
                Assert.Contains("\"type\":\"h2\"", home.Description);
                Assert.Equal(Model.Entities.ObjectKind.Document, host.Kind);
                Assert.True(host.Renderer is null || host.Renderer == Model.Entities.ObjectRenderer.Prose);

                var name = $"home-{workspace.Key.ToLowerInvariant()}.svg";
                Assert.Equal([$"/kleenestar/kleenestar.seeder/assets/img/{name}"], ProseText.Images(home.Description));
                using var asset = typeof(DemoSeeder).Assembly.GetManifestResourceStream($"KleeneStar.Seeder.Assets.img/{name}");
                Assert.NotNull(asset);
                var svg = XDocument.Load(asset).Root;
                var ns = svg.Name.Namespace;
                Assert.Equal("0 0 1200 300", (string)svg.Attribute("viewBox"));
                Assert.Contains(svg.Descendants(ns + "text"), text => text.Value == workspace.Key);
                banners.Add(workspace.Key, home.Description);
            }

            // the service desk home page is in the Knowledge class; the finance workspace has
            // only a spreadsheet document class, so its home page is in a Page class
            string HostOf(string key)
            {
                var homeId = workspaces.Single(w => w.Key == key).HomeId;
                var classId = db.Objects.Single(o => o.Id == homeId).ClassId;

                return db.Classes.Single(c => c.Id == classId).Name;
            }

            Assert.Equal("Knowledge", HostOf("SD"));
            Assert.Equal("Page", HostOf("FIN"));

            var objects = db.Objects.Count();
            var classes = db.Classes.Count();

            // arrange a legacy page, an edited page and a page with a draft
            var financeHome = workspaces.Single(w => w.Key == "FIN").HomeId.Value;
            var hrHome = workspaces.Single(w => w.Key == "HR").HomeId.Value;
            var productHome = workspaces.Single(w => w.Key == "PM").HomeId.Value;

            // an earlier version stored the page as markup, without the picture it starts with
            var financeBody = EditorState.ToHtml(WithoutBanner(banners["FIN"]));
            var productBody = WithoutBanner(banners["PM"]);
            const string authoredBody = "<p>Welcome from People Operations.</p>";
            const string draftBody = "<p>Product planning draft.</p>";

            db.Objects.Single(o => o.Id == financeHome).Description = financeBody;
            db.Objects.Single(o => o.Id == hrHome).Description = authoredBody;
            db.Objects.Single(o => o.Id == productHome).Description = productBody;
            db.ObjectDrafts.Add(new Model.Entities.ObjectDraft { ObjectId = productHome, Description = draftBody });
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // act
            await SeedAsync(db);

            // validation
            Assert.Equal(objects, db.Objects.Count());
            Assert.Equal(classes, db.Classes.Count());
            Assert.Equal(banners["FIN"], db.Objects.Single(o => o.Id == financeHome).Description);
            Assert.Equal(authoredBody, db.Objects.Single(o => o.Id == hrHome).Description);
            Assert.Equal(productBody, db.Objects.Single(o => o.Id == productHome).Description);
            Assert.Equal(draftBody, db.ObjectDrafts.Single(draft => draft.ObjectId == productHome).Description);
            var companyHome = workspaces.Single(w => w.Key == "ACME").HomeId.Value;
            Assert.Equal(banners["ACME"], db.Objects.Single(o => o.Id == companyHome).Description);
        }

        /// <summary>
        /// Verifies that a referenced document without parent and children but with comments is
        /// not adopted as the home page: the next seed creates a new home page.
        /// </summary>
        /// <summary>
        /// Removes the first block of a seeded home page, its picture.
        /// </summary>
        /// <param name="description">The document.</param>
        /// <returns>The document without the picture.</returns>
        private static string WithoutBanner(string description)
        {
            var document = System.Text.Json.Nodes.JsonNode.Parse(description);
            document["doc"]["children"].AsArray().RemoveAt(0);

            return document.ToJsonString();
        }

        [Fact]
        public async Task SeedWorkspaceHomesLeavesACommentedPageAPage()
        {
            // arrange
            var connectionString = $"SeedWorkspaceHomesCommented_{Guid.NewGuid()}";

            await using var db = InMemoryDbContextFactory.Create(connectionString);

            await SeedAsync(db);

            var workspace = db.Workspaces.Single(w => w.Key == "SD");
            var knowledge = db.Classes.Single(c => c.WorkspaceId == workspace.Id && c.Name == "Knowledge");
            var page = new Model.Entities.Object
            {
                Id = Guid.NewGuid(),
                Key = "SD-8999",
                Summary = "A commented page",
                Description = "Read and discussed.",
                Kind = Model.Entities.ObjectKind.Document,
                State = Model.Entities.WorkspaceState.Active,
                WorkspaceId = workspace.Id,
                ClassId = knowledge.Id,
                Created = DateTime.UtcNow,
                Updated = DateTime.UtcNow
            };

            db.Objects.Add(page);

            // a root document without children: the comment is what keeps it a page
            db.Comments.Add(new Model.Entities.Comment
            {
                Id = Guid.NewGuid(),
                ObjectId = page.Id,
                AuthorId = KleeneStarDbSeeder.AdministratorId,
                Content = "A comment that keeps the page a page.",
                Created = DateTime.UtcNow,
                Updated = DateTime.UtcNow
            });

            workspace.HomeId = page.Id;
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);

            // act
            await SeedAsync(db);

            // validation
            var homeId = db.Workspaces.AsNoTracking().Single(w => w.Key == "SD").HomeId;

            Assert.NotEqual(page.Id, homeId);
            Assert.True(db.Objects.Any(o => o.Id == page.Id));
            Assert.Equal("Knowledge", db.Classes.Single(c => c.Id == db.Objects.Single(o => o.Id == homeId).ClassId).Name);
        }

        /// <summary>
        /// Verifies that every seeded value of a date-typed field is a date: the round-trip format
        /// for a date or calendar field, <c>yyyy-MM-dd - yyyy-MM-dd</c> for a span.
        /// </summary>
        [Fact]
        public async Task SeedDateFieldsWithDates()
        {
            // arrange
            await using var db = InMemoryDbContextFactory.Create($"SeedDateFieldsWithDates_{Guid.NewGuid()}");

            // act
            await SeedAsync(db);

            // validation
            var types = new[] { Model.Entities.FieldType.Date, Model.Entities.FieldType.Calendar, Model.Entities.FieldType.DateRange, Model.Entities.FieldType.CalendarRange };
            var fields = db.Fields.Where(x => types.Contains(x.FieldType)).ToDictionary(x => x.Id, x => x.FieldType);
            var values = db.Values.Where(x => fields.Keys.Contains(x.FieldId)).ToList();

            Assert.Contains(values, x => fields[x.FieldId] == Model.Entities.FieldType.DateRange);
            Assert.Contains(values, x => fields[x.FieldId] == Model.Entities.FieldType.Calendar);

            foreach (var value in values)
            {
                var parts = fields[value.FieldId] is Model.Entities.FieldType.DateRange or Model.Entities.FieldType.CalendarRange
                    ? value.Data.Split(" - ")
                    : [value.Data];

                Assert.All(parts, x => Assert.True(DateTime.TryParse(x, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out _), $"'{value.Data}' is no date"));
            }
        }

        /// <summary>
        /// Verifies that a text placeholder an earlier seed wrote into a date-typed field is replaced
        /// by a date on the next start, in the value and in its history, while a value somebody
        /// entered stays.
        /// </summary>
        [Fact]
        public async Task SeedReplacesDatePlaceholders()
        {
            // arrange
            var connectionString = $"SeedReplacesDatePlaceholders_{Guid.NewGuid()}";
            Guid placeholderId, ownId;

            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                await SeedAsync(db);

                var timeframe = db.Fields.First(x => x.FieldType == Model.Entities.FieldType.DateRange);
                var values = db.Values.Where(x => x.FieldId == timeframe.Id).Take(2).ToList();
                var first = db.Objects.Single(x => x.Id == values[0].ObjectId);

                values[0].Data = $"{timeframe.Name} for {first.Key}";
                values[1].Data = "my own note";
                placeholderId = values[0].Id;
                ownId = values[1].Id;

                foreach (var change in db.Changes.Where(x => x.FieldId == timeframe.Id && db.Commits.Any(c => c.Id == x.CommitId && c.ObjectId == first.Id)))
                {
                    change.NewValue = values[0].Data;
                }

                await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            }

            // act
            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                await SeedAsync(db);
            }

            // validation
            await using (var db = InMemoryDbContextFactory.Create(connectionString))
            {
                var repaired = db.Values.Single(x => x.Id == placeholderId);
                var parts = repaired.Data.Split(" - ");

                Assert.Equal(2, parts.Length);
                Assert.All(parts, x => Assert.True(DateTime.TryParse(x, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _)));
                Assert.Equal("my own note", db.Values.Single(x => x.Id == ownId).Data);

                var commitIds = db.Commits.Where(x => x.ObjectId == repaired.ObjectId).Select(x => x.Id).ToList();
                Assert.DoesNotContain(db.Changes.Where(x => commitIds.Contains(x.CommitId) && x.FieldId == repaired.FieldId), x => x.NewValue != null && x.NewValue.Contains(" for "));
            }
        }

        /// <summary>
        /// Runs the base seed and then the demo seed, the order of a host start.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <returns>A task representing the seeding.</returns>
        private static async Task SeedAsync(KleeneStarDbContext db)
        {
            await KleeneStarDbSeeder.SeedAsync(db);
            await DemoSeeder.SeedAsync(db);
        }

        /// <summary>
        /// Returns the ids of the workspaces' home pages.
        /// </summary>
        /// <param name="db">The seeded context.</param>
        /// <returns>The ids.</returns>
        private static HashSet<Guid> HomePageIds(KleeneStarDbContext db)
        {
            return [.. db.Workspaces.Where(w => w.HomeId.HasValue).Select(w => w.HomeId.Value)];
        }

        /// <summary>
        /// Returns the ids of the Page classes the seeder wrote for the home pages of workspaces
        /// without a prose document class.
        /// </summary>
        /// <param name="db">The seeded context.</param>
        /// <returns>The ids.</returns>
        private static HashSet<Guid> HomePageClassIds(KleeneStarDbContext db)
        {
            return [.. db.Classes.Where(c => c.Name == "Page" && c.Kind == Model.Entities.ObjectKind.Document).Select(c => c.Id)];
        }
    }
}
