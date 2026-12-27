# KleeneStar.Seeder

The plugin `kleenestar.seeder` writes the demonstration and test data of KleeneStar into the
database. The base data every database needs is written by the model (`KleeneStarDbSeeder`); this
plugin adds everything that exists only to demonstrate or test the product.

## Base data and demo data

|Written by                                          |Data
|----------------------------------------------------|-------------------------------------------------------------------
|`KleeneStar.Model` (`KleeneStarDbSeeder.SeedAsync`) |maintenance record, branding record, administrators group (`Group.AdministratorsId`), built-in groups (`Group.AuthenticatedId`, `Group.AnonymousId`), administrator account (`KleeneStarDbSeeder.AdministratorId`, user `admin`, password from `Administrator:InitialPassword`, else `KleeneStarDbSeeder.InitialPassword`, random in `Release`; printed on the console; change required in `Release`), password placeholder upgrade, status categories (ToDo, InProgress, Waiting, Done), relation catalog (eight `ObjectRelationType` rows), audit genesis event |
|`KleeneStar.Seeder` (`DemoSeeder.SeedAsync`)        |workspace categories, tenants, ACME teams and demo profiles, deputy of the administrator, eleven workspaces (`DemoSeeder.DemoWorkspaceIds`) with team grants, classes, fields, forms, security levels, templates, priorities, statuses, workflows, objects, object classifications, values, commits, labels, shares and watchers, pinned landing documents, insights, object views, sprints (the history of their issues dated into the sprint, so the burndown has moments to measure), saved searches, workspace bookmarks, calendars, SLA policies, approval policies of `DEV` with approvals in its departments, comments, attachments, object relations, a mail intake of `SD` (incidents) with a mapping and a log of received mails, workspace home pages, audit event of the demo run

## ACME demo company

The ACME company workspace has its own logo and a self-contained organisation chart with the seven leaders’ portraits.
It brings together launch news and internal decisions under
Dr. Vesper Null, a friendly chief executive who welcomes ideas from every team. ACME makes physical desk objects inspired by the interfaces and rituals found in KleeneStar. The company blog introduces Queue Carousel, Approval Stamp and Insight Prism as the Desk Workflow Collection. Earlier objects include Cloud Anchor, Nap Nook, Button Bloom, Moon Mail and Puddle Patrol. The Hamburg showroom runs one-lap demonstrations of Window Parade and the Rotterdam sample studio reviews Pocket Weather, a tiny felt cloud that drops one felt raindrop. The two samples provide the story for support, procurement and internal software records.

The company directory adds 22 fictional employees and their chief executive, Dr. Vesper Null. Each employee has a bundled comic
portrait and belongs to one or more team groups. The original demonstration accounts and base administrator
receive portraits when their current image is missing or is the generated default. The People Operations workspace is reserved for its team and
administrators. Finance and Procurement have the same arrangement for their shared team.

The demo contains fourteen illustrated blog posts, fourteen operational guides and the company handbook. The guides explain how to use
fictional ACME software including ParadeDesk, BenchLedger, BayTwin, ShiftSlate and StudioRoute. The guides use the editor's table of
contents add-on. Threads vary in length and demonstrate formatted replies, inline photographs and a linked press card.
Sample records also carry CSV and text attachments. Class and insight icons use bundled white pictograms on a shared
colour background. The development classes reuse their base class symbols, and the development home pages share a symbol.
HR includes dedicated hiring, salary review, sick leave,
vacation and employee improvement workflows with their own forms. The software development and
finance workspaces also retain structured specifications and workbook documents.

The development workspace illustrates workspace inheritance in a fresh demo store. The abstract
`DEV` workspace owns the shared class definitions. Software Development (`DEVSW`), Platform
Engineering (`DEVPLAT`) and Software Quality (`DEVQA`) each inherit directly from `DEV`.
Their concrete classes derive from the shared classes and hold the operational demo records.
`DEV` also owns four approval policies (*Release approval*, *Specification review*, *Fix verification*,
*Pipeline change*) with the access modifier `Protected`, which the departments inherit. Pending, approved
and rejected approvals are seeded on the departments' objects to match their states; the first pending one
of a policy is overdue. An existing demo store receives them once `DEV` has no policy.

The ACME issue overview carries two reporting tabs. Revenue covers five completed calendar fiscal years, and
Product Forecast covers the current year and two following years. All amounts are fictional and shown in
thousands of euros. The forecast shows Queue Carousel, Approval Stamp and Insight Prism.
Both tabs use the standard WebExpress dashboard chart and are added to existing ACME demo workspaces at startup.

