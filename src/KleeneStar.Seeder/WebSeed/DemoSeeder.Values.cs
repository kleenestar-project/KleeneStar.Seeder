using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Populates the <c>Value</c> table with data for every seeded object so that
        /// detail and edit views have something to display from the very first launch.
        /// For each object, one <see cref="Value"/> row is created per active field of
        /// the object's class. The payload is generated deterministically based on the
        /// field's name and the object's index so that successive seed runs produce the
        /// same data.
        /// </summary>
        /// <param name="db">The database context used for adding the new values.</param>
        private static void SeedValues(KleeneStarDbContext db)
        {
            var objects = db.Objects
                .AsNoTracking()
                .OrderBy(o => o.Created)
                .ThenBy(o => o.Key)
                .ToList();
            SeedValues(db, objects);
        }

        /// <summary>
        /// Writes the active form and workflow values for the supplied seed records.
        /// </summary>
        /// <param name="db">The database context receiving the values.</param>
        /// <param name="objects">The seed records in the order used to assign sample values.</param>
        private static void SeedValues(KleeneStarDbContext db, IReadOnlyList<Model.Entities.Object> objects)
        {
            // group fields by class id so we only walk them once per class
            var fieldsByClass = db.Fields
                .AsNoTracking()
                .Where(f => f.State == FieldState.Active && !f.Deprecated)
                .ToList()
                .GroupBy(f => f.ClassId)
                .ToDictionary(g => g.Key, g => g.OrderBy(f => f.Name).ToList());

            // names of the priorities defined for each class (in display order) so that a
            // priority-typed field is seeded with one of its class's real priorities rather
            // than a generic placeholder.
            var priorityNamesByClass = db.Priorities
                .AsNoTracking()
                .ToList()
                .GroupBy(p => p.ClassId)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)g.OrderBy(p => p.Order).Select(p => p.Name).ToList());

            var statuses = WorkflowStatusNames(db);
            var identities = db.Identities.AsNoTracking().ToDictionary(i => i.Id, i => i.Name);

            // sequence number per (object, field) lets us generate distinct values for
            // each row when the same field type recurs across objects of the same class.
            var indexByClass = new Dictionary<Guid, int>();

            foreach (var entity in objects)
            {
                if (!fieldsByClass.TryGetValue(entity.ClassId, out var fields))
                {
                    continue;
                }

                if (!priorityNamesByClass.TryGetValue(entity.ClassId, out var priorityNames))
                {
                    priorityNames = [];
                }

                if (!indexByClass.TryGetValue(entity.ClassId, out var sequence))
                {
                    sequence = 0;
                }

                foreach (var field in fields)
                {
                    var data = ScenarioFieldValue(entity.Summary, field.Name) ?? (field.Name switch
                    {
                        "Status" => statuses.TryGetValue(entity.ClassId, out var names) && names.Length > 0
                            ? names[SeedStatusIndex(entity, sequence, names.Length)] : null,
                        "Owner" => identities.GetValueOrDefault(entity.AssigneeId ?? entity.CreatorId ?? Guid.Empty),
                        "ApprovedBy" => identities.GetValueOrDefault(HenkId),
                        _ => GenerateSampleData(field, entity, sequence, priorityNames)
                    });

                    if (data is null)
                    {
                        continue;
                    }

                    db.Values.Add(new Value
                    {
                        Id = Guid.NewGuid(),
                        ObjectId = entity.Id,
                        FieldId = field.Id,
                        Data = data,
                        Created = DateTime.UtcNow,
                        Updated = DateTime.UtcNow
                    });
                }

                indexByClass[entity.ClassId] = sequence + 1;
            }
        }

        /// <summary>
        /// Produces a deterministic, semantically plausible string representation for the
        /// given (<paramref name="field"/>, <paramref name="entity"/>) pair. The seed values
        /// are designed to be human-readable so the UI looks populated out of the box.
        /// </summary>
        /// <param name="field">The class field for which a value should be produced.</param>
        /// <param name="entity">The object the value is being seeded for.</param>
        /// <param name="sequence">A per-class sequence index used to vary string contents.</param>
        /// <param name="priorityNames">The names of the priorities defined for the object's class, in display order, used to seed priority-typed fields.</param>
        /// <returns>The string payload to store in <see cref="Value.Data"/>, or <c>null</c> when the field should be left blank.</returns>
        private static string GenerateSampleData(Field field, Model.Entities.Object entity, int sequence, IReadOnlyList<string> priorityNames)
        {
            // a few field names appear across many classes; treat them up-front so the
            // seeded data lines up with what the user would expect to see for that field.
            switch (field.Name)
            {
                case "Description":
                    return entity.Description;

                case "CreatedAt":
                    return entity.Created.ToString("o", CultureInfo.InvariantCulture);

                case "UpdatedAt":
                    return entity.Updated.ToString("o", CultureInfo.InvariantCulture);

                case "Priority":
                    return priorityNames.Count > 0
                        ? PickRoundRobin(priorityNames, sequence)
                        : PickRoundRobin(["Low", "Medium", "High", "Critical"], sequence);

                case "Tags":
                    return PickRoundRobin(["urgent", "internal", "external", "review"], sequence);

                case "Impact":
                    return PickRoundRobin(["Low", "Medium", "High"], sequence);

                case "Urgency":
                    return PickRoundRobin(["Low", "Medium", "High"], sequence);

                case "Risk":
                    return PickRoundRobin(["Low", "Medium", "High"], sequence);

                case "PlannedStart":
                    return entity.Created.AddDays(1).ToString("o", CultureInfo.InvariantCulture);

                case "PlannedEnd":
                    return entity.Created.AddDays(3).ToString("o", CultureInfo.InvariantCulture);

                case "Approval":
                    return PickRoundRobin(["Pending", "Approved", "Rejected"], sequence);

                case "SerialNumber":
                    return $"SN-{entity.Key}-{sequence:D4}";

                case "Location":
                    return PickRoundRobin(["Hamburg reception table A03", "Rotterdam west sample table", "ACME sample inspection bench", "Rotterdam photo table"], sequence);

                case "Timeframe" when entity.Summary is "Record a two-day sick leave notification for Freya" or
                    "Approve Ravi’s vacation request for the lab handover week" or "Check cover for Anika’s end-of-month vacation":
                    var days = entity.Summary == "Approve Ravi’s vacation request for the lab handover week" ? 3 : 2;
                    var firstDay = entity.Created.Date.AddDays(entity.Summary.StartsWith("Record", StringComparison.Ordinal) ? 0 : 14);
                    return firstDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                        + " - " + firstDay.AddDays(days - 1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                case "StartDate":
                case "EffectiveDate":
                case "ReturnDate":
                case "IncreasePercent":
                case "LeaveBalance":
                case "RoleRequested":
                case "HiringLead":
                case "EmployeeName":
                case "CoverageContact":
                case "DecisionOwner":
                    return null;

                case "WarrantyUntil":
                    return entity.Created.AddYears(3).ToString("o", CultureInfo.InvariantCulture);

                case "PersonnelNumber":
                    return $"P-{1000 + sequence:D5}";

                case "Department":
                    return PickRoundRobin(["Engineering", "Product", "People & Culture", "Finance", "Operations"], sequence);

                case "Amount":
                    return ((sequence + 1) * 1234.56).ToString("F2", CultureInfo.InvariantCulture);

                case "Currency":
                    return "EUR";

                case "Period":
                    return $"{entity.Created.Year}-Q{(entity.Created.Month - 1) / 3 + 1}";
            }

            // fall back to a value derived purely from the field type so unknown custom
            // fields still get a sensible seed.
            return GenerateFromType(field, entity, sequence, priorityNames);
        }

        /// <summary>
        /// Generates a seed value purely from the field's <see cref="FieldType"/> when no
        /// name-based mapping applies. Multi-cardinality fields (cardinality unlimited or
        /// max greater than one) are encoded as a comma-separated list to keep the seed
        /// readable; the API layer is free to interpret the data however it likes.
        /// </summary>
        /// <param name="field">The class field for which a value should be produced.</param>
        /// <param name="entity">The object the value is being seeded for.</param>
        /// <param name="sequence">A per-class sequence index used to vary string contents.</param>
        /// <param name="priorityNames">The names of the priorities defined for the object's class, in display order, used to seed priority-typed fields.</param>
        /// <returns>The string payload to store in <see cref="Value.Data"/>.</returns>
        private static string GenerateFromType(Field field, Model.Entities.Object entity, int sequence, IReadOnlyList<string> priorityNames)
        {
            var multi = field.CardinalityUnlimited || field.CardinalityMax > 1;

            switch (field.FieldType)
            {
                case FieldType.Estimate:
                    // story points on the usual scale; every fifth entry is left unestimated so
                    // the backlog also shows the empty state
                    return sequence % 5 == 4
                        ? null
                        : _storyPointScale[sequence % _storyPointScale.Length].ToString(CultureInfo.InvariantCulture);

                case FieldType.Boolean:
                    return ((sequence % 2) == 0) ? "true" : "false";

                case FieldType.Number:
                    return (sequence + 1).ToString(CultureInfo.InvariantCulture);

                case FieldType.Date:
                case FieldType.Calendar:
                case FieldType.DateRange:
                case FieldType.CalendarRange:
                    return DateSample(field.FieldType, entity.Created, sequence);

                case FieldType.Selection:
                    if (field.Options is { Count: > 0 })
                    {
                        return PickRoundRobin(field.Options, sequence);
                    }
                    return $"Option {(sequence % 3) + 1}";

                case FieldType.Tag:
                    return multi
                        ? "alpha,beta,gamma"
                        : "alpha";

                case FieldType.Reference:
                    return null;

                case FieldType.CascadingReference:
                    return null;

                case FieldType.Workflow:
                case FieldType.Multiline:
                case FieldType.RichText:
                    return null;

                case FieldType.Priority:
                    return priorityNames.Count > 0
                        ? PickRoundRobin(priorityNames, sequence)
                        : PickRoundRobin(["Low", "Medium", "High", "Critical"], sequence);

                case FieldType.User:
                    return PickRoundRobin(["max.power", "erika.mustermann", "john.doe"], sequence);

                case FieldType.Attachment:
                    // attachments are file references; we leave them empty so the UI shows the
                    // empty-state and the file picker rather than a broken link.
                    return null;

                case FieldType.Text:
                default:
                    return $"{field.Name} for {entity.Key}";
            }
        }

        /// <summary>
        /// Story-point scale used to estimate the seeded objects, applied round-robin.
        /// </summary>
        private static readonly int[] _storyPointScale = [1, 2, 3, 5, 8, 13];

        /// <summary>
        /// Returns the sample at <c>index % options.Count</c> from the supplied options.
        /// </summary>
        private static string PickRoundRobin(IReadOnlyList<string> options, int index)
        {
            return options[((index % options.Count) + options.Count) % options.Count];
        }
    }
}
