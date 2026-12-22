using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using WebExpress.WebApp.WebRelation;
using SeedObject = KleeneStar.Model.Entities.Object;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Updates the original showroom pilot records in existing ACME demonstration databases.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Identifies original pilot articles, guides and issues by their seeded content.
        /// </summary>
        private static readonly (string Key, string Class, int Position, string Title, string[] Descriptions, string Notes)[] EarlierSamplePilot =
        [
            ("DEV-13000", "Release", 0, "DockWatch 2.8: a quieter reconnect",
                ["03DA370C6E5692498319A7DFB8F1F05872F8B67CDE5305918A90F462E545C017"],
                "53144806B92BC677A749C4B04B0302476712695DFEEC936610AD66C6AA0C9E65"),
            ("DEV-13001", "Release", 1, "Calibration history in the device panel",
                ["AFB0AA950576EC3211DA27EF12C14B9973809F78124DEF4A3B34A8244A1A851D"],
                "3C37D0E86B1FC94D7FBE68CE67950496C04088334678DDD7BF20CFC05FA0BC69|6CEEBE1AE932D85BB546560B813544770D33E0C5B89981896CF34C3F4D203FC8"),
            ("DEV-13002", "Release", 2, "One export for the whole cold-room shift",
                ["3A2E36961622592AF893DF7D2F0B4D916695A75995F0EC0982A04739CB7A4B53"],
                "E27C61688A4E50422E13EEF9445FAA679DBF08B318421118C683127F0B30AA92|6CEEBE1AE932D85BB546560B813544770D33E0C5B89981896CF34C3F4D203FC8|BD27FE4DEA1B0E02B5587BAB2E96C8E4DF52D6D5D810CA646FE7A94CB0A7BDDD"),
            ("DEV-13003", "Release", 3, "Field notes from the first monitored handover",
                ["FE586C70052214651ED36376B941278BA3EE771F4D69AB425BDA882D308CAE8A"],
                "62AF4D0BAC0AAA2659783DA0526C084B84E54E55073DE1B4E82DA38BB043F41C|6CEEBE1AE932D85BB546560B813544770D33E0C5B89981896CF34C3F4D203FC8|BD27FE4DEA1B0E02B5587BAB2E96C8E4DF52D6D5D810CA646FE7A94CB0A7BDDD|582CB7A23E5FC5E81A970B4E8C720A77D7D036B2224EEC07410623A1012F4987"),
            ("SD-55000", "Announcement", 0, "Hamburg pilot: what the night shift needs to know",
                ["4D7424B30235DF21259C21DA219F06FE0934D639E7A7C2FE383EC7E0758F609A"],
                "6C174C3D7C86397B1F1E7E65DCABE9039102849A055AC2A24158CBB9707CD3D6"),
            ("SD-55001", "Announcement", 1, "Rotterdam starts monitoring the west cold room",
                ["7CEEC364561E263F984935EE2548ED9EAF322085AE192E2778976A84012B783D"],
                "9C2F0E127A1F99A25CA4918C8C7E93ACB1DBC380D66CC08928CD0FFE13559F11|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8"),
            ("SD-55002", "Announcement", 2, "A new collection point for replacement probes",
                ["38A08C25D304B7B05CDB16DD6DA24EC8340A6C7E0CD20CB4ED5E40E412EA04A2"],
                "2B858450199513AFABFA7C6DC43EF088C7FBF9E1943EB5D5FBC7A9026A60AE98|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8|4758EA53DCB925411EFFEC73CF467B9B7656D1407B9C4E3D0944D4359781538C"),
            ("SD-55003", "Announcement", 3, "Dock A03 installation complete",
                ["4701259B4636ECA943E800366ED7A874E88DCF641DDD8C15A58E4C167D45E3BB"],
                "2A45FCB36DE483E80173A9BC75651120A462765E40BCB3DCE57E2E23415D11E6|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8|4758EA53DCB925411EFFEC73CF467B9B7656D1407B9C4E3D0944D4359781538C|582CB7A23E5FC5E81A970B4E8C720A77D7D036B2224EEC07410623A1012F4987"),
            ("DEV-16000", "Documentation", 0, "DockWatch gateway commissioning guide",
                ["2359AB65C756AB1268D6AF2A6965FE7D20E4D2F94187A6394FCBDD785DC5DD02", "C5B58BE75258A8EF1A0402AEB99C619C9ED82480E3C1C630D1FB2872CB142E1C"],
                "A8DA6A91D909A21AD54FECB4CCEE4654E85FA70540238CC231B87869502BF0B9"),
            ("DEV-16001", "Documentation", 1, "Temperature probe calibration procedure",
                ["BE7115B6EC7A6837E343BC840254CCB2103972F56EAC1870DFF49043C2F0904F", "9AFF96FC059E5C0C6B68A747555BA0DADA38E3E1457E6CF9BDFB9BADEB92CDA6"],
                "17F637F89F39FDBE71C649ED2BD4051DEFBB1F1E708741C557AB88E4E561DCB2|6CEEBE1AE932D85BB546560B813544770D33E0C5B89981896CF34C3F4D203FC8"),
            ("DEV-16002", "Documentation", 2, "Pilot firmware rollout and recovery",
                ["9055040DB84DA59A4A7E56573B3712DFD434646C92339061145C1CA077894C9A", "A67C2F015E023F4191F1E2790FEB6163ACCD30116848CCB6010DBFDAB483C481"],
                "1D6359B5EC8B5607221FD010E94579D3FD400DC5930A72D0B51A9A9DD84DC328|6CEEBE1AE932D85BB546560B813544770D33E0C5B89981896CF34C3F4D203FC8|BD27FE4DEA1B0E02B5587BAB2E96C8E4DF52D6D5D810CA646FE7A94CB0A7BDDD"),
            ("DEV-16003", "Documentation", 3, "Dock label and device naming convention",
                ["AA846B5D05A62FCF518132F5142BECED5FABFC3DB836DCCFE30CF7347C3DE516", "787983F58C2E1F3B422A2FCB213A6BB21651F19C06F0D5E45490943B2ED1A5FD"],
                "A8F8FD3BB06E4019514BAE0D027641F4DDCF55C13B2105D735B24CCCC75BB90E|6CEEBE1AE932D85BB546560B813544770D33E0C5B89981896CF34C3F4D203FC8|BD27FE4DEA1B0E02B5587BAB2E96C8E4DF52D6D5D810CA646FE7A94CB0A7BDDD|582CB7A23E5FC5E81A970B4E8C720A77D7D036B2224EEC07410623A1012F4987"),
            ("DEV-16004", "Documentation", 4, "How to import a calibration lot into BenchLedger",
                ["9E6CFBCD51519069F746A927F96B8515F8F4D4443CA186EDA5EF1318ADB2851A", "F7630D62D36FE93CEB536959672295A7163D0A14964881476FD1D4AA4ABEE679"],
                "5E2246685DA2F8F6CEFF9A0D3C9F6D4C17EC5F02DBE5E1B3D92242CD3D79ABCA|6CEEBE1AE932D85BB546560B813544770D33E0C5B89981896CF34C3F4D203FC8|BD27FE4DEA1B0E02B5587BAB2E96C8E4DF52D6D5D810CA646FE7A94CB0A7BDDD|582CB7A23E5FC5E81A970B4E8C720A77D7D036B2224EEC07410623A1012F4987|1BD6FFD911E8A08B71258F6E7ECB9F7BF1AD0D44249CC208101EC88964001E52"),
            ("DEV-16005", "Documentation", 5, "How to replay a missed event batch in FrostRelay",
                ["4F7277EE49CE9D71B66894B3FF3C8911BE5DD72949280A376F9ED7CD1A536ADD", "A1B481AEEC5B859552B02320B5A2D3F0948A2DAF75922A25BEFDE8992A3886E0"],
                "F0E466946FCB6A8E57C00E20037DE5DC1814ECF36A3FE085337682A28AB5C8AF"),
            ("DEV-16006", "Documentation", 6, "How to build an acceptance run in BayTwin",
                ["B284BDE4B388340BE277FCAB0BAE913BB7FB53271A0F70549CAB2340A62302A6", "BCF4063379C6E017C620631CCBD4B152ED43B0AD8993443143BC9B1AD4EC4981"],
                "227FBDD90E7A6BD5CEBD0D1368DAF15B39CD225EF40135F36D839E05C46FE4E3|6CEEBE1AE932D85BB546560B813544770D33E0C5B89981896CF34C3F4D203FC8"),
            ("SD-53000", "Knowledge", 0, "What to do when a bay stops reporting",
                ["EFE90F54D7F75A23C1F00C4101C8E8C00AFF601853A8D2D819FE92EF30FFFCCC", "C9C213E491528379C233207DD703F1E022841D532F7321432C116CA85A95705C"],
                "F8D8640360468EDBDB23E93EBDA298A7B5257E62C3A0C4AA90DECFA4B8CE47B9"),
            ("SD-53001", "Knowledge", 1, "Night shift handover checklist",
                ["7C6B34642E9C4D5DA5C80963A7EC7A7E1F5C1C45340B0B5E0A883E877D68D61A", "23067713EFF326D1C188CAD5180D4BEC9B9FA1BB3B7C578D7BD963F00E5DCA09"],
                "900624BE00B30C3E0EA3631110C8958A8E9ED99B66C07818C566A62AA6E0485E|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8"),
            ("SD-53002", "Knowledge", 2, "How to request temporary partner access",
                ["585F13716762CF4BB21D8724DD156EEFEDDD0B04E1AD7DA6CC671201D35F4E8E", "C95EBB0EAB89AFC1D8CB1BBEC3EEB2F172374CC9F265ED73EFA5B0D028C6318A"],
                "7CDB0584EC89BFCEB79041F7FE3476ABBA4CCFB37F4D229778D7853D57265313|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8|4758EA53DCB925411EFFEC73CF467B9B7656D1407B9C4E3D0944D4359781538C"),
            ("SD-53003", "Knowledge", 3, "Check whether an alarm is a duplicate",
                ["EE7CFCF4A364331F98ACED7713EEAA2B2ED05358C093A22C909C2F8A57A859C1", "8A56B7895ED4B1B5A34DC96C95B16F7816F831A3C192F0ED93C7EE095527EBE9"],
                "036358D7FF149069AA207BDE7D214CFA8749328865F37A071D749F8F41BA3DC9|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8|4758EA53DCB925411EFFEC73CF467B9B7656D1407B9C4E3D0944D4359781538C|582CB7A23E5FC5E81A970B4E8C720A77D7D036B2224EEC07410623A1012F4987"),
            ("SD-53004", "Knowledge", 4, "How to hand over an open alert in ShiftSlate",
                ["98AE6D4900FFA9BC09ADA816AD39F35A78607D355A052E9D1EFB390558C17FCB", "6655F9F8785CD3DDFD28FC854D01F6B1F50C8ADEECAE5BAC41F8E9A46D40D023"],
                "05B09E6539752F90294B4E88025A2B68BDF120659906D26D6E2C18FDC604A638|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8|4758EA53DCB925411EFFEC73CF467B9B7656D1407B9C4E3D0944D4359781538C|582CB7A23E5FC5E81A970B4E8C720A77D7D036B2224EEC07410623A1012F4987|1BD6FFD911E8A08B71258F6E7ECB9F7BF1AD0D44249CC208101EC88964001E52"),
            ("SD-53005", "Knowledge", 5, "How to pair a replacement probe in DockWatch",
                ["C814544E7A6B41D4C33DBF4348AC635BD9B272E51FC3BAE2DEBDD82D5FB1D516", "BCF53C24ABF0A5939D43080E7A503954A5C5DF1AB3E95B94CA949941B973D2C9"],
                "4E68FD9EA96D509B352FDA6344D394582AECC89773811F9DE39608A718A31F95"),
            ("SD-53006", "Knowledge", 6, "How to reconcile a route exception in ChillRoute",
                ["9B6F2F30ADAE120B5E8822897BDF54BDBFF28BCE92E32E2C0A889774664516E5", "2B672E531E95641DA4FF2B812B3F67C5ACCAE14B08AADB12D06AFA4F7B32E343"],
                "79BA20A1DF9A1A1996627BB7B300FC6FE9A439CE2A198F78125620AE34B1FDF3|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8"),
            ("SD-50000", "Incident", 0, "Hamburg A03 dashboard stopped updating",
                ["E50F7B32310B17C2FC84BE6C42EE813BAD681BDAD19F3392EAA50CDA8EA52A8A"],
                "0258C9D0F39FE37182194B7C98E6957E6299EDFEDA70A383BEBAC5EF4A5F6784|2F8519C4610B5AA63AF9DC48E0BC08CE45718B2642C490DAEAF0BEA9B1172C0E|DC5FC1B757DCCA0CC2AC4EAF5B6F8DA454BD53B09A6AF0E67DBCD263A3643F75"),
            ("SD-51000", "Problem", 0, "Replay cursor resets during gateway reconnect",
                ["622F8F5F688322494EF865F5C67AB6826CAB2553CA4F0CED957BD96D5E381420"],
                "39232FFCF9A6EF229BD878D598EE8915DA3E284AF914B6F3C83602239B797B06"),
            ("DEV-15000", "Bug", 0, "Reconnect reopens an acknowledged temperature alarm",
                ["51694AA80136D9BC005CD3B94AD4F2A0EC068C321FAB75306340CEF522B4707B"],
                "5D3995751907E64B15C30899DFF9FB974D84FF2B1041C50597E70F9DAFBAD052"),
            ("SD-52000", "Change", 0, "Roll out DockWatch 2.8 to the Hamburg gateways",
                ["2A1820B7A6D7F6549D367BAABFA063AA889B7AD98AD03601B25B82984AD626B2"],
                "1EC84C276AF1CDF90D44C05D0F6462FA83700F85AED620E715C467E13791CF1C"),
            ("CMDB-5000", "Asset", 0, "DockWatch gateway DW-GW-HH-03",
                ["93A1F6250E8E7EF56B0508F77E514914B5203578C6E8BD6AAA3AA4AB16B267FB"],
                "30749D8E5B7B7D9A33BB716E23FF9058825F82568E1673E1823276AC86BB0BBF"),
            ("PM-37000", "Feature", 0, "Show unresolved alarms at shift handover",
                ["E5F873C6C13D510E5474FECDCCF881156A8C7AAB6A43CDDD7EEDFD87D002C06B"],
                "3E96F66A496CA6C27533DB77A53B0677C3D783349FA09E365E76EFDD414E6FA7"),
            ("PM-40000", "Requirement", 0, "Retain 15 minutes of readings during a link outage",
                ["15C4063AB473D5CF54A9B8D4FFC49A08CE6BB073927CB6E56D8B9530E5A5CE16"],
                "C3298F4203CE3E15A34AED591A35FB29F0CC55B5436C0569B4ADD3BA356843D4"),
            ("PROC-43000", "PurchaseOrder", 0, "Order 24 verified probes for the Rotterdam pilot",
                ["F4A03E117A68B11FC2D41827BE74FD1F8A8010DDD641F92737AA0C028F1437DA"],
                "E66DDBC92B10023A8EC2C229EBC85485A426D4E295906161B2D05C9AE2133BE2"),
            ("FIN-20000", "Invoice", 0, "Bracken Measurement invoice BM-6718",
                ["A5B538300834A5EC49C57284126884103EE24187351F23F289A924B4CDAD6818"],
                "C4661472C92DF1BD5861A85356B953ECDE945768F14B4491863E755A9253FEE2"),
            ("PROC-48000", "Delivery", 0, "Receive the first Rotterdam probe consignment",
                ["D847602626B0A4DF67292A3B056DE09279C8D6DB287C3F369F3F2EB3D6BF7184"],
                "38B251F52383BCC125F93FCC61D96492C0CA2CAD0A2DC6E2DD90B8C598552E60"),
            ("HR-27000", "Onboarding", 0, "Field onboarding for Samuel Mensah",
                ["15B3FC1471B7641FC4CAFF8FCC2BE52CDA4BAB1B1DC75F820D68FB4C31B3C04F"],
                "FF7EDA8375B3FF81226A755BC3194B1A19B065E5B449E2801B9A44CC4F08A5FC"),
            ("SD-54000", "ServiceRequest", 0, "Request a Rotterdam depot viewer pass for Samuel",
                ["FDA8C7FA8E46F57111DA8A21189D6AE21DCA91CC628F5783093E1194FDD3C25F"],
                "CE176F1191703AB978F4A07DD1EF270B48F5067C5A7A5C4FAED0FDEDD1DB6F7F"),
            ("ACME-3002", "CorporateDecision", 2, "Keep the depot exercise separate from the product catalogue",
                ["EB1452A6C8FE58BB693226F6166C24982EAA49B4665BAB1562D156D0E1E0CC1E"],
                "2037978238DC228276699315E29BDEE9A48F60AFE55B0D0F5D091C8E1804E415|A5CD898CDBE110DF297F232B6E0C83456E028622C7D420C22099B3932AE362B8|02740B102B79CC7CCEFA504DA4C9B1F310B7F575945BB6D92E6291A207E31ADE"),
            ("ACME-2000", "CorporateHandbook", 0, "ACME organisation chart",
                ["96F23A3F8BDF37B751C2A690BA8DCC3DF6A3037E4BC5EF7C9922EF898CD3DD12", "5ED2F59C95BBC125A50C0CBD276E209E4F135CF216802988128199BFBEE2D548", "B07A07FBE6A74AC1B32FE35B849D80AF421271FDB26FD3E711A53006DB02277D"],
                "0AFCE2BF286FD105C3BAE95535DA1FDBB8188ED9304330D3B2D259B4769C190F|90D89331A2C391D3E239A05ABF55EE5B2B3E364B4DDDFF25F8C7E4AE408A44F4"),
        ];

        /// <summary>
        /// Identifies the seeded catalogue entries that used the former pilot workstream name.
        /// </summary>
        private static readonly string[] EarlierCatalogueKeys =
        [
            "DEV-11000", "DEV-11004", "DEV-11008", "DEV-11012", "DEV-11016", "DEV-12000", "DEV-12004",
            "DEV-12008", "DEV-12012", "DEV-12016", "DEV-14000", "DEV-14004", "DEV-14008", "DEV-14012",
            "DEV-14016", "DEV-15004", "DEV-15008", "DEV-15012", "DEV-15016", "DEV-17000", "DEV-17004",
            "DEV-17008", "DEV-17012", "DEV-17016", "DEV-18000", "DEV-18004", "DEV-18008", "DEV-18012",
            "DEV-18016", "PM-37004", "PM-37008", "PM-37012", "PM-37016", "PM-38000", "PM-38004",
            "PM-38008", "PM-38012", "PM-38016", "PM-39000", "PM-39004", "PM-39008", "PM-39012",
            "PM-39016", "PM-40004", "PM-40008", "PM-40012", "PM-40016", "PM-41000", "PM-41004",
            "PM-41008", "PM-41012", "PM-41016", "PM-42000", "PM-42004", "PM-42008", "PM-42012",
            "PM-42016",
        ];

        /// <summary>
        /// Identifies the original expanded workspace introductions by workspace key and content.
        /// </summary>
        private static readonly Dictionary<string, string[]> EarlierPilotHomes = new()
        {
            ["ACME"] = ["44A6A872BF0074E0BF096CA0A103988A77D36AED0DFEEE8668D3B1D13908EB3A", "AF466535E8E8A679FF21FDE2418E5C938B38BE66E2CA87296626CA721AF9E265", "FE79654212986B475BBA2CFC760D4F03A0EC6F165DD7720E247D1ECFBF621AC1"],
            ["CMDB"] = ["3E07A01235EBF95C8B8152A92B0DDE7F202582F033FD98F6F41300D6C37E9316", "80643F0F92113F2953D3F056D53E1D191FACCED17740A64DDABCD2EABA2BA420"],
            ["DEV"] = ["E171C070853A9DDFDAF93E26CD95EF945C1F69D4DFF42D827FA9372B5377EC60", "A81C454F30C1CF9490D95BEAFA6EB91ACB06797DABE3555AFBDB04E1EC98EDEC"],
            ["FIN"] = ["81D895F85299735849497FF4BF806359E22E08F305477B95CFE156FC3B083D1A", "979FE1573CC42933C40B0305A631638815A80A7321CE6BDAA5B8F769C8C77E96"],
            ["PM"] = ["B630A15A8B2041BC682D21655FA9721E009910A2A5FA3C97D5D3A9969011A0E9", "8A2C99292731ACB0D5BE687260E674758A0CB81E8C27437BF574B7E702B6B4B3"],
            ["PROC"] = ["2935CFABE64800CECB9E75D63503542CA8DB1911022B56519C7B78249B8F92C5", "54CD64136E0DFF8FF8D06212BA3E001A45B8C9AE095B453CC26119E6C2DD3ACD"],
            ["SD"] = ["9F2A9BAC558B62845D902B4EF6C7F3344057572AD09514BE185B857295088540", "FDE835E5ACDF97B4D9EF807B639630FD603B91EAA7748AE3B99630795563AA6C"],
        };

        /// <summary>
        /// Identifies authored form values that are eligible for the showroom update.
        /// </summary>
        private static readonly (string Title, string Field, string Fingerprint)[] EarlierPilotFields =
        [
            ("Hamburg A03 dashboard stopped updating", "Depot", "681B96CAEB916B375CFE82746023058B27F95763C5C915A381A84705D6CF5548"),
            ("Hamburg A03 dashboard stopped updating", "ObservedSymptom", "003917E66052CBAEDE8D1B5E7993F93BFAB118E78AA9337C4505C8DC2F6006B1"),
            ("Hamburg A03 dashboard stopped updating", "RecoveryEvidence", "DCE0C5F0FA87B2C434DCDA083A89DB389E43EA108A74F153D18CCD8205B77711"),
            ("Reconnect reopens an acknowledged temperature alarm", "ReproductionSteps", "940933536DF023BD6888737F36B8002891DCCB0244335D78E7F9A9DF6FC3DB1F"),
            ("Reconnect reopens an acknowledged temperature alarm", "VerificationEvidence", "FDEF84AC7C447F9CA007A42378264A3DC9520867DCBD647C1399E6F5C98A54AB"),
            ("Roll out DockWatch 2.8 to the Hamburg gateways", "ImplementationPlan", "65DFC6CCFE637E05170E10D291B78BA03554E587DABC4FA1C5F7BAD62D6810D5"),
            ("Roll out DockWatch 2.8 to the Hamburg gateways", "RollbackPlan", "FBE9E01D8B5E23E432CD11BCEAACA40DB5EE438A4A52A217DD26CC2CEC354BB8"),
            ("DockWatch gateway DW-GW-HH-03", "SerialNumber", "9DF8C9B07EE8B68888E3E0196338AAF22E5FDEC79F89CCCFFDADE84E03368337"),
            ("DockWatch gateway DW-GW-HH-03", "Location", "3786901BEBD6DEFFCFE5793C42CA8785BECF4FF81351963B862197B4C823E455"),
            ("Order 24 verified probes for the Rotterdam pilot", "SupplierQuote", "A6EC90113071FDCB69B1BA529BC0F0BA277D9528EA4BEE4DA81D03AB3369BA29"),
            ("Order 24 verified probes for the Rotterdam pilot", "DeliveryInstructions", "6236EC8583145DCF05E1FD4AC2F4DDA0F65BE6B8D0127F5C1FDF8D0A5D9D5E41"),
            ("Bracken Measurement invoice BM-6718", "ReceiptReference", "D7CAE74CB61607DDCE58649AD999352B61B6EF162C1454F91E5B4C24DF66F982"),
            ("Bracken Measurement invoice BM-6718", "ReconciliationNotes", "4FA52FC2004818F013EE766F81C489F95F1C5700B586CB81B537E15978F2AE6F"),
            ("Field onboarding for Samuel Mensah", "SiteMentor", "FD96F9C89A4F6DC12B4A4B8BD43A17C6E85A9757D88AFE134F57C0C3D0216850"),
            ("Field onboarding for Samuel Mensah", "ReadinessCheck", "6EFB11CF4CF8EC0564183E39872F10CBBDBC25C662AA553F7304308A105EBB55"),
            ("Request a Rotterdam depot viewer pass for Samuel", "RequestedAccess", "22BD0F0CC66069D19E05A866596DC911094238FCFFB5427FF5220C0697DE4D9F"),
            ("Show unresolved alarms at shift handover", "PilotAudience", "EF1CD724A9011C9AAFCDC65AE01D391D50AD83DCD76B7C9A4C89213908B49231"),
            ("Show unresolved alarms at shift handover", "AcceptanceCriteria", "DFFE245140D5BE07D4CA3AC80F74B37C9A5146DD9F88578505B10E6E3604912D"),
            ("Retain 15 minutes of readings during a link outage", "AcceptanceCriteria", "83558F544259FE551CBBDFDA7AB58993647188106B43081F1CDBD6D461E2E52F"),
        ];

        /// <summary>
        /// Identifies the original pilot attachments in the shared fixture order.
        /// </summary>
        private static readonly (string Name, string Description, string Body)[] EarlierPilotAttachments =
        [
            ("hamburg-a03-timeline.txt", "Service desk timeline transcribed from the night shift log.", "3FEA092ED5B1B902541938089E0C2917812D6D058360F0749C411194F221758E"),
            ("probe-comparison-record.csv", "Three comparison points for probe BM-4025.", "AB6BE0988DA7AEAA65683A135A548EBDE01B5BBB843DF989E58574A0D9904E8E"),
            ("bracken-first-consignment.csv", "Received quantities and evidence status for the first Rotterdam delivery.", "80C685F5F3C1B2A23DBC8F4897CB5DC3E5AEC0ED63B8D3DD5DED23B937F607CC"),
        ];

        /// <summary>
        /// Identifies the original relation comments in the shared relation order.
        /// </summary>
        private static readonly string[] EarlierPilotRelationComments =
        [
            "Replayed readings caused duplicate notifications during the Hamburg interruption.",
            "Gateway transmitting readings from Hamburg bays A01 to A03.",
            "Manual checking procedure used while the bay was silent.",
            "Verification of the reconnect fix is required before authorizing the Hamburg rollout.",
            "The service desk publishes the shift notice after the change window is authorized.",
            "The release notes summarize the firmware change deployed in Hamburg.",
            "The commissioning guide describes the acceptance checks for the same gateways.",
            "The handover needs a complete record of measurements across a brief interruption.",
            "This regression demonstrates why the offline replay acceptance criterion is needed.",
            "First consignment of the Rotterdam probe order.",
            "The goods receipt remains incomplete until the last calibration certificate is received.",
            "Temporary viewer access for the Rotterdam site visit.",
        ];

        /// <summary>
        /// Rewrites untouched pilot records while retaining identifiers, drafts and manual edits.
        /// </summary>
        /// <param name="db">The database context containing an earlier demonstration catalogue.</param>
        private static void UpgradeSamplePilot(KleeneStarDbContext db)
        {
            RefreshPilotDirectory(db);
            var entries = EarlierSamplePilot.ToDictionary(entry => entry.Key);
            var seedKeys = entries.Keys.Concat(EarlierCatalogueKeys).ToArray();
            var workspaceIds = DemoWorkspaceIds;
            var updates = new Dictionary<SeedObject, (string Summary, string Description)>();
            var notes = new Dictionary<Guid, string[]>();

            foreach (var record in db.Objects.Include(record => record.Class).Include(record => record.Workspace)
                .Where(record => workspaceIds.Contains(record.WorkspaceId) && record.State == WorkspaceState.Active &&
                    seedKeys.Contains(record.Key)).ToList())
            {
                if (!entries.TryGetValue(record.Key, out var entry))
                {
                    if (TryUpdateCatalogueRecord(record, out var current))
                    {
                        updates.Add(record, current);
                        notes.Add(record.Id, BuildSeedThread(record).Select(note => PilotFingerprint(SeedContentKey(note.Body))).ToArray());
                    }

                    continue;
                }

                if (record.Summary != entry.Title || record.Class.Name != entry.Class || record.Description is null ||
                    !entry.Descriptions.Contains(PilotFingerprint(record.Description)))
                {
                    continue;
                }

                var story = Scenarios[entry.Class][entry.Position];
                updates.Add(record, (story.Title, SeedProse(story.Lead, story.Detail, story, record.Kind == ObjectKind.Document, null)));
                notes.Add(record.Id, entry.Notes.Split('|'));
            }

            var homeKeys = EarlierPilotHomes.Keys.ToArray();
            var homeIds = db.Workspaces.AsNoTracking().Where(workspace => homeKeys.Contains(workspace.Key) &&
                workspaceIds.Contains(workspace.Id) && workspace.HomeId.HasValue)
                .ToDictionary(workspace => workspace.HomeId.Value, workspace => workspace);
            var ids = homeIds.Keys.ToArray();
            foreach (var home in db.Objects.Where(home => ids.Contains(home.Id) && home.State == WorkspaceState.Active).ToList())
            {
                var workspace = homeIds[home.Id];
                if (home.Description is null || !EarlierPilotHomes[workspace.Key].Contains(PilotFingerprint(home.Description)))
                {
                    continue;
                }

                var template = WorkspaceHomes.Single(candidate => Guid.Parse(candidate.WorkspaceId) == workspace.Id);
                updates.Add(home, (home.Summary, SeedDocument(ExpandedWorkspaceHome(template.Body, template.PageIcon))));
            }

            if (updates.Count == 0)
            {
                return;
            }

            var fields = PilotFieldUpdates(db, updates);
            var applied = ApplySeedContentUpdates(db, updates, fields).Where(record => notes.ContainsKey(record.Id)).ToList();
            UpdatePilotNotes(db, applied, notes);
            UpdatePilotAttachments(db, applied);
            UpdatePilotRelations(db, applied);
        }

        /// <summary>
        /// Recognises an unchanged catalogue ticket from the former DockWatch workstream.
        /// </summary>
        /// <param name="record">The seeded ticket with its class and workspace loaded.</param>
        /// <param name="replacement">The current catalogue title and description when the old text matches.</param>
        /// <returns>Whether the ticket still has the original catalogue text.</returns>
        private static bool TryUpdateCatalogueRecord(SeedObject record, out (string Summary, string Description) replacement)
        {
            const string earlierScope = "DockWatch platform";
            const string currentScope = "ParadeDesk rehearsal board";
            replacement = default;
            if (!record.Summary.EndsWith(earlierScope, StringComparison.Ordinal) ||
                !int.TryParse(record.Key[(record.Key.LastIndexOf('-') + 1)..], out var number))
            {
                return false;
            }

            var index = number % 1000;
            var (summary, lead) = GetCatalogueContent(record.Class.Name, record.Workspace.Key, index);
            var description = SeedProse(lead, CatalogueNextStep(record.Workspace.Key, index), null, false,
                CatalogueBackground(record.Class, index));
            if (record.Summary != summary.Replace(currentScope, earlierScope, StringComparison.Ordinal) ||
                record.Description != description.Replace(currentScope, earlierScope, StringComparison.Ordinal))
            {
                return false;
            }

            replacement = (summary, description);
            return true;
        }

        /// <summary>
        /// Updates the original showroom-related workspace and tenant directory entries.
        /// </summary>
        /// <param name="db">The database context containing the pilot directory.</param>
        private static void RefreshPilotDirectory(KleeneStarDbContext db)
        {
            var workspaces = new Dictionary<string, (string Earlier, string Current)>
            {
                ["CMDB"] = ("Field Operations tracks depot gateways, calibrated probes and the dependencies behind ACME’s DockWatch monitoring service.",
                    "Field Operations tracks display samples, showroom tablets and replacement parts for the ACME sample programme."),
                ["DEV"] = ("Platform & Firmware builds DockWatch. Keep firmware regressions, acceptance evidence and release notes together.",
                    "Platform & Firmware builds ParadeDesk. Keep rehearsal defects, acceptance evidence and release notes together."),
                ["PROC"] = ("Finance & Procurement tracks probe orders from quote through goods receipt and invoice matching.",
                    "Finance & Procurement tracks sample orders from quote through receiving and invoice matching."),
                ["SD"] = ("Customer Support logs DockWatch incidents, coordinates field visits and publishes updates for depot shifts.",
                    "Customer Support logs ParadeDesk incidents, coordinates showroom visits and publishes updates for sample hosts.")
            };
            var keys = workspaces.Keys.ToArray();
            var workspaceIds = DemoWorkspaceIds;
            foreach (var workspace in db.Workspaces.Where(workspace => workspaceIds.Contains(workspace.Id) && keys.Contains(workspace.Key)))
            {
                var (earlier, current) = workspaces[workspace.Key];
                if (workspace.Description == earlier)
                {
                    workspace.Description = current;
                }
            }

            var tenants = new Dictionary<Guid, (string Earlier, string Current)>
            {
                [Guid.Parse("A1B2C3D4-E5F6-7890-ABCD-EF1234567890")] = ("Operates the Hamburg cold store where ACME is piloting DockWatch.",
                    "Hosts the Hamburg Window Parade reception trial."),
                [Guid.Parse("B2C3D4E5-F6A7-8901-BCDE-F12345678901")] = ("Runs the Rotterdam cross-dock and validates the Dutch shift handover.",
                    "Hosts Pocket Weather sample reviews in Rotterdam.")
            };
            var tenantIds = tenants.Keys.ToArray();
            foreach (var tenant in db.Tenants.Where(tenant => tenantIds.Contains(tenant.Id)))
            {
                var (earlier, current) = tenants[tenant.Id];
                if (tenant.Description == earlier)
                {
                    tenant.Description = current;
                }
            }

            var earlierBios = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["mara.voss"] = "Runs the DockWatch pilot and turns depot feedback into release criteria.",
                ["ravi.mehta"] = "Owns the gateway firmware and signs off on telemetry replay after connectivity tests.",
                ["lina.park"] = "Maintains the calibration bench and reviews the evidence pack for every pilot lot.",
                ["leo.moretti"] = "Plans dock installations and covers the overnight handover with the service desk.",
                ["nadine.okafor"] = "Coordinates employee onboarding, site access and depot safety training.",
                ["freya.adler"] = "Reviews ingestion lag and owns the rollout dashboard.",
                ["samuel.mensah"] = "Installs door sensors and maintains the field spare kits.",
                ["anika.singh"] = "Observes shift handovers and tests incident language with dispatchers.",
                ["tobias.kraemer"] = "Maintains the gateway bench fixtures and the reconnect test suite.",
                ["jun.tanaka"] = "Records reference readings and releases verified replacement probes.",
                ["karim.haddad"] = "Agrees safe installation windows with shift supervisors and assigns site escorts.",
                ["imani.brooks"] = "Maintains the depot induction and schedules supervised callouts.",
                ["declan.byrne"] = "Builds telemetry fixtures for reconnect, deduplication and time-zone tests.",
                ["willem.smit"] = "Negotiates probe lead times and coordinates split deliveries with suppliers.",
                ["mei.chen"] = "Reviews calibration traceability and measures false alarm rates during pilots.",
                ["mateo.vega"] = "Maintains the overnight incident queue and coordinates field escalations.",
                ["ingrid.falk"] = "Reviews onboarding completion and plans depot coverage with team leads.",
                ["dev.kapoor"] = "Coordinates customer sign-off after the first monitored shifts at each depot.",
            };
            var profiles = GetCompanyProfiles().Where(profile => earlierBios.ContainsKey(profile.Handle))
                .ToDictionary(profile => profile.Id);
            var profileIds = profiles.Keys.ToArray();
            foreach (var identity in db.Identities.Where(identity => profileIds.Contains(identity.Id)))
            {
                var profile = profiles[identity.Id];
                if (identity.Bio == earlierBios[profile.Handle])
                {
                    identity.Bio = profile.Bio;
                }
            }

            var earlierTeams = new Dictionary<Guid, string>
            {
                [PlatformTeamId] = "Maintains the sensor firmware, gateway fleet and event pipeline.",
                [FieldTeamId] = "Installs and maintains cold-chain monitoring equipment at customer sites.",
                [QualityTeamId] = "Qualifies reference probes, reviews measurement evidence and releases stock.",
            };
            var teamIds = earlierTeams.Keys.ToArray();
            foreach (var group in db.Groups.Where(group => teamIds.Contains(group.Id)))
            {
                if (group.Description == earlierTeams[group.Id])
                {
                    group.Description = CompanyTeams.Single(team => team.Id == group.Id).Description;
                }
            }
        }

        /// <summary>
        /// Finds authored form values that still match the original pilot record.
        /// </summary>
        /// <param name="db">The database context containing form field values.</param>
        /// <param name="updates">The pilot records and their replacement summaries.</param>
        /// <returns>The new values keyed by value identifier.</returns>
        private static Dictionary<Guid, string> PilotFieldUpdates(KleeneStarDbContext db,
            Dictionary<SeedObject, (string Summary, string Description)> updates)
        {
            var records = updates.ToDictionary(update => update.Key.Id);
            var ids = records.Keys.ToArray();
            var fields = EarlierPilotFields.ToLookup(field => (field.Title, field.Field));
            var changes = new Dictionary<Guid, string>();

            foreach (var value in db.Values.Where(value => ids.Contains(value.ObjectId)).Include(value => value.Field).ToList())
            {
                var update = records[value.ObjectId];
                var next = ScenarioFieldValue(update.Value.Summary, value.Field.Name);
                if (next is not null && value.Data is not null && fields[(update.Key.Summary, value.Field.Name)]
                    .Any(field => field.Fingerprint == PilotFingerprint(value.Data)))
                {
                    changes.Add(value.Id, next);
                }
            }

            return changes;
        }

        /// <summary>
        /// Replaces the original fixture notes while preserving replies and later edits.
        /// </summary>
        /// <param name="db">The database context containing the discussion threads.</param>
        /// <param name="records">The pilot records that received the content update.</param>
        /// <param name="notes">The original discussion fingerprints in chronological order.</param>
        private static void UpdatePilotNotes(KleeneStarDbContext db, List<SeedObject> records, Dictionary<Guid, string[]> notes)
        {
            var ids = records.Select(record => record.Id).ToArray();
            var comments = db.Comments.Where(comment => ids.Contains(comment.ObjectId) && comment.State == CommentState.Active)
                .Include(comment => comment.Author).ToLookup(comment => comment.ObjectId);

            foreach (var record in records)
            {
                var replacements = notes[record.Id].Zip(BuildSeedThread(record)).ToLookup(pair => pair.First, pair => pair.Second);
                foreach (var comment in comments[record.Id])
                {
                    var current = replacements[PilotFingerprint(comment.Content)]
                        .Concat(replacements[PilotFingerprint(SeedContentKey(comment.Content))])
                        .FirstOrDefault(candidate => candidate.Author == comment.Author.UserName);
                    if (current is not null)
                    {
                        comment.Content = current.Body;
                    }
                }
            }
        }

        /// <summary>
        /// Updates existing seed attachments whose file contents and annotations match the original.
        /// </summary>
        /// <param name="db">The database context containing the attachments.</param>
        /// <param name="records">The pilot records that received the content update.</param>
        private static void UpdatePilotAttachments(KleeneStarDbContext db, List<SeedObject> records)
        {
            var byId = records.ToDictionary(record => record.Id);
            var ids = byId.Keys.ToArray();
            var replacements = EarlierPilotAttachments.Zip(SamplePilotAttachments)
                .ToDictionary(pair => (pair.Second.Title, pair.First.Name));
            foreach (var attachment in db.Attachments.Where(attachment => ids.Contains(attachment.ObjectId) &&
                attachment.State == AttachmentState.Active && attachment.Version == 1).ToList())
            {
                var record = byId[attachment.ObjectId];
                if (!replacements.TryGetValue((record.Summary, attachment.FileName), out var replacement) ||
                    attachment.UploaderId != replacement.Second.Author || attachment.Description != replacement.First.Description ||
                    attachment.Content is null || Convert.ToHexString(SHA256.HashData(attachment.Content)) != replacement.First.Body)
                {
                    continue;
                }

                var next = replacement.Second;
                attachment.FileName = next.Name;
                attachment.StoragePath = $"attachments/{record.Key}/{attachment.Id}/{next.Name}";
                attachment.Content = Encoding.UTF8.GetBytes(next.Body);
                attachment.Size = attachment.Content.LongLength;
                attachment.Description = next.Description;
                attachment.Updated = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Refreshes unchanged relation descriptions for connected original pilot records.
        /// </summary>
        /// <param name="db">The database context containing object relations.</param>
        /// <param name="records">The pilot records that received the content update.</param>
        private static void UpdatePilotRelations(KleeneStarDbContext db, List<SeedObject> records)
        {
            var byKey = records.ToDictionary(record => record.Key);
            var seedKeys = EarlierSamplePilot.Where(entry => entry.Position == 0)
                .ToDictionary(entry => entry.Class, entry => entry.Key);
            var ids = records.Select(record => record.Id).ToArray();
            var replacements = new Dictionary<(Guid Source, Guid Target, string Type, string Comment), string>();
            foreach (var (earlier, current) in EarlierPilotRelationComments.Zip(PilotRelations))
            {
                if (byKey.TryGetValue(seedKeys[current.SourceClass], out var source) &&
                    byKey.TryGetValue(seedKeys[current.TargetClass], out var target))
                {
                    replacements.Add((source.Id, target.Id, current.Type, earlier), current.Rationale);
                }
            }

            foreach (var relation in db.ObjectRelations.Where(relation => ids.Contains(relation.SourceObjectId) &&
                relation.Status == RelationStatus.Active && relation.TargetObjectId.HasValue).ToList())
            {
                if (replacements.TryGetValue((relation.SourceObjectId, relation.TargetObjectId.Value, relation.TypeKey, relation.Comment), out var comment))
                {
                    relation.Comment = comment;
                }
            }
        }

        /// <summary>
        /// Computes the content fingerprint used to distinguish the original fixture from an edit.
        /// </summary>
        /// <param name="text">The stored fixture text.</param>
        /// <returns>The uppercase SHA-256 digest of its UTF-8 bytes.</returns>
        private static string PilotFingerprint(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
}
