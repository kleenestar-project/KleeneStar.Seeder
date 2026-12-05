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
            // helper to add a workspace with optional tenants and categories
            void add(string id, string name, string key, string description, string icon,
                WorkspaceState state, WorkspaceAccessModifier accessModifier = WorkspaceAccessModifier.Private,
                bool isSealed = false, string inheritedId = null,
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
                    InheritedId = inheritedId != null ? Guid.Parse(inheritedId) : null,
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
                "660E9B11-2D54-4A36-84F9-F3BF5C78B748",
                "Software Development",
                "DEV",
                "Platform & Firmware builds ParadeDesk. Keep rehearsal defects, acceptance evidence and release notes together.",
                "/kleenestar/assets/icons/dev.svg",
                WorkspaceState.Active,
                accessModifier: WorkspaceAccessModifier.Internal,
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
