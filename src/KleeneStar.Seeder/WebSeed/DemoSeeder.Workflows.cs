using KleeneStar.Core.WebWorkflow.PostFunctions;
using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds named workflows adapted to the demo workspaces and their main record classes.
    /// </summary>
    public static partial class DemoSeeder
    {
        private static readonly Guid TodoCategoryId = Guid.Parse("74C668D5-BAED-4DDD-8176-B54C396EA250");
        private static readonly Guid WorkingCategoryId = Guid.Parse("66948427-5501-4E76-92BC-300929DA4A8F");
        private static readonly Guid WaitingCategoryId = Guid.Parse("922133B8-A250-495E-87F0-3485290A77CC");
        private static readonly Guid DoneCategoryId = Guid.Parse("7407A6D6-205F-4BDD-8BF4-B3EBE4CBD0B9");

        /// <summary>
        /// Describes a linear progression through work and review, with a return for further work.
        /// </summary>
        /// <param name="Name">The workflow name.</param>
        /// <param name="Purpose">The purpose of the workflow.</param>
        /// <param name="Intake">The intake status.</param>
        /// <param name="Working">The active work status.</param>
        /// <param name="Review">The waiting or review status.</param>
        /// <param name="Done">The terminal status.</param>
        /// <param name="Start">The action that begins work.</param>
        /// <param name="Submit">The action that requests review.</param>
        /// <param name="Finish">The action that completes the item.</param>
        /// <param name="Return">The action that sends the item back for further work.</param>
        private sealed record WorkLifecycle(string Name, string Purpose, string Intake, string Working, string Review, string Done,
            string Start, string Submit, string Finish, string Return);

        /// <summary>
        /// Returns the workflow design for a demo class.
        /// </summary>
        /// <param name="cls">The class, including its workspace.</param>
        /// <returns>The workflow design.</returns>
        private static WorkLifecycle LifecycleFor(Class cls) => cls.Name switch
        {
            "Incident" => new("Incident restoration", "Triage monitoring gaps, restore service and verify with the depot.", "Reported", "Investigating", "Monitoring", "Restored", "Start triage", "Apply workaround", "Verify recovery", "Resume investigation"),
            "Problem" or "Bug" => new("Defect investigation", "Confirm the cause and reproduce the fix against the original evidence.", "Logged", "Reproducing", "Verification", "Verified", "Reproduce issue", "Submit fix for verification", "Accept fix", "Return to investigation"),
            "Change" or "ChangeRequest" => new("Maintenance change", "Plan the window and record review before releasing a change.", "Proposed", "Preparing change", "Awaiting approval", "Authorized", "Draft implementation plan", "Submit for approval", "Authorize window", "Request amended plan"),
            "Ticket" or "ServiceRequest" => new("Request fulfilment", "Agree the requested outcome, fulfil it and confirm with the requester.", "Received", "In fulfilment", "Awaiting requester", "Fulfilled", "Accept request", "Ask requester to verify", "Confirm fulfilment", "Resume fulfilment"),
            "Release" or "Announcement" or "ProductNews" or "Documentation" or "Knowledge" or "CorporateHandbook" => new("Editorial review", "Check technical instructions with the owning team before publication.", "Draft", "Writing", "Editorial review", "Published", "Start writing", "Request editorial review", "Publish", "Return for edits"),
            "Asset" => new("Asset commissioning", "Register equipment, record commissioning and verify handover.", "Registered", "Commissioning", "Awaiting inspection", "In service", "Start commissioning", "Request inspection", "Accept into service", "Repeat commissioning"),
            "PurchaseOrder" => new("Purchase authorization", "Review quotes and the cost centre before issuing an order.", "Requested", "Sourcing", "Awaiting authorization", "Ordered", "Collect quotes", "Submit recommended quote", "Issue order", "Request revised sourcing"),
            "Invoice" => new("Invoice reconciliation", "Match an invoice to its receipt and approve the payment.", "Received", "Matching", "Awaiting approval", "Approved for payment", "Match order and receipt", "Submit matched invoice", "Approve payment", "Return for reconciliation"),
            "CorporateDecision" => new("Company decision", "Collect department input and record a decision with an accountable owner.", "Proposed", "Consulting teams", "Awaiting decision", "Decision recorded", "Start consultation", "Send for decision", "Record decision", "Ask for more evidence"),
            "Hiring" => new("Hiring approval", "Agree headcount, assess candidates and record the accepted offer.", "Headcount requested", "Recruiting", "Offer review", "Offer accepted", "Open recruitment", "Submit offer for review", "Confirm accepted offer", "Return to recruitment"),
            "SalaryReview" => new("Confidential compensation review", "Compare evidence against the salary band and confirm the payroll action.", "Proposed", "Checking band", "Awaiting approval", "Payroll notified", "Review proposal", "Request approval", "Confirm payroll instruction", "Revise proposal"),
            "SickLeave" => new("Absence notification", "Record the reported absence, arrange cover and confirm the return date.", "Reported", "Arranging cover", "Awaiting return", "Return recorded", "Record coverage", "Confirm expected return", "Record return", "Update coverage"),
            "LeaveRequest" => new("Vacation approval", "Validate the requested period, remaining balance and deputy.", "Requested", "Checking coverage", "Awaiting approval", "Vacation confirmed", "Review balance and cover", "Send for approval", "Confirm vacation", "Recheck proposed dates"),
            "Improvement" => new("Employee improvement trial", "Collect a suggestion, try it and record whether to adopt it.", "Suggested", "Trial running", "Reviewing results", "Decision recorded", "Start trial", "Review trial evidence", "Record adoption decision", "Extend trial"),
            "Onboarding" => new("Site onboarding", "Arrange access and training, then verify the supervised handover.", "Planned", "Preparing access", "Awaiting sign-off", "Ready for shift", "Start onboarding", "Request mentor sign-off", "Confirm readiness", "Schedule another check"),
            _ => cls.Workspace.Key switch
            {
                "FIN" => new("Financial review", "Reconcile assumptions with the cost centre owner.", "Draft", "Reconciling", "Controller review", "Approved", "Start reconciliation", "Request controller review", "Approve record", "Revise assumptions"),
                "HR" => new("People Operations review", "Check the proposed staffing or training change with the team lead.", "Draft", "Preparing", "Lead review", "Confirmed", "Start preparation", "Request lead review", "Confirm record", "Return for updates"),
                "PM" => new("Product discovery", "Validate the need with depot staff before accepting it for planning.", "Proposed", "Discovery", "Pilot review", "Accepted", "Start discovery", "Review pilot evidence", "Accept for planning", "Collect more evidence"),
                "PROC" => new("Supplier coordination", "Collect supplier evidence and confirm the agreed outcome.", "Received", "Coordinating", "Awaiting confirmation", "Confirmed", "Start coordination", "Request confirmation", "Confirm supplier record", "Resolve open question"),
                "CMDB" => new("Configuration review", "Check the configuration against the depot register and field evidence.", "Draft", "Checking", "Field review", "Verified", "Start inventory check", "Request field review", "Verify configuration", "Recheck inventory"),
                _ => new("Delivery review", "Prepare work, complete it and verify the outcome before closing.", "Backlog", "In progress", "Team review", "Complete", "Start work", "Request review", "Accept work", "Return for changes")
            }
        };

        /// <summary>
        /// Adds the statuses and their reporting categories for each demo class.
        /// </summary>
        /// <param name="db">The database context.</param>
        private static void SeedStatuses(KleeneStarDbContext db)
        {
            foreach (var cls in db.Classes.AsNoTracking().Include(x => x.Workspace).ToList())
            {
                var lifecycle = LifecycleFor(cls);
                db.Statuses.AddRange(
                    CreateStatus(cls, lifecycle.Intake, lifecycle.Purpose, TodoCategoryId, "new"),
                    CreateStatus(cls, lifecycle.Working, $"Next action: {lifecycle.Submit}.", WorkingCategoryId, "progress"),
                    CreateStatus(cls, lifecycle.Review, $"The reviewer can {lifecycle.Finish.ToLowerInvariant()} or {lifecycle.Return.ToLowerInvariant()}.", WaitingCategoryId, "resolved"),
                    CreateStatus(cls, lifecycle.Done, "The responsible team has accepted the outcome.", DoneCategoryId, "closed"));
            }
        }

        /// <summary>
        /// Creates one status linked to its class and reporting category.
        /// </summary>
        /// <param name="cls">The class that owns the status.</param>
        /// <param name="name">The status name.</param>
        /// <param name="description">The state guidance.</param>
        /// <param name="category">The reporting category identifier.</param>
        /// <param name="icon">The icon file suffix.</param>
        /// <returns>The status entity.</returns>
        private static Status CreateStatus(Class cls, string name, string description, Guid category, string icon) => new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            State = StatusState.Active,
            Icon = ImageIcon.FromString($"/kleenestar/assets/icons/state-{icon}.svg"),
            CategoryId = category,
            ClassId = cls.Id,
            Created = DateTime.UtcNow,
            Updated = DateTime.UtcNow
        };

        /// <summary>
        /// Wires the status fields to a workflow and creates the allowed transitions.
        /// </summary>
        /// <param name="db">The database context containing the statuses and fields.</param>
        private static void SeedWorkflows(KleeneStarDbContext db)
        {
            var statuses = db.Statuses.AsNoTracking().ToLookup(x => x.ClassId);
            var fields = db.Fields.Where(x => x.FieldType == FieldType.Workflow).ToLookup(x => x.ClassId);
            var reviewForms = db.Forms.AsNoTracking().Where(form => form.Name == ReviewFormName)
                .ToDictionary(form => form.ClassId, form => (Guid?)form.Id);

            foreach (var cls in db.Classes.AsNoTracking().Include(x => x.Workspace).ToList())
            {
                var lifecycle = LifecycleFor(cls);
                var byName = statuses[cls.Id].ToDictionary(x => x.Name);

                // an interrupted run may have already saved the previous catalogue
                var names = byName.ContainsKey(lifecycle.Intake)
                    ? new[] { lifecycle.Intake, lifecycle.Working, lifecycle.Review, lifecycle.Done }
                    : ["New", "In Progress", "Resolved", "Closed"];

                if (names.Any(name => !byName.ContainsKey(name)))
                {
                    continue;
                }

                var workflow = new Workflow
                {
                    Id = Guid.NewGuid(),
                    Name = lifecycle.Name,
                    Description = lifecycle.Purpose,
                    State = WorkflowState.Active,
                    Icon = ImageIcon.FromString("/kleenestar/assets/icons/workflow.svg"),
                    ClassId = cls.Id,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow,
                    WorkflowStatuses = [.. names.Select((name, i) => new WorkflowStatus
                    {
                        StatusId = byName[name].Id,
                        X = 80 + 235 * i,
                        Y = 180,
                        IsStart = i == 0,
                        IsEnd = i == names.Length - 1
                    })]
                };

                db.Workflows.Add(workflow);
                foreach (var field in fields[cls.Id])
                {
                    field.WorkflowId = workflow.Id;
                }

                // where the outcome is confirmed with the requester, the customer portal asks them
                var asked = cls.Name is "Ticket" or "ServiceRequest";
                var transitions = new (int Source, int Target, string Name, string Portal)[]
                {
                    (0, 1, lifecycle.Start, null),
                    (1, 2, lifecycle.Submit, null),
                    (2, 3, lifecycle.Finish, asked ? PortalAcceptPostFunction.RuleKey : null),
                    (2, 1, lifecycle.Return, asked ? PortalRejectPostFunction.RuleKey : null)
                };

                db.Transitions.AddRange(transitions.Select(edge => new Transition
                {
                    Id = Guid.NewGuid(),
                    Name = edge.Name,
                    Description = $"{edge.Name} to move from {names[edge.Source]} to {names[edge.Target]}.",
                    State = TransitionState.Active,
                    WorkflowId = workflow.Id,
                    SourceId = byName[names[edge.Source]].Id,
                    TargetId = byName[names[edge.Target]].Id,
                    PostFunctionKeys = edge.Portal is null ? [] : [edge.Portal],
                    ScreenFormId = edge.Target == 3 ? reviewForms.GetValueOrDefault(cls.Id) : null,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                }));
            }
        }

        /// <summary>
        /// Returns the initial workflow and its status progression for each seeded class.
        /// </summary>
        /// <param name="db">The database context containing the demo workflows.</param>
        /// <returns>The status names in workflow designer order, keyed by class id.</returns>
        private static Dictionary<Guid, string[]> WorkflowStatusNames(KleeneStarDbContext db)
        {
            var fields = db.Fields.AsNoTracking().Where(f => f.Name == "Status" && f.WorkflowId.HasValue)
                .Select(f => new { f.ClassId, WorkflowId = f.WorkflowId.Value }).ToList();
            var workflows = db.Workflows.AsNoTracking().Include(w => w.WorkflowStatuses).Include(w => w.Statuses)
                .ToDictionary(w => w.Id);

            return fields.Where(field => workflows.ContainsKey(field.WorkflowId)).ToDictionary(field => field.ClassId, field =>
            {
                var workflow = workflows[field.WorkflowId];
                return workflow.WorkflowStatuses.OrderBy(record => record.X)
                    .Select(record => workflow.Statuses.Single(status => status.Id == record.StatusId).Name).ToArray();
            });
        }

    }
}
