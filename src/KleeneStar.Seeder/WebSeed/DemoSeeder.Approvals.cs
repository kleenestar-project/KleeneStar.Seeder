using KleeneStar.Core.WebApproval;
using KleeneStar.Model;
using KleeneStar.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Demo approvals: policies of the abstract development workspace, which its departments
    /// inherit, and approvals of their objects.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// A step of a demo policy: one of the groups decides it within the hours.
        /// </summary>
        /// <param name="Name">The name of the step.</param>
        /// <param name="Hours">The hours the step may take.</param>
        /// <param name="Groups">The groups whose members decide.</param>
        private sealed record ApprovalStepSeed(string Name, int Hours, params Guid[] Groups);

        /// <summary>
        /// A demo policy with the states of its class's workflow and the accounts that decide.
        /// </summary>
        private sealed record ApprovalPolicySeed
        (
            string Id,
            string Class,
            string Name,
            string Description,
            string Request,
            string Approved,
            string Rejected,
            string Reason,
            Guid RequesterId,
            Guid[] DeciderIds,
            ApprovalStepSeed[] Steps
        );

        /// <summary>
        /// The policies of the development workspace. Evaluated on use: a static field would be
        /// initialized before the ids of the teams and accounts it names.
        /// </summary>
        private static ApprovalPolicySeed[] DevelopmentApprovals =>
        [
            new
            (
                "A9909A10-5D1B-4C77-9C0E-2B7C4F1D0001", "Release", "Release approval",
                "A release note is published once Quality has checked the evidence and Product Delivery has agreed to the date.",
                "Editorial review", "Published", "Writing", "The rollback notes are missing.",
                RaviId, [LinaId, MaraId],
                [new("Quality check", 48, QualityTeamId), new("Product sign-off", 72, ProductTeamId)]
            ),
            new
            (
                "A9909A10-5D1B-4C77-9C0E-2B7C4F1D0002", "Specification", "Specification review",
                "Quality or the platform team agrees to a specification before work starts from it.",
                "Team review", "Complete", "In progress", "The acceptance criteria cannot be measured yet.",
                MaraId, [LinaId],
                [new("Technical review", 72, QualityTeamId, PlatformTeamId)]
            ),
            new
            (
                "A9909A10-5D1B-4C77-9C0E-2B7C4F1D0003", "Bug", "Fix verification",
                "Quality confirms that a defect no longer occurs before the bug is closed.",
                "Verification", "Verified", "Reproducing", "The defect still occurs with the reconnect fixture.",
                RaviId, [LinaId],
                [new("Verification", 24, QualityTeamId)]
            ),
            new
            (
                "A9909A10-5D1B-4C77-9C0E-2B7C4F1D0004", "BuildPipeline", "Pipeline change",
                "The platform team or an administrator approves a change to a build pipeline before it is used.",
                "Team review", "Complete", "In progress", "The pipeline has no rollback step.",
                LinaId, [RaviId],
                [new("Platform lead", 24, PlatformTeamId, Group.AdministratorsId)]
            )
        ];

        /// <summary>
        /// Adds the policies of the development workspace, inherited by the workspaces derived
        /// from it, and approvals that match the states of their objects: pending ones in the
        /// request state, approved and rejected ones in the states they lead to.
        /// </summary>
        /// <param name="db">The database context holding the demo objects and their values.</param>
        private static void SeedApprovals(KleeneStarDbContext db)
        {
            var workspaceId = Guid.Parse(DevelopmentWorkspaceId);
            var groups = db.Groups.ToDictionary(x => x.Id, x => x.Name);
            var accounts = db.Identities.Select(x => x.Id).ToHashSet();
            var now = DateTime.UtcNow;

            foreach (var seed in DevelopmentApprovals)
            {
                var cls = db.Classes.FirstOrDefault(x => x.WorkspaceId == workspaceId && x.Name == seed.Class);

                // a store whose teams, accounts or workflow were changed gets no policy that nobody could decide
                if (cls is null || !seed.Steps.SelectMany(x => x.Groups).All(groups.ContainsKey) || !accounts.IsSupersetOf([seed.RequesterId, .. seed.DeciderIds]))
                {
                    continue;
                }

                var states = db.Statuses.Where(x => x.ClassId == cls.Id).ToList();
                Guid? State(string name) => states.FirstOrDefault(x => x.Name == name)?.Id;

                if (State(seed.Request) is null || State(seed.Approved) is null || State(seed.Rejected) is null)
                {
                    continue;
                }

                var policy = new ApprovalPolicy
                {
                    Id = Guid.Parse(seed.Id),
                    WorkspaceId = workspaceId,
                    ClassId = cls.Id,
                    Name = seed.Name,
                    Description = seed.Description,
                    Steps = string.Join("\n", seed.Steps.Select(x => $"{x.Name}: any {Approvers(x)} within {x.Hours}h")),
                    State = ApprovalPolicyState.Active,
                    AccessModifier = WorkspaceAccessModifier.Protected,
                    RequestStatusId = State(seed.Request),
                    ApprovedStatusId = State(seed.Approved),
                    RejectedStatusId = State(seed.Rejected),
                    CreatedById = KleeneStarDbSeeder.AdministratorId,
                    Created = now,
                    Updated = now
                };

                db.ApprovalPolicies.Add(policy);
                SeedApprovalsOf(db, seed, policy, now);
            }

            string Approvers(ApprovalStepSeed step) => string.Join(", ", step.Groups.Select(x => $"group:{groups[x]}"));

            void SeedApprovalsOf(KleeneStarDbContext context, ApprovalPolicySeed seed, ApprovalPolicy policy, DateTime moment)
            {
                var objects =
                (
                    from o in context.Objects
                    join c in context.Classes on o.ClassId equals c.Id
                    join v in context.Values on o.Id equals v.ObjectId
                    join f in context.Fields on v.FieldId equals f.Id
                    where c.InheritedId == policy.ClassId && f.FieldType == FieldType.Workflow
                    orderby o.Key
                    select new { o.Id, v.Data }
                ).ToList();
                var steps = ApprovalSteps.Serialize(seed.Steps.Select(x => new ApprovalStep
                {
                    Name = x.Name,
                    Mode = ApprovalMode.Any,
                    Groups = [.. x.Groups],
                    Approvers = Approvers(x),
                    DueHours = x.Hours
                }));

                // the first pending one is past its deadline
                Add(ApprovalState.Pending, seed.Request, [seed.Steps[0].Hours + 6, 5, 2]);
                Add(ApprovalState.Approved, seed.Approved, [96, 150]);
                Add(ApprovalState.Rejected, seed.Rejected, [120]);

                void Add(ApprovalState state, string status, int[] ages)
                {
                    foreach (var (record, age) in objects.Where(x => x.Data == status).Zip(ages))
                    {
                        var requested = moment.AddHours(-age);
                        var decisions = new List<ApprovalDecision>();
                        var approvalId = Guid.NewGuid();
                        var decided = state switch
                        {
                            ApprovalState.Approved => seed.Steps.Length,
                            ApprovalState.Rejected => 1,
                            _ => 0
                        };

                        for (var step = 0; step < decided; step++)
                        {
                            decisions.Add(new ApprovalDecision
                            {
                                Id = Guid.NewGuid(),
                                ApprovalId = approvalId,
                                Step = step,
                                IdentityId = seed.DeciderIds[step],
                                Verdict = state == ApprovalState.Rejected ? ApprovalVerdict.Reject : ApprovalVerdict.Approve,
                                Reason = state == ApprovalState.Rejected ? seed.Reason : null,
                                Decided = requested.AddHours(5 * (step + 1))
                            });
                        }

                        context.Approvals.Add(new Approval
                        {
                            Id = approvalId,
                            ObjectId = record.Id,
                            PolicyId = policy.Id,
                            PolicyName = policy.Name,
                            Steps = steps,
                            State = state,
                            CurrentStep = Math.Max(0, decided - 1),
                            RequestedById = seed.RequesterId,
                            Requested = requested,
                            StepStarted = decided > 1 ? decisions[^2].Decided : requested,
                            Completed = decisions.LastOrDefault()?.Decided,
                            Version = Guid.NewGuid(),
                            Decisions = decisions
                        });
                    }
                }
            }
        }
    }
}
