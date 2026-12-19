using KleeneStar.Model;
using KleeneStar.Model.Entities;
using System;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the demonstration and test data of KleeneStar.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Adds default classes for each workspace if they do not already exist.
        /// </summary>
        /// <param name="db">The database context.</param>
        private static void SeedClasses(KleeneStarDbContext db)
        {
            /// <summary>
            /// Adds a class definition to its workspace.
            /// </summary>
            /// <param name="id">The stable class identifier.</param>
            /// <param name="name">The class name.</param>
            /// <param name="description">The purpose of the class.</param>
            /// <param name="iconName">The bundled icon name.</param>
            /// <param name="workspaceId">The identifier of the owning workspace.</param>
            /// <param name="isAbstract">Whether the class serves only as a base for other classes.</param>
            /// <param name="isSealed">Whether the class forbids inheritance.</param>
            /// <param name="accessModifier">The visibility of the class.</param>
            /// <param name="portalVisible">Whether the class is exposed in the portal.</param>
            /// <param name="kind">The object kind.</param>
            /// <param name="renderer">The renderer override, if any.</param>
            /// <param name="inheritedId">The identifier of the base class, if any.</param>
            void add(string id, string name, string description, string iconName, string workspaceId, bool isAbstract = false, bool isSealed = false, AccessModifier accessModifier = AccessModifier.Public, bool portalVisible = false, string kind = ObjectKind.Issue, string renderer = null, string inheritedId = null)
                => db.Classes.Add(new Class
                {
                    Id = Guid.Parse(id),
                    Name = name,
                    Description = description,
                    Icon = SeedCatalogIcon(iconName),
                    Kind = kind,
                    Renderer = renderer,
                    WorkspaceId = Guid.Parse(workspaceId),
                    InheritedId = inheritedId is null ? null : Guid.Parse(inheritedId),
                    IsAbstract = isAbstract,
                    Sealed = isSealed,
                    AccessModifier = accessModifier,
                    PortalVisible = portalVisible,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                });

            /// <summary>
            /// Adds a shared development class and its concrete department class.
            /// </summary>
            /// <param name="baseId">The identifier of the class in the abstract workspace.</param>
            /// <param name="departmentClassId">The identifier of the concrete class.</param>
            /// <param name="departmentId">The identifier of the department workspace.</param>
            /// <param name="name">The name of both classes.</param>
            /// <param name="description">The purpose of the classes.</param>
            /// <param name="iconName">The bundled icon name.</param>
            /// <param name="kind">The object kind.</param>
            /// <param name="renderer">The renderer override, if any.</param>
            void addDevelopment(string baseId, string departmentClassId, string departmentId, string name, string description,
                string iconName, string kind = ObjectKind.Issue, string renderer = null)
            {
                add(baseId, name, description, iconName, DevelopmentWorkspaceId, isAbstract: true, kind: kind, renderer: renderer);
                add(departmentClassId, name, description, iconName, departmentId, kind: kind, renderer: renderer, inheritedId: baseId);
            }

            // workspace: ACME headquarters
            add("8ADCA916-65C7-48CE-AFDA-B96EC78C9853", "ProductNews", AcmeProductNewsDescription, "product-news", AcmeWorkspaceKeyId, kind: ObjectKind.Blog);
            add("B873B3F9-002C-4DCE-9B22-049D69CCA2FA", "CorporateHandbook", "The organisation chart, product principles and office policies.", "corporate-handbook", AcmeWorkspaceKeyId, kind: ObjectKind.Document);
            add("1734C182-8ADE-430D-81A4-D1DB8B9C2B64", "CorporateDecision", "Company decisions reviewed by the departments affected.", "corporate-decision", AcmeWorkspaceKeyId);

            // workspace: Configuration Database (CMDB)
            add("083DA1FE-9E75-47B4-8CC4-39106000847B", "Compliance", "Compliance rules and audits.", "compliance", "D651799A-690E-4CFF-AE0C-D3341CA3BBB4");
            add("7320C34D-F58A-4D7F-9761-8A998B9BFEC3", "Asset", "Configuration items and assets.", "asset", "D651799A-690E-4CFF-AE0C-D3341CA3BBB4", kind: ObjectKind.Asset);
            add("4112E505-B27F-427B-91E6-756C95FC307F", "Relationship", "Dependencies and relations between assets.", "relationship", "D651799A-690E-4CFF-AE0C-D3341CA3BBB4");
            add("23998D21-5457-4779-921F-0420B3D41967", "Policy", "Configuration and governance policies.", "policy", "D651799A-690E-4CFF-AE0C-D3341CA3BBB4", isSealed: true);
            add("2D562E0C-CCF0-4484-8085-CC9FCA57E163", "Approval", "Approval workflows for configuration changes.", "configuration-approval", "D651799A-690E-4CFF-AE0C-D3341CA3BBB4");
            add("237B8990-4BD2-4606-AC49-9BE35B769EF5", "Vulnerability", "Security vulnerabilities and risk items.", "vulnerability", "D651799A-690E-4CFF-AE0C-D3341CA3BBB4");
            add("969A4DAF-6B4D-4908-BA94-E4A46FD97BD0", "ChangeRequest", "Requests for configuration changes.", "change-request", "D651799A-690E-4CFF-AE0C-D3341CA3BBB4");

            // shared development classes and their department specializations
            addDevelopment("4411D773-811A-4242-95CC-22CFC9B78CDA", "E190A201-FE66-4157-85EA-F30E52663131", PlatformWorkspaceId,
                "Repository", "Source code repositories.", "repository");
            addDevelopment("B95B82D2-4C70-4908-ABF6-2525F9AC378B", "E190A202-FE66-4157-85EA-F30E52663131", PlatformWorkspaceId,
                "BuildPipeline", "Automated build pipelines.", "build-pipeline");
            addDevelopment("41BF8EF5-03B8-4CCD-8666-83D91450ABC5", "E190A203-FE66-4157-85EA-F30E52663131", SoftwareWorkspaceId,
                "Release", "Release management and deployment.", "release", kind: ObjectKind.Blog);
            addDevelopment("0657665A-051F-4DB5-A782-265A1FE373DD", "E190A204-FE66-4157-85EA-F30E52663131", SoftwareWorkspaceId,
                "Task", "Development tasks and work items.", "task");
            addDevelopment("C43355BF-2EE1-4B0C-8632-9F9C17FDCAF4", "E190A205-FE66-4157-85EA-F30E52663131", QualityWorkspaceId,
                "Bug", "Bug tracking and issue management.", "bug");
            addDevelopment("1CF19C71-6FFA-4006-8014-929D3D0079F8", "E190A206-FE66-4157-85EA-F30E52663131", SoftwareWorkspaceId,
                "Documentation", "Technical documentation and specs.", "documentation", kind: ObjectKind.Document);
            // the same kind as Documentation - it stands in the same page tree - but filed
            // through the input mask of its forms instead of written as prose, so the seed
            // carries one class of every renderer the core ships
            addDevelopment("7B2F91C4-3A65-4E0D-9C87-15D4E8A6032B", "E190A207-FE66-4157-85EA-F30E52663131", QualityWorkspaceId,
                "Specification", "Specification sheets captured through a structured input mask.", "specification", kind: ObjectKind.Document, renderer: ObjectRenderer.Form);
            addDevelopment("D3F7D136-F214-4E4C-8CB5-9F43659F46A7", "E190A208-FE66-4157-85EA-F30E52663131", SoftwareWorkspaceId,
                "Sprint", "Agile sprint planning and tracking.", "sprint");

            // workspace: Finance and Controlling (FIN)
            add("9BDF73BB-9777-4FA5-9335-DA00A55D5337", "Budget", "Budget planning and allocation.", "budget", "9994445E-FDBE-42E2-A3A0-65DF13CB453B");
            add("EFD694A1-5E7E-4C21-BC4A-1F270A9BDE01", "Invoice", "Invoices and billing documents.", "financial-invoice", "9994445E-FDBE-42E2-A3A0-65DF13CB453B");
            // calculations are kept as workbooks: the spreadsheet renderer is offered on documents, so
            // the seed carries a class of it beside the prose and form documents
            add("5C0B7E2A-91D4-4F3B-A8E6-2D7F4C1B9E30", "Calculation", "Budgets, cost comparisons and forecasts kept as workbooks.", "calculation", "9994445E-FDBE-42E2-A3A0-65DF13CB453B", kind: ObjectKind.Document, renderer: ObjectRenderer.Spreadsheet);
            add("2DC257FD-74D5-4187-B845-E36BAAC30694", "Approval", "Financial approval workflows.", "financial-approval", "9994445E-FDBE-42E2-A3A0-65DF13CB453B");
            add("20C2A713-0593-4A01-8E54-44FCC8D09035", "CostCenter", "Cost center management.", "cost-center", "9994445E-FDBE-42E2-A3A0-65DF13CB453B");
            add("C9CF53BA-1114-463F-B053-18469914E3E6", "Contract", "Financial contracts and agreements.", "financial-contract", "9994445E-FDBE-42E2-A3A0-65DF13CB453B");
            add("2113E9E7-5F5F-48B7-8E16-57BD1EBBDA0B", "Forecast", "Financial forecasting.", "forecast", "9994445E-FDBE-42E2-A3A0-65DF13CB453B");

            // workspace: Human Resources (HR)
            add("FAF023A8-9DEF-49E5-A043-3E9C547F3BC8", "Employee", "Employee master data.", "employee", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("6362F942-9B91-4352-A177-E1A0E6FEF673", "Onboarding", "Onboarding workflows.", "onboarding", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("091A41C4-80A3-40C2-A607-B9F2069D613D", "Position", "Job positions and roles.", "position", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("E54E59DB-48E5-4357-9B9B-839F5074E0E1", "Absence", "Absence and vacation tracking.", "absence", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("EA0BA82B-16C7-4422-AE2E-E56EBBD447AB", "Training", "Employee training and certifications.", "training", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("5435188C-F44D-4D2D-B664-2CF689F3BAA3", "OrganizationUnit", "Departments and org structure.", "organization-unit", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");

            add("6E3843FE-0BD7-4F29-993B-D146A53A4C74", "Hiring", "Headcount approval, hiring decisions and start-date coordination.", "hiring", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("A624CB68-FF2E-48FC-8899-DCF3D647801F", "SalaryReview", "Confidential compensation reviews and authorised increases.", "salary-review", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("5129AA14-60FB-4519-8DD7-0A2EFCC36DAE", "SickLeave", "Absence notifications, coverage and return dates.", "sick-leave", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("421197C6-6C0A-4783-80D1-62CA5FA450A7", "LeaveRequest", "Vacation requests with balance and team coverage checks.", "leave-request", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");
            add("F6EED870-51C0-4233-8391-CF5A4FD63732", "Improvement", "Employee proposals, trials and measured improvements.", "improvement", "8C8F10A2-4A98-4A8C-B0C4-12359CAC3C5F");

            // workspace: Product Management(PM)
            add("4C1473C2-F2FB-4D94-84C5-9673F237EB9C", "Feature", "Product features and epics.", "feature", "25F04599-C02A-4BEF-80B1-5957FBBB1FED");
            add("C1B890BA-8BF0-42E9-9787-C3C499175B6F", "ReleasePlan", "Release planning and timelines.", "release-plan", "25F04599-C02A-4BEF-80B1-5957FBBB1FED");
            add("23A68A06-5045-49F9-B81A-A30A7B163248", "Roadmap", "Product roadmap items.", "roadmap", "25F04599-C02A-4BEF-80B1-5957FBBB1FED");
            add("9289A89E-672F-4273-84EC-90B227C74252", "Requirement", "Functional and non-functional requirements.", "requirement", "25F04599-C02A-4BEF-80B1-5957FBBB1FED");
            add("737EDAC2-DB73-4C21-A937-93836E3C704A", "Stakeholder", "Stakeholder management.", "stakeholder", "25F04599-C02A-4BEF-80B1-5957FBBB1FED");
            add("AB898A6D-8008-4425-BC00-F2D98F61ACF6", "UseCase", "Use cases and scenarios.", "use-case", "25F04599-C02A-4BEF-80B1-5957FBBB1FED");

            // workspace: Procurement (PROC)
            add("EBA77F0B-0EF1-4548-AC2C-9F6669D54AA4", "PurchaseOrder", "Purchase orders and requests.", "purchase-order", "D35FDCD6-5B11-4043-98D6-215DF414D99C");
            add("858ADDB3-3A1B-4995-A340-1BF761259FA5", "Supplier", "Supplier and vendor data.", "supplier", "D35FDCD6-5B11-4043-98D6-215DF414D99C");
            add("8E6647BB-E2CF-416C-B0E3-C445686E271D", "Contract", "Procurement contracts.", "supplier-contract", "D35FDCD6-5B11-4043-98D6-215DF414D99C");
            add("CF323A7C-FDC2-486C-895B-C7AFA4978C1D", "Tender", "Tender and bidding processes.", "tender", "D35FDCD6-5B11-4043-98D6-215DF414D99C");
            add("AD4EF26A-B871-4000-B5F1-89D4510F4992", "Invoice", "Procurement-related invoices.", "supplier-invoice", "D35FDCD6-5B11-4043-98D6-215DF414D99C");
            add("E8E3A5FD-BD60-40AC-8590-4C24C0E5A7ED", "Delivery", "Delivery and logistics tracking.", "delivery", "D35FDCD6-5B11-4043-98D6-215DF414D99C");

            // workspace: IT Service Desk (SD)
            // Ticket, Incident, and ServiceRequest are exposed in the customer portal as
            // request types; their objects surface as portal issues.
            add("02A1933C-3209-4E17-B228-3468A18543E8", "Ticket", "Service desk tickets.", "ticket", "F027A791-4219-4B1D-BA7C-2E7757091AAA", portalVisible: true);
            add("D16D1B15-C83F-4489-9B1F-CCC46855D619", "Incident", "Incident management.", "incident", "F027A791-4219-4B1D-BA7C-2E7757091AAA", portalVisible: true);
            add("14CF0195-8E7E-443A-A9CB-469C4C3C3DCC", "Problem", "Problem management.", "problem", "F027A791-4219-4B1D-BA7C-2E7757091AAA");
            add("481C4914-EA75-4B6B-96DC-6B594A1A7F3A", "Change", "Change management.", "change", "F027A791-4219-4B1D-BA7C-2E7757091AAA");
            add("4F80098A-C986-415A-9288-1C85232C27C9", "Knowledge", "Knowledge base articles.", "knowledge", "F027A791-4219-4B1D-BA7C-2E7757091AAA", kind: ObjectKind.Document);
            add("52A740B7-1978-454E-9A46-DF2D20888E2E", "ServiceRequest", "Service request items.", "service-request", "F027A791-4219-4B1D-BA7C-2E7757091AAA", portalVisible: true);
            add("5D2A9C40-6E1B-4F7A-9B93-A4C2D85E1F0A", "Announcement", "Service desk announcements and news.", "announcement", "F027A791-4219-4B1D-BA7C-2E7757091AAA", kind: ObjectKind.Blog);
        }
    }
}
