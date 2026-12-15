using KleeneStar.Model;
using KleeneStar.Model.Entities;
using System;
using System.Linq;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// The stable database identifier of the corporate workspace.
        /// </summary>
        private const string AcmeWorkspaceKeyId = "8579F5B6-2A37-4A2C-9C4B-10D3890BC95D";

        /// <summary>
        /// The stable database identifier of the abstract development workspace.
        /// </summary>
        private const string DevelopmentWorkspaceId = "660E9B11-2D54-4A36-84F9-F3BF5C78B748";

        /// <summary>
        /// The stable database identifier of the software development department.
        /// </summary>
        private const string SoftwareWorkspaceId = "E190A101-FE66-4157-85EA-F30E52663131";

        /// <summary>
        /// The stable database identifier of the platform engineering department.
        /// </summary>
        private const string PlatformWorkspaceId = "E190A102-FE66-4157-85EA-F30E52663131";

        /// <summary>
        /// The stable database identifier of the software quality department.
        /// </summary>
        private const string QualityWorkspaceId = "E190A103-FE66-4157-85EA-F30E52663131";

        /// <summary>
        /// The generic product icon used for ACME by the previous seed.
        /// </summary>
        private const string FormerAcmeIcon = "/kleenestar/assets/icons/pm.svg";

        /// <summary>
        /// The bundled ACME company mark.
        /// </summary>
        private const string AcmeLogoUri = KleeneStarPlugin.IconRoot + "acme-logo.svg";


        /// <summary>
        /// Adds a default workspace to the specified database context if it 
        /// does not already exist.
        /// </summary>
        /// <param name="db">
        /// The database context to which the default workspace will be added. Cannot be null.
        /// </param>
        private static void SeedWorkspaces(KleeneStarDbContext db)
        {
            // the demo workspaces are the administrator's: they own them, as the creator of a
            // workspace does (Workspace.CreatorId)
            var creatorId = db.Identities.Where(x => x.UserName == "admin").Select(x => (Guid?)x.Id).FirstOrDefault();

            /// <summary>
            /// Adds a workspace with its configuration and inheritance settings.
            /// </summary>
            /// <param name="id">The stable workspace identifier.</param>
            /// <param name="name">The workspace name.</param>
            /// <param name="key">The workspace key.</param>
            /// <param name="description">The workspace description.</param>
            /// <param name="icon">The workspace icon URI.</param>
            /// <param name="state">The workspace lifecycle state.</param>
            /// <param name="accessModifier">The visibility of the workspace.</param>
            /// <param name="isSealed">Whether the workspace forbids inheritance.</param>
            /// <param name="isAbstract">Whether the workspace serves as a base for other workspaces.</param>
            /// <param name="inheritedId">The identifier of the base workspace, if any.</param>
            /// <param name="tenantNames">The names of the assigned tenants.</param>
            /// <param name="categories">The names of the assigned categories.</param>
            void add(string id, string name, string key, string description, string icon,
                WorkspaceState state, WorkspaceAccessModifier accessModifier = WorkspaceAccessModifier.Private,
                bool isSealed = false, bool isAbstract = false, string inheritedId = null,
                string[] tenantNames = null,
                params string[] categories) =>
                db.Workspaces.Add(new Workspace
                {
                    Id = Guid.Parse(id),
                    Name = name,
                    Key = key,
                    Description = description,
                    State = state,
                    Icon = ImageIcon.FromString(icon),
                    AccessModifier = accessModifier,
                    Sealed = isSealed,
                    Abstract = isAbstract,
                    InheritedId = inheritedId != null ? Guid.Parse(inheritedId) : null,
                    CreatorId = creatorId,
                    Categories = [.. db.Categories.Where(x => categories.Contains(x.Name))],
                    Tenants = tenantNames != null
                        ? [.. db.Tenants.Where(x => tenantNames.Contains(x.Name))]
                        : [],
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                });

            add
            (
                AcmeWorkspaceKeyId,
                "ACME",
                "ACME",
                AcmeWorkspaceDescription,
                AcmeLogoUri,
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                categories: ["Operations", "Development"]
            );

            add
            (
                "D651799A-690E-4CFF-AE0C-D3341CA3BBB4",
                "Configuration Database",
                "CMDB",
                "Field Operations tracks display samples, showroom tablets and replacement parts for the ACME sample programme.",
                "/kleenestar/assets/icons/cmdb.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                categories: ["Infrastructure", "Compliance"]
            );

            add
            (
                DevelopmentWorkspaceId,
                "Development",
                "DEV",
                "Development defines shared classes for Software Development, Platform Engineering and Software Quality.",
                "/kleenestar/assets/icons/dev.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                isAbstract: true,
                categories: ["Engineering"]
            );

            add
            (
                SoftwareWorkspaceId,
                "Software Development",
                "DEVSW",
                "Software Development implements ParadeDesk features and publishes release notes and technical guides.",
                "/kleenestar/assets/icons/dev.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                inheritedId: DevelopmentWorkspaceId,
                categories: ["Engineering"]
            );

            add
            (
                PlatformWorkspaceId,
                "Platform Engineering",
                "DEVPLAT",
                "Platform Engineering maintains source repositories and build pipelines for the showroom software.",
                "/kleenestar/assets/icons/dev.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                inheritedId: DevelopmentWorkspaceId,
                categories: ["Engineering"]
            );

            add
            (
                QualityWorkspaceId,
                "Software Quality",
                "DEVQA",
                "Software Quality reproduces defects and verifies acceptance criteria for ParadeDesk releases.",
                "/kleenestar/assets/icons/dev.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                inheritedId: DevelopmentWorkspaceId,
                categories: ["Engineering"]
            );

            add
            (
                "9994445E-FDBE-42E2-A3A0-65DF13CB453B",
                "Finance and Controlling",
                "FIN",
                "Finance reconciles the pilot budget, supplier invoices and cost of the spare equipment pool.",
                "/kleenestar/assets/icons/fin.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                isSealed: true,
                categories: ["Finance"]
            );

            add
            (
                "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F",
                "Human Resources",
                "HR",
                "People Operations handles hiring, compensation reviews, sick leave, vacation approvals and employee improvement proposals.",
                "/kleenestar/assets/icons/hr.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                categories: ["HumanResources"]
            );

            add
            (
                "25F04599-C02A-4BEF-80B1-5957FBBB1FED",
                "Product Management",
                "PM",
                "Product Delivery turns depot feedback into requirements, pilot exit criteria and release decisions.",
                "/kleenestar/assets/icons/pm.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                categories: ["Development"]
            );

            add
            (
                "D35FDCD6-5B11-4043-98D6-215DF414D99C",
                "Procurement",
                "PROC",
                "Finance & Procurement tracks sample orders from quote through receiving and invoice matching.",
                "/kleenestar/assets/icons/proc.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
                categories: ["Operations"]
            );

            add
            (
                "F027A791-4219-4B1D-BA7C-2E7757091AAA",
                "IT Service Desk",
                "SD",
                "Customer Support logs ParadeDesk incidents, coordinates showroom visits and publishes updates for sample hosts.",
                "/kleenestar/assets/icons/sd.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Public,
                tenantNames: ["Acme Corp", "Globex Inc", "Initech"],
                categories: ["Support"]
            );
        }

        /// <summary>
        /// Returns the key used to select shared engineering seed content for a workspace.
        /// </summary>
        /// <param name="workspace">The workspace receiving demo content.</param>
        /// <returns>The shared development key or the workspace's own key.</returns>
        private static string SeedContentWorkspaceKey(Workspace workspace)
        {
            return workspace?.InheritedId == Guid.Parse(DevelopmentWorkspaceId) ? "DEV" : workspace?.Key;
        }

        /// <summary>
        /// Replaces the original ACME workspace icon when the generic seed icon is still in use.
        /// </summary>
        /// <param name="db">The database context containing the demo workspaces.</param>
        private static void RefreshAcmeLogo(KleeneStarDbContext db)
        {
            var id = Guid.Parse(AcmeWorkspaceKeyId);
            var workspace = db.Workspaces.SingleOrDefault(x => x.Id == id);
            if (string.Equals(workspace?.Icon?.Uri?.ToString(), FormerAcmeIcon, StringComparison.Ordinal))
            {
                workspace.Icon = ImageIcon.FromString(AcmeLogoUri);
            }
        }
    }
}
