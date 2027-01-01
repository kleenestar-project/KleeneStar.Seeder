using KleeneStar.Core.WebControl;
using KleeneStar.Model;
using System.Text.Json.Nodes;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using SeedObject = KleeneStar.Model.Entities.Object;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// The current introduction to ACME Headquarters.
        /// </summary>
        private const string AcmeWelcome = "Welcome to ACME Headquarters. ACME makes playful physical desk objects inspired by KleeneStar. Work queues, approvals and charts give us ideas for small objects with satisfying little rituals. Dr. Vesper Null leads the company. She encourages people to share ideas, help one another and make time for honest feedback.\n";

        /// <summary>
        /// The original introduction, used to identify an untouched home page.
        /// </summary>
        private const string EarlierAcmeWelcome = "Welcome to ACME Headquarters. Dr. Vesper Null founded a premium desk company to pursue the harmless conquest of shelf space. Our collection celebrates excellent workmanship and delightful nonessential rituals.\n";

        /// <summary>
        /// Introduces the abstract development workspace and its departments.
        /// </summary>
        private const string DevelopmentBaseHome =
            "Development defines the classes used by the engineering departments.\n"
            + "# Software Development\nDEVSW handles implementation, sprint planning, release notes and documentation.\n"
            + "# Platform Engineering\nDEVPLAT tracks repositories and build pipelines.\n"
            + "# Software Quality\nDEVQA tracks defects and technical specifications.\n"
            + "# Class inheritance\nChoose the matching shared class when adding a department class.\n"
            + "# Class maintenance\nReview changes to the common class structure with the department that uses it.\n";

        /// <summary>
        /// Introduces the team that builds ParadeDesk in both layouts of the demo.
        /// </summary>
        private const string SoftwareDevelopmentHome =
            "Platform & Firmware builds ParadeDesk for ACME's showroom rehearsals. Ravi owns the staged release and Freya checks that every lap is recorded once.\n"
            + "# Pilot release\n"
            + "- Run the one-lap reconnect fixture and compare the export against the paper entry.\n- Record the build, expected result and original lap IDs.\n- Release to Hamburg first and keep the previous approved build ready.\n"
            + "# Useful reading\n"
            + "Start with Set up a Window Parade demonstration and the latest ParadeDesk release notes.\n";

        /// <summary>
        /// The home pages of the seeded workspaces: the workspace, the id of the <c>Page</c> class
        /// written for a workspace that has no prose document class, its icon, banner key and body.
        /// </summary>
        /// <remarks>
        /// The home page is the dedicated document of a workspace (<see cref="Workspace.HomeId"/>).
        /// It is not part of the page tree, takes no comments and is read and edited on the
        /// document overview. Each home page describes the team's operating procedures.
        /// </remarks>
        private static readonly (string WorkspaceId, string PageClassId, string PageIcon, string BannerKey, string Body)[] WorkspaceHomes =
        [
            (
                AcmeWorkspaceKeyId,
                "94169432-A62B-4A43-AA13-3D0C9A33833F",
                "page-acme",
                "acme",
                AcmeWelcome
                + "# Find your department\n"
                + "The ACME organisation chart names the leads for HR, SD, DEV, FIN, PROD and PROC. Department work stays in the corresponding workspace so company news and company decisions are easy to find here.\n"
                + "# Company desk\n"
                + "Read product launch announcements in Blogs and use Corporate Decision records for matters that require review across departments. Hamburg hosts the Window Parade showroom trials and Rotterdam reviews Pocket Weather samples.\n"
            ),
            (
                "F027A791-4219-4B1D-BA7C-2E7757091AAA",
                "734D29A7-5E80-5117-A335-190EE28EA84D",
                "page-sd",
                "sd",
                "The ACME service desk coordinates ParadeDesk incidents and visitor access for the Hamburg showroom and Rotterdam sample studio. Owen leads the triage rota and Leo coordinates accompanied visits.\n"
                + "# Start of shift\n"
                + "- Read the handover checklist before taking ownership of pending sample resets.\n- Use an incident for a missing rehearsal entry and a service request for access or replacement samples.\n- Record the display table, sample serial and original finish time.\n"
                + "# Recovery decisions\n"
                + "If a rehearsal tablet disconnects, ask the host to continue on the paper sheet. Compare the restored board with the sheet before closing the incident.\n"
            ),
            (
                DevelopmentWorkspaceId,
                "F260FCCD-31FB-5A13-AD61-E4441F9B4636",
                "page-dev",
                "dev",
                SoftwareDevelopmentHome
            ),
            (
                SoftwareWorkspaceId,
                "E190A301-FE66-4157-85EA-F30E52663131",
                "page-dev",
                "devsw",
                SoftwareDevelopmentHome
            ),
            (
                PlatformWorkspaceId,
                "E190A302-FE66-4157-85EA-F30E52663131",
                "page-dev",
                "devplat",
                "Platform Engineering maintains the source and build infrastructure for ParadeDesk.\n"
                + "# Repositories\nUse a Repository record to identify the source location, maintainers and release branch.\n"
                + "# Build pipelines\nTrack build configuration, produced artifacts and verification in a BuildPipeline record.\n"
            ),
            (
                QualityWorkspaceId,
                "E190A303-FE66-4157-85EA-F30E52663131",
                "page-dev",
                "devqa",
                "Software Quality verifies changes against ACME's rehearsal fixtures.\n"
                + "# Defect reports\nCapture reproduction steps, the fixture and the affected build in a Bug record.\n"
                + "# Verification criteria\nRecord the acceptance checks for a change in a Specification.\n"
            ),
            (
                "D651799A-690E-4CFF-AE0C-D3341CA3BBB4",
                "442EC8C3-8A7D-5284-B9E6-FCEAF25E9479",
                "page-cmdb",
                "cmdb",
                "Field Operations and Quality maintain the ACME equipment register. The registry tracks samples, their display locations and the inspection evidence for spare parts.\n"
                + "# Before touching equipment\n"
                + "- Match the printed table label and sample serial to the asset record.\n- Tell the assigned host before removing a display used in a booked session.\n- Keep returned equipment separate from verified spares.\n"
                + "# Quality handover\n"
                + "Lina reviews shade and seam evidence before releasing a replacement felt drop.\n"
            ),
            (
                "9994445E-FDBE-42E2-A3A0-65DF13CB453B",
                "8F308051-5DAB-5835-B772-58FCB908C59F",
                "page-fin",
                "fin",
                "ACME Finance tracks sample spending by studio and cost centre. Henk owns the felt drop order budget and Klara coordinates the invoice match.\n"
                + "# Payment review\n"
                + "- Match quantities and amounts across the order, delivery receipt and invoice.\n- Keep the freight charge separate during reconciliation.\n- Hold a partial delivery invoice until the receipt is cleared.\n"
                + "# Month end\n"
                + "Use the pilot cost workbook to reconcile actual spend and the remaining procurement commitments.\n"
            ),
            (
                "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F",
                "9A5744BA-CEC7-5795-9182-951843AD2E37",
                "page-hr",
                "hr",
                "ACME People Operations handles hiring, onboarding, compensation, sick leave and vacation. Ingrid coordinates hiring and pay reviews, Nadine records staffing and coverage, and Imani runs the employee improvement programme.\n"
                + "# Choose the right record\n"
                + "- Use Hiring for headcount and offer decisions, then link the onboarding checklist after acceptance.\n- Use Salary Review for a proposed increase and record the effective date before payroll confirmation.\n- Use Sick Leave for dates and cover only. Keep medical details out of work records.\n- Use Leave Request when the person asks for vacation and a deputy must be confirmed.\n"
                + "# Workplace improvement\n"
                + "Use an Improvement record to describe the practical problem, trial a small change and compare the results before adoption. Keep individual personnel details in HR and share only the work handover with other teams.\n"
            ),
            (
                "D35FDCD6-5B11-4043-98D6-215DF414D99C",
                "278E96EA-AF9C-5BE9-BE45-90C1BE014686",
                "page-proc",
                "proc",
                "ACME Procurement coordinates sample sourcing and keeps the purchase order, receipt and shade cards aligned across both locations.\n"
                + "# Pocket Weather felt drop order\n"
                + "- Record the quote and expected quantity for each consignment.\n- Ask for one shade card per sleeve before dispatch.\n- Ask Quality to clear each receipt before Finance releases payment.\n"
                + "# Site coordination\n"
                + "Willem follows up with the supplier and Karim confirms the arrival window with Rotterdam receiving.\n"
            ),
            (
                "25F04599-C02A-4BEF-80B1-5957FBBB1FED",
                "AA416411-C143-5301-BE96-EED68010F2F5",
                "page-pm",
                "pm",
                "ACME Product Delivery reviews Window Parade in Hamburg and Pocket Weather in Rotterdam. Mara leads the review and Anika observes how guests use the displays.\n"
                + "# Pilot decisions\n"
                + "- Capture the observation from a named rehearsal.\n- Agree what the host or guest should be able to do after the change.\n- Review evidence from both sites before changing the rollout plan.\n"
                + "# Current focus\n"
                + "The next review covers duplicate laps in ParadeDesk and whether hosts can find the next reset at handover.\n"
            )
        ];

        /// <summary>
        /// Expands the team introduction with its remaining operating sections.
        /// </summary>
        /// <param name="body">The original home page content.</param>
        /// <param name="pageIcon">The stable workspace icon name used as a catalogue key.</param>
        /// <returns>The complete home page with five sections, in the notation <see cref="SeedDocument"/> reads.</returns>
        private static string ExpandedWorkspaceHome(string body, string pageIcon) => body + (pageIcon switch
        {
            "page-acme" => "# Desk Workflow Collection\nQueue Carousel gives three blank tickets an endless turn. Approval Stamp leaves a violet star on its own saucer. Insight Prism turns a bar chart into a small piece of coloured glass sculpture. Visit the reception display to try the carousel and the stamp.\n"
                + "# Revenue and product forecasts\nOpen the ACME issue overview and choose Revenue or Product Forecast. The first tab shows five completed fiscal years. The second compares the forecast revenue of the three Desk Workflow Collection products, in thousands of euros.\n"
                + "# Escalation and decisions\nBring ideas to the open company review and ask the affected team to help decide what comes next. Thank the colleagues who tried the change, credit their suggestions and keep personnel or financial details in the responsible workspace.\n",
            "page-sd" => "# What to capture\nNote the showroom, sample label, original finish time and any paper entries. Ask whether another display table is affected.\n"
                + "# Resolver handover\nIdentify the team accepting the handover and the next check time. Tell Field Operations if physical access or an escort is needed.\n"
                + "# Close the incident\nConfirm the host sees the original lap exactly once and has checked it against the paper sheet. Keep a linked problem for any repeat issue that still needs a permanent fix.\n",
            "page-dev" => "# Queue and ownership\nReproduce defects on a named fixture and keep the affected revision with the ticket. An issue without a stable reproduction stays visible in review while the owner gathers evidence.\n"
                + "# Code and bench review\nAsk a second engineer to run the acceptance fixture. Keep the resulting event history and sequence export attached to the work item so Quality can check the same run.\n"
                + "# Rollout checkpoints\nConfirm the active ParadeDesk build and rollback package before touching a showroom tablet. Verify one rehearsal and its handover before expanding the rollout.\n",
            "page-cmdb" => "# Register new equipment\nRecord the serial, studio and physical label together. Link the sample to the display table before it is booked for a rehearsal.\n"
                + "# Record replacements\nPreserve the old serial and note the swap time. Keep the bench inspection history and separate returned samples until checks are complete.\n"
                + "# Keep the register current\nReview physical labels during the showroom walkthrough. Ask the sample host to confirm naming changes and record the earlier label in the asset history.\n",
            "page-fin" => "# Budget ownership\nAssign a cost centre for each commitment and record who can approve it. Keep pilot equipment, freight and production samples separate when comparing spend.\n"
                + "# Resolve exceptions\nRecord price, quantity or shade card discrepancies and name the person clearing them. Hold payments relating to a disputed line until receiving confirms the matching evidence.\n"
                + "# Share the result\nGive Procurement the cleared order and invoice references. Keep approval notes in Finance and share totals with the company reporting owner when the month closes.\n",
            "page-hr" => "# Hiring and onboarding\nCheck authorised headcount and name the hiring lead. Link the onboarding checklist after an offer is accepted and send only site and access needs to Service Desk.\n"
                + "# Absence and handover\nRecord dates, coverage and a return date where confirmed. The handover to other teams lists the deputy and work to cover without personal details.\n"
                + "# Compensation approvals\nKeep proposed amounts and supporting decisions in the confidential salary review. Confirm the effective date with the budget owner before payroll receives the instruction.\n",
            "page-proc" => "# Compare supplier offers\nKeep the supplier reference, quantities, lead times and freight on the quote review. Ask Quality whether the supplied felt matches the approved swatch.\n"
                + "# Receive the consignment\nCount the shipment against the delivery note at the sample studio. Record any missing sleeve number or damaged pouch before asking Finance to clear the invoice.\n"
                + "# Follow through after delivery\nReconcile partial receipts and ask the supplier for missing shade cards. Link the corrected evidence to the order, then tell the Finance reviewer which lines are clear.\n",
            "page-pm" => "# Collect feedback from the hosts\nObserve one complete rehearsal and its handover. Record what the host needs and which physical label they use for the display.\n"
                + "# Review the acceptance criteria\nWrite one observable acceptance check per proposed change. Compare the result across the two sample locations before asking Development to extend a pilot.\n"
                + "# Prepare release communications\nConfirm the product scope, the intended reader and any limitations before drafting the announcement. Publish changes once the owning team has approved the evidence.\n",
            _ => string.Empty
        });

        /// <summary>
        /// Creates missing demo home pages and adds the banner to untouched seed content.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Runs on every start as the last seeding step. Running last keeps the comments, labels
        /// and shares of the earlier steps off the home pages.
        /// </para>
        /// <para>
        /// A <see cref="Workspace.HomeId"/> that references a document of the workspace without a
        /// parent, children or comments is kept. A referenced document with a parent, children or
        /// comments stays a page, and a new home page is created. The rule matches
        /// <c>IWorkspaceManager.EnsureHome</c>. A dedicated home only receives a banner when its
        /// published body matches the seed and there is no draft.
        /// </para>
        /// <para>
        /// The page is written into the first document class of the workspace rendered as prose;
        /// without such a class the class <c>Page</c> is created with its three empty standard
        /// forms.
        /// </para>
        /// </remarks>
        /// <param name="db">The database context.</param>
        private static void SeedWorkspaceHomes(KleeneStarDbContext db)
        {
            var creatorId = KleeneStarDbSeeder.AdministratorId;
            var creator = db.Identities.AsNoTracking().Any(x => x.Id == creatorId) ? creatorId : (Guid?)null;

            // this runs on every start, so the workspaces and the state of their home pages are
            // read in a few statements rather than four per workspace
            var workspaceIds = WorkspaceHomes.Select(x => Guid.Parse(x.WorkspaceId)).ToList();
            var workspaces = db.Workspaces
                .Where(x => workspaceIds.Contains(x.Id))
                .ToDictionary(x => x.Id);
            var kept = DedicatedHomes(db, workspaces.Values);
            var updates = new Dictionary<SeedObject, (string Summary, string Description)>();

            foreach (var (workspaceText, pageClassText, pageIcon, bannerKey, body) in WorkspaceHomes)
            {
                var workspaceId = Guid.Parse(workspaceText);

                if (!workspaces.TryGetValue(workspaceId, out var workspace))
                {
                    continue;
                }

                var content = workspaceId == Guid.Parse(DevelopmentWorkspaceId) && workspace.Abstract
                    ? DevelopmentBaseHome
                    : ExpandedWorkspaceHome(body, pageIcon);
                var description = SeedDocument(content, WorkspaceHomeBanner(workspace, bannerKey));

                if (kept.TryGetValue(workspaceId, out var existing))
                {
                    if (existing.State == WorkspaceState.Active && SameSeedContent(existing.Description, SeedDocument(content)))
                    {
                        updates.Add(existing, (existing.Summary, description));
                    }

                    continue;
                }

                var host = db.Classes
                    .AsNoTracking()
                    .Where(x => x.WorkspaceId == workspaceId && x.Kind == ObjectKind.Document && x.State == ClassState.Active && !x.IsAbstract)
                    .Where(x => x.Renderer == null || x.Renderer == "" || x.Renderer == ObjectRenderer.Prose)
                    .OrderBy(x => x.Name)
                    .FirstOrDefault();

                if (host is null)
                {
                    var pageClassId = Guid.Parse(pageClassText);

                    host = db.Classes.AsNoTracking().FirstOrDefault(x => x.Id == pageClassId);

                    if (host is null)
                    {
                        host = new Class
                        {
                            Id = pageClassId,
                            Name = "Page",
                            Description = "Pages of the workspace: documentation, guides and notes.",
                            Icon = SeedCatalogIcon(pageIcon),
                            Kind = ObjectKind.Document,
                            WorkspaceId = workspaceId,
                            State = ClassState.Active,
                            AccessModifier = AccessModifier.Public,
                            Created = DateTime.UtcNow,
                            Updated = DateTime.UtcNow
                        };

                        db.Classes.Add(host);

                        AddStandardForm(db, host, "Create", FormType.Create, "/kleenestar/assets/icons/form/create.svg", []);
                        AddStandardForm(db, host, "Edit", FormType.Edit, "/kleenestar/assets/icons/form/edit.svg", []);
                        AddStandardForm(db, host, "View", FormType.View, "/kleenestar/assets/icons/form/view.svg", []);
                    }
                }

                var home = new SeedObject
                {
                    Id = Guid.NewGuid(),
                    Key = NextSeedKey(db, workspace),
                    Summary = "Welcome to " + workspace.Name,
                    Description = description,
                    Icon = host.Icon,
                    Kind = ObjectKind.Document,
                    State = WorkspaceState.Active,
                    WorkspaceId = workspaceId,
                    ClassId = host.Id,
                    CreatorId = creator,
                    UpdaterId = creator,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                };

                db.Objects.Add(home);

                workspace.HomeId = home.Id;
                workspace.Updated = DateTime.UtcNow;
            }

            if (updates.Count > 0)
            {
                ApplySeedContentUpdates(db, updates);
            }
        }

        /// <summary>
        /// Builds the picture at the beginning of a seeded home page.
        /// </summary>
        /// <param name="workspace">The workspace whose home page is being written.</param>
        /// <param name="bannerKey">The stable key of the bundled banner.</param>
        /// <returns>The picture showing the embedded SVG asset.</returns>
        private static JsonNode WorkspaceHomeBanner(Workspace workspace, string bannerKey)
        {
            return ProseDocument.Image($"{KleeneStarPlugin.ImageRoot}home-{bannerKey}.svg", $"{workspace.Name} ({workspace.Key})");
        }

        /// <summary>
        /// Returns the workspaces among the supplied ones whose <see cref="Workspace.HomeId"/>
        /// names a dedicated home page: a document of the workspace without parent, children
        /// and comments. Three statements answer for any number of workspaces.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <param name="workspaces">The workspaces.</param>
        /// <returns>The tracked home pages indexed by their workspace ids.</returns>
        private static Dictionary<Guid, SeedObject> DedicatedHomes(KleeneStarDbContext db, IEnumerable<Workspace> workspaces)
        {
            var homes = workspaces
                .Where(x => x.HomeId is { } id && id != Guid.Empty)
                .ToDictionary(x => x.HomeId.Value, x => x.Id);

            if (homes.Count == 0)
            {
                return [];
            }

            var homeIds = homes.Keys.ToList();

            var candidates = db.Objects
                .Where(x => homeIds.Contains(x.Id) && x.Kind == ObjectKind.Document && x.ParentId == null)
                .ToList();

            var withChildren = db.Objects
                .AsNoTracking()
                .Where(x => x.ParentId != null && homeIds.Contains(x.ParentId.Value))
                .Select(x => x.ParentId.Value)
                .Distinct()
                .ToHashSet();

            var withComments = db.Comments
                .AsNoTracking()
                .Where(x => homeIds.Contains(x.ObjectId))
                .Select(x => x.ObjectId)
                .Distinct()
                .ToHashSet();

            return candidates
                .Where(x => homes[x.Id] == x.WorkspaceId)
                .Where(x => !withChildren.Contains(x.Id) && !withComments.Contains(x.Id))
                .ToDictionary(x => x.WorkspaceId);
        }

        /// <summary>
        /// Returns the next free object key of a workspace, counting the keys an object gave up
        /// when it moved away, the way the object manager numbers.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <param name="workspace">The workspace.</param>
        /// <returns>The key.</returns>
        private static string NextSeedKey(KleeneStarDbContext db, Workspace workspace)
        {
            var prefix = workspace.Key;
            var pattern = new Regex($"^{Regex.Escape(prefix)}-(\\d+)$", RegexOptions.IgnoreCase);

            var keys = db.Objects.AsNoTracking()
                .Where(x => x.WorkspaceId == workspace.Id)
                .Select(x => x.Key)
                .ToList()
                .Concat(db.ObjectKeyAliases.AsNoTracking()
                    .Where(x => x.Key.StartsWith(prefix + "-"))
                    .Select(x => x.Key)
                    .ToList())
                .Concat(db.Objects.Local
                    .Where(x => x.WorkspaceId == workspace.Id)
                    .Select(x => x.Key));

            var next = keys
                .Select(x => pattern.Match(x ?? string.Empty))
                .Where(m => m.Success)
                .Select(m => int.TryParse(m.Groups[1].Value, out var number) ? number : 0)
                .DefaultIfEmpty(0)
                .Max() + 1;

            return $"{prefix}-{next.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}
