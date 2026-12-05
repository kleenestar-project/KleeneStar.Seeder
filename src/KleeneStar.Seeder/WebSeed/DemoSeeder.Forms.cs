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
    /// Seeds task-oriented forms and review screens for the demo classes.
    /// </summary>
    public static partial class DemoSeeder
    {
        private const string ReviewFormName = "Review and decision";

        /// <summary>
        /// Adds the standard forms, review screens and a self-service form for portal request types.
        /// </summary>
        /// <param name="db">The database context.</param>
        private static void SeedForms(KleeneStarDbContext db)
        {
            var fieldsByClass = db.Fields.AsNoTracking().Where(f => f.State == FieldState.Active && !f.Deprecated)
                .ToLookup(f => f.ClassId);

            foreach (var cls in db.Classes.AsNoTracking().ToList())
            {
                var fields = fieldsByClass[cls.Id].ToList();
                AddStandardForm(db, cls, "Create", FormType.Create, "/kleenestar/assets/icons/form/create.svg", fields);
                AddStandardForm(db, cls, "Edit", FormType.Edit, "/kleenestar/assets/icons/form/edit.svg", fields);
                AddStandardForm(db, cls, "View", FormType.View, "/kleenestar/assets/icons/form/view.svg", fields);

                var (_, _, intake, review) = FormSections(cls.Name);
                if (review.Length > 0)
                {
                    var screen = CreateSeedForm(db, cls, ReviewFormName, "Record the evidence used for the workflow decision.",
                        FormType.Default, "/kleenestar/assets/icons/form/workflow-decision.svg");
                    AddFormTab(db, screen, "Decision evidence", 0, FormFields(fields, review));
                }

                if (cls.PortalVisible)
                {
                    var portalFields = cls.Name == "Incident" ? new[] { "Description", "Depot", "ObservedSymptom" }
                        : new[] { "Description" }.Concat(intake).ToArray();
                    var portal = CreateSeedForm(db, cls, "Self-Service Form", "Describe what happened or what access is needed.",
                        FormType.Default, "/kleenestar/assets/icons/form/selfservice.svg", true);
                    AddFormTab(db, portal, "Your request", 0, FormFields(fields, portalFields));
                }
            }
        }

        /// <summary>
        /// Returns the operational sections and editable fields of the standard form.
        /// </summary>
        /// <param name="className">The class whose form is being built.</param>
        /// <returns>The labels and ordered field names for intake and follow-up.</returns>
        private static (string IntakeName, string ReviewName, string[] Intake, string[] Review) FormSections(string className) => className switch
        {
            "Incident" or "Ticket" => ("Incident report", "Triage and recovery", ["Depot", "ObservedSymptom"], ["Impact", "Urgency", "RecoveryEvidence"]),
            "Problem" or "Bug" => ("Reproduction", "Fix verification", ["ReproductionSteps", "Impact"], ["VerificationEvidence"]),
            "Change" or "ChangeRequest" => ("Implementation plan", "Window and rollback", ["ImplementationPlan", "Risk", "PlannedStart", "PlannedEnd"], ["RollbackPlan", "Approval"]),
            "ServiceRequest" => ("Request details", "Fulfilment", ["RequestedAccess"], ["DueDate", "FulfilmentEvidence"]),
            "Asset" => ("Equipment identity", "Maintenance", ["SerialNumber", "Location"], ["WarrantyUntil", "ReviewDate"]),
            "PurchaseOrder" => ("Sourcing", "Delivery authorization", ["SupplierQuote", "DueDate"], ["DeliveryInstructions"]),
            "Invoice" => ("Invoice and receipt", "Payment reconciliation", ["Amount", "Currency", "Period", "ReceiptReference"], ["ReconciliationNotes", "ApprovedBy"]),
            "CorporateDecision" => ("Company proposal", "Department decision", ["DecisionOwner", "DecisionScope", "DueDate"], ["DecisionRecord"]),
            "Hiring" => ("Headcount request", "Offer decision", ["RoleRequested", "HiringLead", "DueDate"], ["OfferDecision", "StartDate"]),
            "SalaryReview" => ("Compensation proposal", "Payroll approval", ["EmployeeName", "IncreasePercent", "EffectiveDate"], ["ApprovalEvidence"]),
            "SickLeave" => ("Absence notification", "Return and coverage", ["EmployeeName", "Timeframe"], ["CoverageContact", "ReturnDate"]),
            "LeaveRequest" => ("Vacation period", "Balance and coverage", ["EmployeeName", "Timeframe", "CoverageContact"], ["LeaveBalance", "ApprovalEvidence"]),
            "Improvement" => ("Workplace suggestion", "Trial evaluation", ["ImprovementIdea", "Timeframe"], ["TrialMeasure", "TrialDecision"]),
            "Onboarding" => ("Joining details", "Mentor sign-off", ["SiteMentor", "DueDate"], ["ReadinessCheck"]),
            "Feature" or "Requirement" => ("Pilot need", "Acceptance evidence", ["PilotAudience", "Estimation"], ["AcceptanceCriteria"]),
            "Release" or "Announcement" => ("Editorial brief", "Publication review", ["PublicationAudience"], ["ReviewNotes", "ReviewDate"]),
            "Employee" => ("Employee details", "Contact", ["PersonnelNumber", "Department"], ["Email", "Phone"]),
            "Budget" or "CostCenter" => ("Financial details", "Review", ["Amount", "Currency", "Period"], ["ApprovedBy", "ReviewDate"]),
            "Specification" => ("Specification", "Verification", ["Synopsis", "Timeframe"], ["Notes", "ReviewDate"]),
            _ => ("Record", "Follow-up", ["Category"], ["DueDate", "Notes"])
        };

        /// <summary>
        /// Adds a standard form with separate intake and follow-up sections.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <param name="cls">The class that owns the form.</param>
        /// <param name="name">The form display name.</param>
        /// <param name="formType">The operation the form supports.</param>
        /// <param name="iconUri">The relative icon URI.</param>
        /// <param name="fields">The class fields available to the form.</param>
        private static void AddStandardForm(KleeneStarDbContext db, Class cls, string name, FormType formType, string iconUri, IReadOnlyList<Field> fields)
        {
            var (intakeName, reviewName, intake, review) = FormSections(cls.Name);
            var formId = CreateSeedForm(db, cls, name, $"{name} {cls.Name.ToLowerInvariant()} records.", formType, iconUri);
            var primary = FormFields(fields, ["Description", .. intake, "Priority"]);
            var followUp = FormFields(fields, formType == FormType.View ? ["Status", "Owner", .. review] : ["Owner", .. review]);

            if (primary.Count > 0)
            {
                AddFormTab(db, formId, intakeName, 0, primary);
            }

            if (followUp.Count > 0 && (formType != FormType.Create || cls.Name is "Change" or "ChangeRequest" or "Asset" or "Employee"))
            {
                AddFormTab(db, formId, reviewName, 1, followUp);
            }
        }

        /// <summary>
        /// Selects the available fields in the order specified by a form section.
        /// </summary>
        /// <param name="fields">The class's available fields.</param>
        /// <param name="names">The ordered field names.</param>
        /// <returns>The ordered matching fields.</returns>
        private static IReadOnlyList<Field> FormFields(IReadOnlyList<Field> fields, IEnumerable<string> names) =>
            [.. names.Select(name => fields.FirstOrDefault(field => field.Name == name)).OfType<Field>()];

        /// <summary>
        /// Creates a new form row.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <param name="cls">The class owning the form.</param>
        /// <param name="name">The form name.</param>
        /// <param name="description">The operational purpose of the form.</param>
        /// <param name="formType">The type of form.</param>
        /// <param name="iconUri">The relative icon URI.</param>
        /// <param name="portalTemplate">Whether external requesters can select the form.</param>
        /// <returns>The form identifier.</returns>
        private static Guid CreateSeedForm(KleeneStarDbContext db, Class cls, string name, string description, FormType formType, string iconUri, bool portalTemplate = false)
        {
            var form = new Form
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                FormType = formType,
                State = FormState.Active,
                Icon = ImageIcon.FromString(iconUri),
                ClassId = cls.Id,
                PortalTemplate = portalTemplate,
                Created = DateTime.UtcNow,
                Updated = DateTime.UtcNow
            };
            db.Forms.Add(form);
            return form.Id;
        }

        /// <summary>
        /// Creates a tab and adds ordered references to each field.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <param name="formId">The owning form identifier.</param>
        /// <param name="name">The tab label.</param>
        /// <param name="position">The tab order.</param>
        /// <param name="fields">The fields in display order.</param>
        private static void AddFormTab(KleeneStarDbContext db, Guid formId, string name, int position, IReadOnlyList<Field> fields)
        {
            var tabId = Guid.NewGuid();
            db.FormTabs.Add(new FormTab { Id = tabId, FormId = formId, Name = name, Position = position });

            for (var i = 0; i < fields.Count; i++)
            {
                db.FormElements.Add(new FormFieldRefElement
                {
                    Id = Guid.NewGuid(),
                    FormTabId = tabId,
                    Position = i,
                    FieldId = fields[i].Id
                });
            }
        }
    }
}
