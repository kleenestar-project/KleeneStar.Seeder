using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        private const string AudiencesFieldName = "Audiences";

        /// <summary>
        /// Adds a predefined set of field entities to the specified database context.
        /// </summary>
        /// <remarks>
        /// This method is intended to seed the database with a standard set of fields. The
        /// default field set deliberately spans every <see cref="FieldType"/>, so the forms
        /// rendered from the seed data contain at least one field of each type — and with it
        /// one of every input control the framework offers — out of the box. Two tests hold
        /// that invariant, so a field type added to the model has to be seeded here as well.
        /// It does not save changes to the database; callers must call SaveChanges on the
        /// context to persist the additions.
        /// </remarks>
        /// <param name="db">The database context to which the category entities will be added. Cannot be null.</param>
        private static void SeedFields(KleeneStarDbContext db)
        {
            var classes = db.Classes
                .AsNoTracking()
                .ToList();

            foreach (var cls in classes)
            {
                var templates = GetFieldTemplatesForClass(cls.Name);

                foreach (var template in templates)
                {
                    var acceptsMultiple = template.Name == AudiencesFieldName;
                    db.Fields.Add(new Field
                    {
                        Id = Guid.NewGuid(),
                        Name = template.Name,
                        Description = template.Description,
                        HelpText = null,
                        Placeholder = null,
                        State = FieldState.Active,
                        Icon = ImageIcon.FromString(template.Icon),
                        ClassId = cls.Id,
                        FieldType = template.Type,
                        ReferenceLevels = template.Type == FieldType.CascadingReference
                            ? JsonSerializer.Serialize(new[]
                            {
                                new { name = "Object", source = (string)null },
                                new { name = "Related object", source = "reference" }
                            })
                            : null,
                        Cardinality = acceptsMultiple ? FieldCardinality.Multiple : FieldCardinality.Single,
                        CardinalityUnlimited = acceptsMultiple,
                        Options = template.Options is null ? new List<string>() : new List<string>(template.Options),
                        ValidationRules = new List<string>(),
                        DefaultSpec = null,
                        Required = false,
                        Unique = false,
                        Deprecated = false,
                        AccessModifier = AccessModifier.Public,
                        Created = DateTime.UtcNow,
                        Updated = DateTime.UtcNow
                    });
                }
            }
        }

        /// <summary>
        /// Returns field templates based on class name. Each template carries the
        /// <see cref="FieldType"/> and, for selection fields, the selectable options.
        /// </summary>
        /// <param name="className">The class name.</param>
        /// <returns>A list of field templates.</returns>
        private static IReadOnlyList<(string Name, string Description, string Icon, FieldType Type, string[] Options)> GetFieldTemplatesForClass(string className)
        {
            // The shared default set covers every FieldType so any class's standard form
            // contains at least one field of each kind. Workflow fields are linked to the
            // class workflow later, in SeedWorkflows.
            //
            // There is deliberately no "Title" field: every object already carries a summary,
            // the edit mask titles itself with it, and a field repeating it would have shown
            // the same text twice in one dialog - once as the title and once as an answer that
            // nothing keeps in step with it.
            var defaults = new List<(string Name, string Description, string Icon, FieldType Type, string[] Options)>
            {
                ("Description",    "Detailed description of the entry.",         "/kleenestar/assets/icons/field/description.svg", FieldType.Text,       null),
                ("Status",         "Lifecycle status of the entry.",            "/kleenestar/assets/icons/field/status.svg",      FieldType.Workflow,   null),
                ("Priority",       "Priority or urgency classification.",       "/kleenestar/assets/icons/field/priority.svg",    FieldType.Priority,   null),
                ("Category",       "Categorization of the entry.",              "/kleenestar/assets/icons/field/category.svg",    FieldType.Selection,  ["Hardware", "Software", "Network", "Other"]),
                ("Owner",          "Responsible person or team.",               "/kleenestar/assets/icons/field/owner.svg",       FieldType.User,       null),
                ("Tags",           "Keywords used for filtering and grouping.", "/kleenestar/assets/icons/field/tags.svg",        FieldType.Tag,        null),
                ("CreatedAt",      "Timestamp when the entry was created.",     "/kleenestar/assets/icons/field/created.svg",     FieldType.Date,       null),
                ("UpdatedAt",      "Timestamp of the last update.",             "/kleenestar/assets/icons/field/updated.svg",     FieldType.Date,       null),
                ("DueDate",        "Date the entry is due on.",                 "/kleenestar/assets/icons/field/calendar.svg",    FieldType.Date,       null),
                ("EstimatedHours", "Estimated effort in hours.",                "/kleenestar/assets/icons/field/period.svg",      FieldType.Number,     null),
                ("Confidential",   "Whether the entry is confidential.",        "/kleenestar/assets/icons/field/approval.svg",    FieldType.Boolean,    null),
                ("RelatedItem",    "Reference to a related entry.",             "/kleenestar/assets/icons/field/id.svg",          FieldType.Reference,  null),
                ("RelatedPath",    "Path to an entry linked through its reference field.", "/kleenestar/assets/icons/field/id.svg", FieldType.CascadingReference, null),
                ("Attachment",     "Attached file or document.",                "/kleenestar/assets/icons/field/description.svg", FieldType.Attachment, null),

                // one field per remaining field type, so the seeded forms exercise every
                // input control the framework offers rather than only the common few
                ("Notes",          "Longer notes kept as plain text.",          "/kleenestar/assets/icons/field/description.svg", FieldType.Multiline,  null),
                ("Synopsis",       "Synopsis written as formatted prose.",      "/kleenestar/assets/icons/field/description.svg", FieldType.RichText,   null),
                ("AccessCode",     "Secret needed to work on the entry.",       "/kleenestar/assets/icons/field/approval.svg",    FieldType.Password,   null),
                ("Label",          "Color the entry is marked with.",           "/kleenestar/assets/icons/field/category.svg",    FieldType.Color,      null),
                ("Satisfaction",   "Satisfaction rated in stars.",              "/kleenestar/assets/icons/field/priority.svg",    FieldType.Rating,     null),
                ("Progress",       "Completion picked from a scale.",           "/kleenestar/assets/icons/field/period.svg",      FieldType.Slider,     null),
                ("CostRange",      "Expected cost between two bounds.",         "/kleenestar/assets/icons/field/period.svg",      FieldType.Range,      null),
                ("Estimation",     "Effort in story points.",                   "/kleenestar/assets/icons/field/period.svg",      FieldType.Estimate,   null),
                ("Health",         "Health as a red / yellow / green status.",  "/kleenestar/assets/icons/field/status.svg",      FieldType.TrafficLight, null),
                ("Timeframe",      "Span the entry is scheduled in.",           "/kleenestar/assets/icons/field/calendar.svg",    FieldType.DateRange,  null),
                ("ReviewDate",     "Date picked from an inline calendar.",      "/kleenestar/assets/icons/field/calendar.svg",    FieldType.Calendar,   null),
                ("Availability",   "Span picked from an inline calendar.",      "/kleenestar/assets/icons/field/calendar.svg",    FieldType.CalendarRange, null),
                ("Picture",        "Image shown alongside the entry.",          "/kleenestar/assets/icons/field/owner.svg",       FieldType.Avatar,     null),
                ("Effort",         "Effort picked from a segmented choice.",    "/kleenestar/assets/icons/field/period.svg",      FieldType.Choice,     ["S", "M", "L", "XL"]),
                ("Channel",        "Channel the entry arrived through.",        "/kleenestar/assets/icons/field/category.svg",    FieldType.Tile,       ["Phone", "Mail", "Portal", "Chat"]),
                ("Watchers",       "People assembled from two lists.",          "/kleenestar/assets/icons/field/owner.svg",       FieldType.Move,       ["Support", "Engineering", "Sales", "Management"]),
                ("Region",         "Region narrowed level by level.",           "/kleenestar/assets/icons/field/service.svg",     FieldType.Cascading,  ["Europe", "America", "Asia"]),
                ("Confidence",     "Confidence picked from radio buttons.",     "/kleenestar/assets/icons/field/status.svg",      FieldType.Radio,      ["Low", "Medium", "High"]),
                (AudiencesFieldName, "Groups the entry is relevant for.",       "/kleenestar/assets/icons/field/category.svg",    FieldType.Selection,  ["Internal", "Customer", "Partner", "Public"])
            };

            switch (className)
            {
                case "Incident":
                case "Problem":
                case "ServiceRequest":
                case "Ticket":
                    return
                    [
                        .. defaults,
                        ("Impact",          "Business impact classification.",   "/kleenestar/assets/icons/field/impact.svg",  FieldType.Selection, ["Low", "Medium", "High"]),
                        ("Urgency",         "Urgency classification for triage.", "/kleenestar/assets/icons/field/urgency.svg", FieldType.Selection, ["Low", "Medium", "High"]),
                        ("AffectedService", "Related affected service.",         "/kleenestar/assets/icons/field/service.svg", FieldType.Reference, null)
                    ];

                case "Change":
                case "ChangeRequest":
                    return
                    [
                        .. defaults,
                        ("Risk",         "Risk level of the proposed change.", "/kleenestar/assets/icons/field/risk.svg",     FieldType.Selection, ["Low", "Medium", "High"]),
                        ("PlannedStart", "Planned start date and time.",       "/kleenestar/assets/icons/field/calendar.svg", FieldType.Date,      null),
                        ("PlannedEnd",   "Planned end date and time.",         "/kleenestar/assets/icons/field/calendar.svg", FieldType.Date,      null),
                        ("Approval",     "Approval status for the change.",    "/kleenestar/assets/icons/field/approval.svg", FieldType.Selection, ["Pending", "Approved", "Rejected"])
                    ];

                case "Asset":
                case "ConfigurationItem":
                    return
                    [
                        .. defaults,
                        ("SerialNumber",  "Vendor serial number.",         "/kleenestar/assets/icons/field/id.svg",       FieldType.Text,      null),
                        ("Location",      "Physical or logical location.", "/kleenestar/assets/icons/field/location.svg", FieldType.Text,      null),
                        ("Vendor",        "Vendor or manufacturer.",       "/kleenestar/assets/icons/field/vendor.svg",   FieldType.Reference, null),
                        ("WarrantyUntil", "Warranty expiration date.",     "/kleenestar/assets/icons/field/warranty.svg", FieldType.Date,      null)
                    ];

                case "Employee":
                    return
                    [
                        .. defaults,
                        ("PersonnelNumber", "Internal employee number.",      "/kleenestar/assets/icons/field/id.svg",    FieldType.Text, null),
                        ("Department",      "Organizational department.",     "/kleenestar/assets/icons/field/org.svg",   FieldType.Text, null),
                        ("Email",           "Primary business email address.","/kleenestar/assets/icons/field/email.svg", FieldType.Text, null),
                        ("Phone",           "Primary business phone number.", "/kleenestar/assets/icons/field/phone.svg", FieldType.Text, null)
                    ];

                case "Budget":
                case "Invoice":
                case "CostCenter":
                    return
                    [
                        .. defaults,
                        ("Amount",     "Monetary amount.",               "/kleenestar/assets/icons/field/currency.svg", FieldType.Number,    null),
                        ("Currency",   "Currency code (e.g., EUR, USD).", "/kleenestar/assets/icons/field/currency.svg", FieldType.Selection, ["EUR", "USD", "GBP"]),
                        ("Period",     "Accounting period.",             "/kleenestar/assets/icons/field/period.svg",   FieldType.Text,      null),
                        ("ApprovedBy", "Approving manager or role.",     "/kleenestar/assets/icons/field/approval.svg", FieldType.User,      null)
                    ];

                default:
                    return defaults;
            }
        }
    }
}
