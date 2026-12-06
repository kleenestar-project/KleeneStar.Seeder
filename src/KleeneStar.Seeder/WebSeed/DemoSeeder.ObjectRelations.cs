using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using WebExpress.WebApp.WebRelation;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Connects the records that describe the same operational work across ACME teams.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Lists the relations between the sample pilot records.
        /// </summary>
        private static readonly (string SourceClass, string TargetClass, string Type, string Rationale)[] PilotRelations =
        [
            ("Problem", "Incident", RelationType.Causes, "A retried lap caused the duplicate entry during the Hamburg rehearsal."),
            ("Incident", "Asset", RelationType.References, "The sample locomotive used at Hamburg reception table A03."),
            ("Incident", "Knowledge", RelationType.References, "Paper lap procedure used while the tablet was offline."),
            ("Bug", "Change", RelationType.Blocks, "Verification of the reconnect fix is required before authorizing the Hamburg rollout."),
            ("Change", "Announcement", RelationType.Blocks, "The service desk confirms the showroom schedule after the staged update is approved."),
            ("Release", "Change", RelationType.References, "The release notes describe the ParadeDesk build staged in Hamburg."),
            ("Release", "Documentation", RelationType.References, "The demonstration guide describes the checks performed on the same display sample."),
            ("Feature", "Requirement", RelationType.Parent, "The handover needs a single record for each completed lap across a reconnect."),
            ("Requirement", "Bug", RelationType.References, "This regression demonstrates why the offline replay acceptance criterion is needed."),
            ("PurchaseOrder", "Delivery", RelationType.References, "First consignment of felt drops for the Rotterdam studio."),
            ("Delivery", "Invoice", RelationType.Blocks, "The goods receipt remains incomplete until the last shade card is received."),
            ("Onboarding", "ServiceRequest", RelationType.Parent, "Temporary viewer access for the Rotterdam sample review.")
        ];

        /// <summary>
        /// Links pilot requirements, technical evidence, service work and procurement records.
        /// </summary>
        /// <param name="db">The database context containing the pilot records.</param>
        private static void SeedObjectRelations(KleeneStarDbContext db)
        {
            var titles = PilotRelations.SelectMany(link => new[] { Scenarios[link.SourceClass][0].Title, Scenarios[link.TargetClass][0].Title }).Distinct().ToArray();
            var objects = db.Objects.AsNoTracking().Where(obj => titles.Contains(obj.Summary)).ToLookup(obj => obj.Summary);

            foreach (var link in PilotRelations)
            {
                var source = objects[Scenarios[link.SourceClass][0].Title].FirstOrDefault();
                var target = objects[Scenarios[link.TargetClass][0].Title].FirstOrDefault();
                if (source is null || target is null)
                {
                    continue;
                }

                var created = source.Created > target.Created ? source.Created : target.Created;
                db.ObjectRelations.Add(new ObjectRelation
                {
                    Id = Guid.NewGuid(),
                    System = RelationSystem.Object,
                    TypeKey = link.Type,
                    Direction = RelationDirection.Bidirectional,
                    Status = RelationStatus.Active,
                    SourceObjectId = source.Id,
                    TargetObjectId = target.Id,
                    Comment = link.Rationale,
                    CreatedById = source.CreatorId,
                    Created = created.AddHours(2),
                    Updated = created.AddHours(2)
                });
            }
        }
    }
}
