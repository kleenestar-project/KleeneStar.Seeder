using KleeneStar.Model;
using KleeneStar.Model.Entities;
using System;
using System.Linq;
using WebExpress.WebUI.WebIcon;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds the ACME staff and their team memberships.
    /// </summary>
    public static partial class DemoSeeder
    {
        private static readonly Guid MaraId = Guid.Parse("274AA58E-0A65-409C-AB6A-0C3271B5673C");
        private static readonly Guid RaviId = Guid.Parse("39F39E8A-234C-46C1-A16D-5B403B8BDC39");
        private static readonly Guid LinaId = Guid.Parse("3A14FA07-8933-4D56-8BFD-E61B303F034A");
        private static readonly Guid NadineId = Guid.Parse("3270068B-7FFC-4E9B-99E2-F9186FC38E78");
        private static readonly Guid HenkId = Guid.Parse("7F870608-E40E-4DC4-AF1F-C5C58E049528");
        /// <summary>
        /// The title of ACME’s chief executive.
        /// </summary>
        private const string ExecutivePosition = "Chief Executive";

        /// <summary>
        /// The profile introduction of ACME’s chief executive.
        /// </summary>
        private const string ExecutiveBio = "Vesper leads ACME with kindness and curiosity. She welcomes honest feedback, makes time for colleagues and enjoys sharing tea and biscuits at prototype reviews.";

        private static readonly Guid VesperId = Guid.Parse("32512FAD-2E9F-4BA2-BF9D-41B4A61F3011");
        private static readonly Guid LeoId = Guid.Parse("01BF5A11-6963-4747-9210-B62AC9DA390E");

        private static readonly Guid PlatformTeamId = Guid.Parse("75288D37-FB03-498D-B7DD-0B0877389182");
        private static readonly Guid FieldTeamId = Guid.Parse("14B1194A-A9F5-4AFA-AC53-7FD7BFFD6AB0");
        private static readonly Guid QualityTeamId = Guid.Parse("848B4AD6-7B7D-41F4-A23F-B367E565A9C0");
        private static readonly Guid ProductTeamId = Guid.Parse("9864E901-F431-4762-84D9-9889B9694FC0");
        private static readonly Guid FinanceTeamId = Guid.Parse("E9D1F99B-7133-4CE7-9BDD-2667593807EA");
        private static readonly Guid ExecutiveTeamId = Guid.Parse("F85E25A2-82F1-4364-A431-A3FCBF28044F");
        private static readonly Guid PeopleTeamId = Guid.Parse("66C9EAC1-04A7-451E-A3A7-3810979D432E");

        private static readonly (Guid Id, string Name, string Description)[] CompanyTeams =
        [
            (PlatformTeamId, "Platform & Firmware", "Maintains ParadeDesk and the software used to rehearse display sessions."),
            (FieldTeamId, "Field Operations", "Prepares display tables and supports the Hamburg and Rotterdam sample sessions."),
            (QualityTeamId, "Quality & Calibration", "Inspects sample finishes, reviews supplier evidence and releases spare parts."),
            (ProductTeamId, "Product Delivery", "Plans releases, reviews pilot results and coordinates customer communications."),
            (FinanceTeamId, "Finance & Procurement", "Owns purchasing, receipt reconciliation and the pilot equipment budget."),
            (PeopleTeamId, "People Operations", "Coordinates hiring, employee services and workplace improvements."),
            (ExecutiveTeamId, "Executive Office", "Maintains ACME’s charter and reviews company-wide decisions.")
        ];

        /// <summary>
        /// Returns the stable directory of fictional ACME employees.
        /// </summary>
        /// <returns>The profile details and team memberships.</returns>
        private static (Guid Id, string Name, string Handle, string Department, string Position,
            string Location, string Bio, string CostCenter, Guid[] Groups)[] GetCompanyProfiles() =>
        [
            (MaraId, "Mara Voss", "mara.voss", "Product", "Product Manager", "Hamburg, DE",
                "Runs the Hamburg and Rotterdam sample trials and turns host feedback into release criteria.", "CC-3100", [ProductTeamId, DemoGroupIds[1]]),
            (RaviId, "Ravi Mehta", "ravi.mehta", "Engineering", "Firmware Lead", "Bremen, DE",
                "Owns ParadeDesk releases and verifies the one-lap reconnect fixture.", "CC-2200", [PlatformTeamId, DemoGroupIds[0]]),
            (LinaId, "Lina Park", "lina.park", "Operations", "Quality Engineer", "Rotterdam, NL",
                "Maintains the sample inspection bench and reviews evidence for every material lot.", "CC-4200", [QualityTeamId, FieldTeamId]),
            (NadineId, "Nadine Okafor", "nadine.okafor", "People & Culture", "People Operations Partner", "Hamburg, DE",
                "Coordinates employee onboarding, showroom access and safe sample handling training.", "CC-5100", [PeopleTeamId]),
            (HenkId, "Henk Bakker", "henk.bakker", "Finance", "Procurement Controller", "Rotterdam, NL",
                "Reconciles supplier invoices and tracks the cost of the spare equipment pool.", "CC-6100", [FinanceTeamId]),
            (LeoId, "Leo Moretti", "leo.moretti", "Operations", "Field Service Lead", "Hamburg, DE",
                "Prepares showroom sample tables and coordinates handover with the service desk.", "CC-4100", [FieldTeamId, DemoGroupIds[2]]),
            (Guid.Parse("4292CCC1-B65A-45A3-91C0-83F07A49680B"), "Freya Adler", "freya.adler", "Engineering", "Site Reliability Engineer", "Bremen, DE",
                "Monitors the ParadeDesk rollout and checks for delayed rehearsal entries.", "CC-2200", [PlatformTeamId, DemoGroupIds[0]]),
            (Guid.Parse("6D578F2C-3632-4FCD-BC33-BFD546728727"), "Samuel Mensah", "samuel.mensah", "Operations", "Field Technician", "Hamburg, DE",
                "Prepares the Window Parade displays and maintains the showroom spare kits.", "CC-4100", [FieldTeamId]),
            (Guid.Parse("67783B2D-1EFB-4754-BF16-FAD10E3A3C22"), "Anika Singh", "anika.singh", "Product", "UX Researcher", "Hamburg, DE",
                "Observes showroom handovers and tests display instructions with visitors and hosts.", "CC-3100", [ProductTeamId]),
            (Guid.Parse("A60224B9-7E47-4433-BE3D-14EDDDADAC88"), "Tobias Krämer", "tobias.kraemer", "Engineering", "Embedded Systems Engineer", "Bremen, DE",
                "Maintains showroom tablet fixtures and the ParadeDesk reconnect test suite.", "CC-2200", [PlatformTeamId]),
            (Guid.Parse("65E1E9B3-2929-4072-AC27-739F13A13AC2"), "Isabel Costa", "isabel.costa", "Customer Support", "Support Specialist", "Rotterdam, NL",
                "Reviews operator tickets in Dutch and English and curates the site handbook.", "CC-4300", [DemoGroupIds[2]]),
            (Guid.Parse("242A0B1C-7218-4F99-8779-E29194419D30"), "Jun Tanaka", "jun.tanaka", "Operations", "Calibration Technician", "Rotterdam, NL",
                "Checks shade and seam samples, records lot evidence and releases approved Pocket Weather felt drops.", "CC-4200", [QualityTeamId]),
            (Guid.Parse("73E1829F-159B-4380-B038-74C2E597896E"), "Klara Neumann", "klara.neumann", "Finance", "Accounts Payable Specialist", "Hamburg, DE",
                "Checks the purchase order, goods receipt and invoice before releasing payment.", "CC-6100", [FinanceTeamId]),
            (Guid.Parse("FEB12F40-1F24-4679-BB57-6D706D4BC366"), "Karim Haddad", "karim.haddad", "Operations", "Depot Coordinator", "Rotterdam, NL",
                "Schedules Rotterdam sample reviews and assigns hosts for supervised visits.", "CC-4100", [FieldTeamId, DemoGroupIds[2]]),
            (Guid.Parse("5934BA21-8235-4A01-8AFA-01B3763E9910"), "Imani Brooks", "imani.brooks", "People & Culture", "Training Coordinator", "Hamburg, DE",
                "Maintains the showroom induction and schedules supervised product demonstrations.", "CC-5100", [PeopleTeamId]),
            (Guid.Parse("C8117FBE-41A1-4156-A5AD-BDA8B786BE98"), "Declan Byrne", "declan.byrne", "Engineering", "Test Automation Engineer", "Bremen, DE",
                "Builds rehearsal fixtures for reconnect, duplicate laps and time-zone tests.", "CC-2200", [PlatformTeamId, QualityTeamId]),
            (Guid.Parse("37785C46-2173-42D8-87CD-F9826AD2773C"), "Elif Demir", "elif.demir", "Product", "Technical Writer", "Hamburg, DE",
                "Keeps installation guides and partner release notes in step with the product.", "CC-3100", [ProductTeamId, DemoGroupIds[1]]),
            (Guid.Parse("3212ACE0-0A2A-4C04-8AF7-DCE0CC27FE6C"), "Willem Smit", "willem.smit", "Finance", "Buyer", "Rotterdam, NL",
                "Negotiates sample material lead times and coordinates split deliveries with suppliers.", "CC-6100", [FinanceTeamId]),
            (Guid.Parse("3A9533E6-19B8-450D-AAD9-2C72BFEDA803"), "Mei Chen", "mei.chen", "Operations", "Quality Analyst", "Rotterdam, NL",
                "Reviews shade-card traceability and checks that held sample parts stay out of released stock.", "CC-4200", [QualityTeamId]),
            (Guid.Parse("0CFA88E6-58BA-4C26-A361-E9FEF24D603C"), "Mateo Vega", "mateo.vega", "Customer Support", "Incident Coordinator", "Hamburg, DE",
                "Maintains the showroom support queue and coordinates escalations with sample hosts.", "CC-4300", [DemoGroupIds[2], FieldTeamId]),
            (Guid.Parse("4FE64D10-D069-4643-ADDB-9B9E625D8C34"), "Ingrid Falk", "ingrid.falk", "People & Culture", "People Operations Lead", "Hamburg, DE",
                "Reviews onboarding completion and plans showroom coverage with team leads.", "CC-5100", [PeopleTeamId]),
            (Guid.Parse("B98C5C00-ED0E-4AB3-8498-D1923952802F"), "Dev Kapoor", "dev.kapoor", "Product", "Implementation Manager", "Rotterdam, NL",
                "Coordinates showroom sign-off after the first sample sessions in Hamburg and Rotterdam.", "CC-3100", [ProductTeamId, FieldTeamId]),
            (VesperId, "Dr. Vesper Null", "vesper.null", "Executive Office", ExecutivePosition, "Hamburg, DE",
                ExecutiveBio, "CC-0001", [ExecutiveTeamId])
        ];

        /// <summary>
        /// Adds missing ACME team groups by their stable identifiers.
        /// </summary>
        /// <param name="db">The database context containing the demo groups.</param>
        private static void SeedCompanyTeams(KleeneStarDbContext db)
        {
            var existing = db.Groups.Select(g => g.Id).ToHashSet();
            foreach (var (id, name, description) in CompanyTeams.Where(team => !existing.Contains(team.Id)))
            {
                db.Groups.Add(new Group(id) { Name = name, Description = description });
            }
        }

        /// <summary>
        /// Adds the ACME staff without changing profiles already present in the store.
        /// </summary>
        /// <param name="db">The database context containing the company team groups.</param>
        private static void SeedCompanyProfiles(KleeneStarDbContext db)
        {
            var profiles = GetCompanyProfiles();
            var existing = db.Identities.Select(i => i.Id).ToHashSet();
            var groups = db.Groups.ToDictionary(g => g.Id);
            foreach (var profile in profiles.Where(p => !existing.Contains(p.Id)))
            {
                var identity = new Identity
                {
                    Id = profile.Id,
                    Name = profile.Name,
                    UserName = profile.Handle,
                    Email = profile.Handle + "@acme.example",
                    EmailVerified = true,
                    Avatar = ImageIcon.FromString(KleeneStarPlugin.ImageRoot + profile.Handle.Replace('.', '-') + ".jpg"),
                    Bio = profile.Bio,
                    Department = profile.Department,
                    Position = profile.Position,
                    Location = profile.Location,
                    CostCenter = profile.CostCenter,
                    PersonnelNumber = $"NL-{Array.IndexOf(profiles, profile) + 116:D4}",
                    Language = "en",
                    DateFormat = "dd.MM.yyyy",
                    WeekStart = WeekStart.Monday,
                    PasswordChanged = DateTime.UtcNow,
                    GroupMemberships = [.. profile.Groups.Where(groups.ContainsKey)
                        .Select(id => new IdentityGroupMembership { Group = groups[id] })]
                };

                identity.PasswordHash = IdentityPassword.Hash(identity, DemoPassword);
                db.Identities.Add(identity);
            }
        }

        /// <summary>
        /// Refreshes the original executive profile wherever the earlier seed defaults are still in use.
        /// </summary>
        /// <param name="db">The database context containing the ACME identities.</param>
        private static void RefreshAcmeExecutive(KleeneStarDbContext db)
        {
            var profile = db.Identities.SingleOrDefault(identity => identity.Id == VesperId);
            if (profile is null)
            {
                return;
            }

            if (profile.Position == "Chief Executive and Supervillain")
            {
                profile.Position = ExecutivePosition;
            }

            if (profile.Bio == "Plans world domination via impeccably packaged desk objects. Accepts challenges to the plan in triplicate.")
            {
                profile.Bio = ExecutiveBio;
            }

            if (profile.Avatar?.Uri?.ToString() == KleeneStarPlugin.ImageRoot + "vesper-null.4b6c058d4d81.jpg")
            {
                profile.Avatar = ImageIcon.FromString(KleeneStarPlugin.ImageRoot + "vesper-null.jpg");
            }
        }
    }
}