The prose guides and workspace home pages each carry five to eight topic sections. Guides use linked
section headings in the editor's table of contents. On an existing demo, the seed expands original
descriptions that still match the earlier fixture and leaves drafts and edited descriptions in place.

Each demo home page begins with a wide SVG banner. The colour and pictogram identify the workspace,
and the picture uses an embedded asset served by the seeder plugin. On startup, an existing home
page receives its banner when the published description matches the seed and there is no draft.

## Execution

1. The constructor of `KleeneStarApplication` calls `DatabaseStartup.Run`: migration, then the
   base seed, under the cluster lock `kleenestar.core.database` and the EF database lock.
2. `KleeneStarApplication.Run` calls `DatabaseStartup.RunSeeds` with
   `CoreHub.DatabaseSeedManager.Seeds` under the same two locks. The constructor cannot run plugin
   seeds: it is called while the core plugin is registered, before the other plugins are.
3. The core then runs the hierarchy verifier, rebuilds the path index (`ObjectPath`) and checks the
   home pages, so the seeded objects are covered.

`DatabaseSeedManager` holds a `PluginTypeCatalog<IDatabaseSeed>`: every `public sealed` top level
implementation of `KleeneStar.Core.WebSeed.IDatabaseSeed` with a public parameterless constructor
in a plugin assembly. The seeds run in ascending `Order`, then by `Key`. A seed that throws is
logged, its tracked entities are discarded and the next seed runs; the start continues.

`WebSeed/DemoSeed` is the plugin's seed (`Key` = `kleenestar.seeder`, `Order` = 100) and delegates
to `DemoSeeder.SeedAsync`.

## Rules of the demo seed

- **Store check.** `DemoSeeder.AppliesTo` holds when the store carries no workspace or at least one
  demo workspace. Otherwise the seed writes nothing: the demo accounts sign in with a published
  password.
- **Guards.** Fresh demo stores receive the scenario content, workflows, forms and initial grants.
  Existing demo stores receive missing ACME teams and profiles by stable identifier. Their existing
  profiles, records, form layouts and workspace grants are preserved. The retirement of the former
  help pages, the pinned labels and the workspace home pages run on every start.
- **Help.** The help pages of KleeneStar are product content and belong to the plugin
  `KleeneStar.Help` (workspace `HELP`, seed order 200, after this one). `RetireLandingPages`
  archives the copies an earlier version of this seed wrote into the service desk (`SD-9000` to
  `SD-9012`) and removes their help labels, provided a page still carries one and its seeded
  title, so the help is not listed twice.
- **Administrator.** The demo data references the base administrator by
  `KleeneStarDbSeeder.AdministratorId`. It sets Alice Engineer as its deputy and supplies a portrait
  when the account has no custom picture.
- **Accounts.** Every demo account is internal and signs in with `DemoSeeder.DemoPassword`
  (`kleenestar`).
- **Audit.** The run that writes the demo workspaces appends one `Seeded` event with agent
  `kleenestar.seeder` through `KleeneStarDbSeeder.RecordSeed`: next sequence after the head, sealed
  onto the head's hash, row counts of tenants, identities, groups, workspaces, classes, fields,
  workflows and objects. The genesis event of the base seed carries the agent
  `kleenestar.model.seeder`.

## Deployment

The host references the plugin in the `Debug` and `DebugLocal` configurations
(`KleeneStar/src/KleeneStar/KleeneStar.csproj`). The `Release` build, the package and the container
image (`BUILD_CONFIGURATION=Release`) start with the base data.

## Tests

`KleeneStar.Seeder.Test`:

- `UnitTestDemoSeeder`: content and idempotency of the demo data on top of the base seed.
- `UnitTestDemoSeed` covers discovery, the store check, the audit event, administrator preservation and seeding against the migrated SQLite schema.

The base seed is tested in `Kleenestar.Model.Test` (`UnitTestKleeneStarDbSeeder`), the plugin seed
runner in `KleeneStar.Core.Test` (`UnitTestDatabaseStartup`).

## Sample import

`ImportSampleSeed` (order 110) puts `beispiel-assets.csv` into `data/import/CMDB/` and defines the
import *Beispiel: Assets aus CSV* into the class `Asset`, to be run by hand. There once per database: a removed import does not come back (the audit log
remembers it), a database set up anew gets it again. An existing file is left as it is.
