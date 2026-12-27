using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace KleeneStar.Seeder
{
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Seeds example organizations: one made of a tenant, one spanning two customers and
        /// one made of groups and single people.
        /// </summary>
        /// <param name="db">The database context.</param>
        private static void SeedOrganizations(KleeneStarDbContext db)
        {
            var tenants = db.Tenants.AsNoTracking().ToList();
            var groups = db.Groups.AsNoTracking().ToList().Where(x => DemoGroupIds.Contains(x.Id)).OrderBy(x => x.Name).ToList();
            var identities = db.Identities.AsNoTracking().ToList();

            var acme = tenants.Where(x => x.Name == "Acme Corp").Select(x => x.Id).ToList();
            var globex = tenants.Where(x => x.Name == "Globex Inc").Select(x => x.Id).ToList();
            var people = identities.Where(x => x.Id == AliceId || x.Id == SupportId).Select(x => x.Id).ToList();
            var marketers = identities.Where(x => x.Id == MarketerId).Select(x => x.Id).ToList();

            void add(string name, string description, Organization organization)
            {
                organization.Name = name;
                organization.Description = description;
                organization.Created = organization.Updated = DateTime.UtcNow;
                db.Organizations.Add(organization);
            }

            add("Acme Group", "Everybody who works for Acme.", new Organization { TenantIds = acme });
            add("Partner Alliance", "Globex together with the Acme people who look after the partnership.", new Organization { TenantIds = globex, IdentityIds = people });
            add("Product Launch", "The teams preparing the next launch.", new Organization { GroupIds = [.. groups.Take(2).Select(x => x.Id)], IdentityIds = marketers });

            // a sub-organization: who belongs to it belongs to the Acme Group too
            var group = db.Organizations.Local.Single(x => x.Name == "Acme Group");
            add("Acme Marketing", "The marketing people of Acme.", new Organization { ParentId = group.Id, IdentityIds = marketers });
        }
    }
}
