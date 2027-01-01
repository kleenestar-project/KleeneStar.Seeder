using KleeneStar.Core;
using KleeneStar.Core.WebManager;
using KleeneStar.Core.WebSeed;
using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace KleeneStar.Seeder.WebSeed
{
    /// <summary>
    /// A CSV import that works out of the box: a file in the import directory of the workspace
    /// <c>CMDB</c> and an import of it into the class <c>Asset</c>, ready to be run.
    /// </summary>
    public sealed class ImportSampleSeed : IDatabaseSeed
    {
        private const string FileName = "beispiel-assets.csv";

        private const string SampleName = "Beispiel: Assets aus CSV";

        private static readonly Guid SampleId = new("5A3E9C41-7B0D-4F6A-9E52-1D8C4B7A2F10");

        private const string Content =
            "id;name;beschreibung;kategorie;seriennummer;standort;garantie bis\r\n" +
            "A-1001;Notebook Entwicklung 01;Arbeitsplatz im Team Plattform;Hardware;SN-48211;Berlin;2028-03-31\r\n" +
            "A-1002;Core-Switch Rechenzentrum;48 Ports, redundant angebunden;Network;SN-77120;Frankfurt;2029-11-30\r\n" +
            "A-1003;Lizenz Entwicklungsumgebung;Jahreslizenz für das Team;Software;LIC-3390;Berlin;2027-06-30\r\n" +
            "A-1004;Drucker Empfang;Farblaser;Hardware;SN-10553;Hamburg;2027-01-15\r\n" +
            "A-1005;Backup-Server;Sicherungsziel der Datenbanken;Hardware;SN-90417;Frankfurt;2030-05-31\r\n";

        /// <summary>Gets the key of the seed.</summary>
        public string Key => KleeneStarPlugin.Id + ".imports";

        /// <summary>Gets the position: after the demo data it builds on.</summary>
        public int Order => 110;

        /// <summary>
        /// Writes the file and the import once.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <returns>A task.</returns>
        public async Task SeedAsync(KleeneStarDbContext db)
        {
            var workspace = CoreHub.WorkspaceManager.GetWorkspaceByKey("CMDB");
            var admin = await db.Identities.AsNoTracking().FirstOrDefaultAsync(x => x.Name == "admin" || x.UserName == "admin");

            // only the demo workspace: a store of one's own that has a workspace CMDB stays as it is
            if (workspace is null || admin is null || !DemoSeeder.DemoWorkspaceIds.Contains(workspace.Id))
            {
                return;
            }

            var directory = ImportManager.DirectoryOf(workspace);
            var file = Path.Combine(directory, FileName);
            var @class = CoreHub.ClassManager
                .GetClasses(new WebExpress.WebIndex.Queries.Query<Class>().WhereEquals(x => x.WorkspaceId, workspace.Id))
                .FirstOrDefault(x => x.Name == "Asset");

            // there once per database: a removed import does not come back, as the audit log
            // remembers it, while a database set up anew gets it even if the file stayed
            if (@class is null
                || await db.ImportDefinitions.AnyAsync(x => x.Id == SampleId || (x.WorkspaceId == workspace.Id && x.Name == SampleName))
                || await db.AuditEvents.AnyAsync(x => x.TargetId == SampleId))
            {
                return;
            }

            var fields = ClassFields.Active(@class.Id);
            var mapping = new Dictionary<string, string>
            {
                [ImportManager.SummaryTarget] = "name",
                [ImportManager.DescriptionTarget] = "beschreibung"
            };

            foreach (var (field, column) in new[] { ("Category", "kategorie"), ("SerialNumber", "seriennummer"), ("Location", "standort"), ("WarrantyUntil", "garantie bis") })
            {
                if (fields.FirstOrDefault(x => x.Name == field) is { } found)
                {
                    mapping[ImportManager.FieldTarget + found.Id] = column;
                }
            }

            Directory.CreateDirectory(directory);

            // a file somebody changed is theirs
            if (!File.Exists(file))
            {
                await File.WriteAllTextAsync(file, Content, new UTF8Encoding(true));
            }

            CoreHub.ImportManager.AddImport(new ImportDefinition
            {
                Id = SampleId,
                Name = SampleName,
                WorkspaceId = workspace.Id,
                ClassId = @class.Id,
                SourceType = "csv",
                Settings = JsonSerializer.Serialize(new Dictionary<string, string> { ["location"] = FileName, ["delimiter"] = "auto" }),
                Mapping = JsonSerializer.Serialize(mapping),
                KeyColumn = "id",
                TimeOfDay = "02:00",
                Enabled = true,
                CreatorId = admin.Id
            });
        }
    }
}
