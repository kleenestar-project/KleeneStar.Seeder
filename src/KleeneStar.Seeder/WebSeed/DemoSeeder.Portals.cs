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
    /// The demo service portals of the customer portal and their service requests.
    /// </summary>
    public static partial class DemoSeeder
    {
        private const string PortalIconPath = "/kleenestar/assets/icons/";

        /// <summary>
        /// The background picture of each example portal, by its key.
        /// </summary>
        private static readonly Dictionary<string, string> PortalBackgrounds = new(StringComparer.Ordinal)
        {
            ["it-services"] = "portal-bg-it.svg",
            ["acme-workplace"] = "portal-bg-workplace.svg",
            ["partner-support"] = "portal-bg-partner.svg"
        };

        /// <summary>
        /// Reads the background picture of an example portal.
        /// </summary>
        /// <param name="key">The key of the portal.</param>
        /// <returns>The picture.</returns>
        private static ImageIcon PortalBackground(string key)
        {
            return ImageIcon.FromString(PortalIconPath + PortalBackgrounds[key]);
        }

        /// <summary>
        /// Gives the example portals their background pictures in a database seeded before
        /// they had any. A database in which some portal already has one is left as it is.
        /// </summary>
        /// <param name="db">The database context.</param>
        private static void SeedPortalBackgrounds(KleeneStarDbContext db)
        {
            var portals = db.ServicePortals.ToList();

            if (portals.Any(x => x.Background is not null))
            {
                return;
            }

            foreach (var portal in portals.Where(x => PortalBackgrounds.ContainsKey(x.Key)))
            {
                portal.Background = PortalBackground(portal.Key);
            }
        }

        /// <summary>
        /// Adds three service portals with different audiences, assigns the service requests of
        /// the service desk to them and adds some of their own. This method does not save the
        /// changes.
        /// </summary>
        /// <param name="db">The database context.</param>
        private static void SeedServicePortals(KleeneStarDbContext db)
        {
            var classes = db.Classes
                .Include(x => x.Workspace)
                .AsNoTracking()
                .Where(x => x.PortalVisible)
                .ToList()
                .Where(x => x.Workspace?.Key == "SD")
                .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

            if (!classes.TryGetValue("ServiceRequest", out var requests) || !classes.TryGetValue("Incident", out var incidents))
            {
                return;
            }

            var tenants = db.Tenants.AsNoTracking().ToList();

            ServicePortal Portal(string key, string name, string description, string icon, params string[] audience)
            {
                var portal = new ServicePortal
                {
                    Key = key,
                    Name = name,
                    Description = description,
                    Icon = ImageIcon.FromString(PortalIconPath + icon),
                    TenantIds = [.. tenants.Where(x => audience.Contains(x.Name)).Select(x => x.Id)],
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                };

                db.ServicePortals.Add(portal);

                return portal;
            }

            var it = Portal("it-services", "IT Service Portal", "Hardware, software and help when something does not work. Open to everybody who is signed in.", "service-request.svg");
            it.Background = PortalBackground(it.Key);
            var workplace = Portal("acme-workplace", "Acme Workplace", "Everything around the Acme workplace: new colleagues, access rights and rooms.", "onboarding.svg", "Acme Corp");
            workplace.Background = PortalBackground(workplace.Key);
            var partner = Portal("partner-support", "Partner Support", "Support for the integrations of our partners.", "relationship.svg", "Globex Inc");
            partner.Background = PortalBackground(partner.Key);

            // the articles of the service desk answer the questions asked in these two portals; the
            // workplace portal shows one without a knowledge base
            if (db.Classes.AsNoTracking().FirstOrDefault(x => x.Workspace.Key == "SD" && x.Name == "Knowledge" && x.Kind == ObjectKind.Document) is { } knowledge)
            {
                it.KnowledgeClassIds = [knowledge.Id];
                partner.KnowledgeClassIds = [knowledge.Id];
            }

            var templates = db.Templates.Where(x => x.ServiceRequest).ToList();

            foreach (var template in templates.Where(x => x.ClassId == requests.Id || x.ClassId == incidents.Id))
            {
                template.PortalIds = [it.Id];
            }

            // a service request can belong to several portals
            foreach (var template in templates.Where(x => x.Name == "Software Issue"))
            {
                template.PortalIds = [it.Id, partner.Id];
            }

            // what the requester is asked for differs per service request
            Fields(templates, "Software Issue", ("Impact", PortalFieldSetting.Optional), ("Urgency", PortalFieldSetting.Optional));
            Fields(templates, "Outage Report", ("Description", PortalFieldSetting.Required), ("Impact", PortalFieldSetting.Required), ("Urgency", PortalFieldSetting.ReadOnly));
            Fields(templates, "Software License", ("Priority", PortalFieldSetting.Hidden));

            void Add(ServicePortal portal, Class cls, string name, string description, string icon, string presets, params (string Field, string Mode)[] fields)
            {
                if (db.Templates.Any(x => x.Name == name))
                {
                    return;
                }

                db.Templates.Add(new Template
                {
                    Id = Guid.NewGuid(),
                    Name = name,
                    Description = description,
                    Icon = ImageIcon.FromString(PortalIconPath + icon),
                    State = TemplateState.Active,
                    ServiceRequest = true,
                    PortalIds = [portal.Id],
                    PortalFields = PortalSettings(fields),
                    Presets = presets,
                    ClassId = cls.Id,
                    Created = DateTime.UtcNow,
                    Updated = DateTime.UtcNow
                });
            }

            Add(workplace, requests, "New Colleague", "Prepare account, notebook and access for somebody who joins the team.", "onboarding.svg",
                """{"Priority":"Medium"}""",
                ("Description", PortalFieldSetting.Required));
            Add(workplace, requests, "Access Rights", "Ask for access to an application, a share or a room.", "compliance.svg",
                """{"Priority":"Medium","Urgency":"Low"}""",
                ("Urgency", PortalFieldSetting.Optional));
            Add(partner, incidents, "Integration Problem", "An interface or a webhook of the partner integration does not answer as expected.", "build-pipeline.svg",
                """{"Priority":"P2 - High","Impact":"Medium","Urgency":"High"}""",
                ("Description", PortalFieldSetting.Required), ("Impact", PortalFieldSetting.Optional));
        }

        private static void Fields(IEnumerable<Template> templates, string name, params (string Field, string Mode)[] fields)
        {
            if (templates.FirstOrDefault(x => x.Name == name) is { } template)
            {
                template.PortalFields = PortalSettings(fields);
            }
        }

        private static string PortalSettings((string Field, string Mode)[] fields)
        {
            return JsonSerializer.Serialize(fields.Select(x => new PortalFieldSetting { Field = x.Field, Mode = x.Mode }));
        }
    }
}
