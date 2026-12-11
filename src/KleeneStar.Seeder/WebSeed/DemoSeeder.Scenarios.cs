using KleeneStar.Model.Entities;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Defines the ACME DockWatch pilot and the records that tell its story across workspaces.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Holds editorial content and optionally a photograph for a seeded record.
        /// </summary>
        /// <param name="Title">The record title.</param>
        /// <param name="Lead">The opening paragraph.</param>
        /// <param name="Detail">The following section or paragraph.</param>
        /// <param name="Image">The file stem of the bundled photograph.</param>
        /// <param name="Alt">The alternative text for the photograph.</param>
        /// <param name="Verification">The expected result and troubleshooting advice for a guide.</param>
        private sealed record Scenario(string Title, string Lead, string Detail, string Image = null, string Alt = null, string Verification = null);

        /// <summary>
        /// Provides related episodes of the DockWatch pilot, sorted within each class.
        /// </summary>
        private static readonly Dictionary<string, Scenario[]> Scenarios = new(StringComparer.Ordinal)
        {
            ["ProductNews"] =
            [
                new("Meet Cloud Anchor, a tiny cloud with a very official tether",
                    "Dr. Vesper Null invited the launch team to tie a soft plum ribbon around a tiny ceramic cloud. Cloud Anchor stands on a satin-finished plinth and anchors exactly one thing: the cloud that already sits on it.",
                    "The cloud has softly rounded cheeks and the ribbon comes pre-tied in a bow. Place it beside a monitor, give the little cloud a gentle turn and enjoy knowing that it will stay exactly where it was going to stay anyway.",
                    "cloud-anchor", "A tiny ivory ceramic cloud tethered to its plum pedestal by a soft ribbon."),
                new("Nap Nook opens for one very tired paperclip",
                    "Nap Nook is a miniature velvet chaise longue made for a single paperclip. Vesper set one near the reception tea tray so visitors could give their paperclip a break while they waited.",
                    "The cushion is shaped around a standard silver clip. Set the clip down on its side and admire the neatly upholstered armrest. Leaving a stack of papers nearby gives it something to think about during the nap.",
                    "nap-nook", "A miniature velvet chaise longue with a single silver paperclip reclining on it."),
                new("Button Bloom puts one petal on the agenda",
                    "Button Bloom is a little ceramic flowerpot with a brass button and a soft fabric daisy. Press once and one petal opens, takes a moment in the light and folds itself back.",
                    "The pot has a smooth sage glaze and a felt underside for quiet displays. Put it where the team takes tea and let each visitor try their own tiny bloom. It needs no soil, water or attention after its performance.",
                    "button-bloom", "A small sage-green ceramic pot with one fabric daisy and a brass button."),
                new("Moon Mail sends a tiny blank card straight back to you",
                    "Moon Mail is a miniature midnight-blue letterbox with a crescent flag. Slip in the supplied blank card, raise the flag, and the card lifts politely back out of the same slot.",
                    "Nothing is written, stamped or delivered. The little mailbox is there for the ritual of sending something and the small surprise of finding it still with you. Its inner tray is just deep enough to hold the one card.",
                    "moon-mail", "A rounded midnight-blue tabletop mailbox with a crescent flag and one blank card."),
                new("Puddle Patrol, the tiny robot watchdog for an empty coaster",
                    "Dr. Vesper Null has appointed a palm-sized robot dachshund to protect an empty coaster. Puddle Patrol has floppy ears, two amber eyes and the confidence of an entire reception team.",
                    "Press the paw button and it does one proud wag. Its patrol finishes exactly where it starts. There are no cameras, microphones, alerts or security features. A plush felt coaster is included so the puppy has a place to pose when its important work is done.",
                    "puddle-patrol", "A tiny robot dachshund standing proudly beside a small felt coaster.")
            ],
            ["CorporateHandbook"] =
            [
                new("ACME organisation chart",
                    "Dr. Vesper Null leads ACME from the Executive Office. The six department leads below review company decisions together and keep responsibility for their own teams.",
                    "HR is led by Ingrid Falk and owns hiring, pay reviews, leave and improvements. SD is led by Owen van Dijk and owns staff support and depot rehearsal incidents. DEV is led by Ravi Mehta and owns prototypes and the internal test lab." +
                    "\nFIN is led by Henk Bakker and owns budgets and approvals. PROD is led by Mara Voss and owns product design and launches in the Product Management workspace. PROC is led by Willem Smit and owns suppliers, sourcing and receiving.",
                    "acme-organisation.svg", "Comic portraits of Dr. Vesper Null and the six department leads: HR Ingrid Falk, SD Owen van Dijk, DEV Ravi Mehta, FIN Henk Bakker, PROD Mara Voss and PROC Willem Smit.",
                    "When an issue affects more than one department, name a lead to make the decision and add the other leads as reviewers. Use the ACME workspace for the company record and the relevant department workspace for operational work."),
                new("The ACME standard for delightful desk objects",
                    "ACME makes playful physical desk objects inspired by the look and rituals of KleeneStar. A queue becomes a ticket carousel, an approval becomes a star on a saucer and a dashboard becomes a sculpture.",
                    "Show exactly what the sample does at the review. Put a plain-language description beside the polished marketing copy so nobody mistakes an ornamental feature for an operational one. Test the finish and packaging in the same way as other consumer desk objects.",
                    Verification: "Before a launch, the reviewer should be able to explain what comes in the box and why the product made them smile, in one sentence each."),
                new("How to submit a decision to the Executive Office",
                    "Use a Corporate Decision record for a change that needs agreement across ACME. The Executive Office sorts requests by which team is affected and whether a reversible trial is possible.",
                    "Write the requested decision in the summary, then list a proposed owner, reviewers and how a trial will be judged. Give a clear decision date and identify anything already agreed. If the request involves personnel, link only the public decision and keep the individual details in HR.",
                    Verification: "The decision record has one owner and its reviewers know which question they must answer. Share the final outcome in ACME only once the decision is recorded.")
            ],
            ["CorporateDecision"] =
            [
                new("Approve the Cloud Anchor display at reception",
                    "Product Delivery proposes a low plinth in the reception area for one Cloud Anchor and a tiny velvet rope. Visitors should be able to look at the display without moving their coffee.",
                    "Facilities can simulate the display with a spare tray for two days. Ask the reception rota to note how many people try to sign in on the plinth. Remove it if it obstructs the normal queue."),
                new("Agree the Button Bloom demonstration at reception",
                    "Button Bloom makes a small, cheerful introduction to the desk collection. The proposed rule is to offer each guest one press and leave the fabric petal free to close before the next turn.",
                    "Service Desk will write a one-line sign. Product Delivery will review it with reception at the end of the week and decide whether the sample belongs back in the display case."),
                new("Approve the two-city sample review",
                    "Hamburg will host Window Parade and Rotterdam will review Pocket Weather. ParadeDesk is the staff scrapbook for rehearsals and the public catalogue describes what comes in each box.",
                    "Ask Mara to review one session at each location. Product Delivery will approve the photographs and label each spare as included or optional before publishing the sample results.")
            ],
            ["Hiring"] =
            [
                new("Hire a packaging illustrator for the desk collection",
                    "Product Delivery requests one illustrator to prepare line art and assemble the instruction cards for the autumn desk collection.",
                    "Confirm the approved headcount and portfolio rubric. HR will record the offer decision with the hiring lead and hand the accepted start date to onboarding."),
                new("Approve the second service desk shift coordinator",
                    "The late rota currently depends on one coordinator. Service Desk has requested a second role to keep coverage predictable during release weeks.",
                    "Review the role profile and the budget code with Finance. Schedule interviews after the hiring panel has agreed how to assess handover decisions.")
            ],
            ["SalaryReview"] =
            [
                new("Review Samuel Mensah’s progression to field technician II",
                    "The line manager submitted a re-leveling request after Samuel completed the supervised installation, bench handover and escalation checks for the depot lab.",
                    "People Operations will check role evidence against the internal band, record the proposed effective date, and ask Finance to approve the increase before payroll receives the instruction."),
                new("Review Elif Demir’s annual salary adjustment",
                    "The annual review records Elif’s expanded responsibility for both product instructions and partner release notes.",
                    "Compare the proposed percentage against the current band and confirm it with the budget owner. Keep the decision visible to HR and the approver only until written notice is ready.")
            ],
            ["SickLeave"] =
            [
                new("Record a two-day sick leave notification for Freya",
                    "Freya notified the team lead before the morning rota began. The Service Desk already knows that the scheduled intake shift needs cover.",
                    "Record the reported dates and ask the team lead to confirm a deputy. Review the return date on the next working day. The record carries no diagnosis or supporting medical details."),
                new("Confirm the expected return for Jun’s sick leave",
                    "Jun’s calibration shift was reassigned to Mei. People Operations needs to close the absence entry after Jun confirms the date of return.",
                    "Keep only the notified period and work coverage in this record. Return the calibration queue to the normal rota after the line manager confirms the handover.")
            ],
            ["LeaveRequest"] =
            [
                new("Approve Ravi’s vacation request for the lab handover week",
                    "Ravi requested three days of annual leave. Freya is available to cover release review, provided the bench diary is updated before he leaves.",
                    "Check accrued leave, confirm the deputy and record the coverage agreement before confirming the days in the team calendar."),
                new("Check cover for Anika’s end-of-month vacation",
                    "Anika requested leave for the last two working days of the month. Mara will cover the product review if the research notes are collated the week before.",
                    "Verify there is enough leave balance and agree the handover deadline with Product Delivery. Publish only the time away and cover contact in the team schedule.")
            ],
            ["Improvement"] =
            [
                new("Trial a single checklist for employee equipment returns",
                    "People Operations and Service Desk currently record returned laptops, lab passes and spare kits on separate lists. The proposal consolidates the return check on a single page.",
                    "Trial the checklist with two scheduled returns. Compare the number of items chased after handover and ask the field team whether anything is harder to find before adopting the change."),
                new("Make right and left Button Bloom sample trays easy to tell apart",
                    "Assembly staff suggested using tactile tray markers. The two outer trays look alike under the display lights, which slows packing at the end of the day.",
                    "Test one raised dot on the left tray and two on the right. Try it on ten packing cycles and record mix-ups and staff feedback before adding the marks to the production guide."),
                new("Reduce the number of sign-offs on the tea cupboard labels",
                    "The improvement team found four review steps for changing a label in the break room. The labels describe tea flavours and do not require a multi-department decision.",
                    "Pilot a single owner and one peer check for the next label change. Keep the same readability standard and compare elapsed time with the previous label order.")
            ],
            ["Release"] =
            [
                new("Window Parade 1.4 keeps one lap in the scrapbook",
                    "Window Parade carries a plum felt pennant around an oval track beneath a glass dome. The updated ParadeDesk rehearsal board keeps a single entry when a host reconnects after recording a lap.",
                    "Hamburg tested the fix at three desks. Rotterdam will take the same build after its sample review on Thursday.",
                    "window-parade",
                    "A tiny mint locomotive and plum pennant on an oval track under a glass dome."),
                new("Pocket Weather gets its first collectable swatch",
                    "Pocket Weather is a sleepy felt cloud in a clear tabletop case. A brass button lets one felt raindrop fall onto a cushion inside the case, where it stays until a host resets the display.",
                    "The Rotterdam studio approved pale blue felt and a brass finish. The swatch card in each box lists the fabric and shows how to lift the drop back into place.",
                    "pocket-weather",
                    "A felt cloud and a single blue raindrop inside a clear display case."),
                new("A ParadeDesk export for a whole rehearsal",
                    "Hosts can now export finished laps, pending resets and the person who recorded each entry. The export keeps the studio's local time for the rehearsal diary.",
                    "Export after the host closes the session. Laps started on paper during a temporary link loss are entered once under the original time.",
                    "window-parade",
                    "The little locomotive used in ParadeDesk rehearsals."),
                new("One gentle drop at the Rotterdam sample review",
                    "Six guests tried Pocket Weather at the studio. Most pressed the brass button and then waited for the little felt drop to land on its cushion.",
                    "The next sample review will try a larger print reset card. The mechanism and the blue felt swatch stay the same.",
                    "pocket-weather",
                    "The blue felt swatch and brass button of Pocket Weather.")
            ],
            ["Announcement"] =
            [
                new("Hamburg opens the Window Parade sample table",
                    "Reception is staging Window Parade at desks A01 to A06. Visitors can start one lap with the brass lever and watch a tiny flag travel the oval with no destination.",
                    "Write a lap on the paper rehearsal sheet if ParadeDesk is unavailable. The table host will check the log at the end of the session.",
                    "window-parade",
                    "The Window Parade sample prepared for a reception demonstration."),
                new("Rotterdam tries Pocket Weather in the sample studio",
                    "The west table now has Pocket Weather in pale blue. Five guests can take turns releasing its one felt raindrop into the case.",
                    "The host resets the display between turns. Use the same light at the photography table so reviewers can compare the approved felt swatch with the new batch.",
                    "pocket-weather",
                    "The Pocket Weather demonstration sample."),
                new("The Pocket Weather replacement drops have a new shelf",
                    "Approved felt drops now sit in individual sleeves on the sample shelf. Each sleeve carries a lot number and a colour card.",
                    "Record the old and new sleeve numbers when swapping a drop. Leave any unmatched shade in the review tray instead of returning it to available spares.",
                    "pocket-weather",
                    "A Pocket Weather case with the approved blue felt drop."),
                new("Window Parade sample A03 is back at reception",
                    "The A03 locomotive was moved clear of the edge of the sample table. Its oval still begins and ends beside the same brass station post.",
                    "Reception will check that visitors can see the plum flag from the queue. The original demonstration script and the one-lap stop remain in place.",
                    "window-parade",
                    "Window Parade with a clear view of the flag and station post.")
            ],
            ["Documentation"] =
            [
                new("Set up a Window Parade demonstration",
                    "Start at the Hamburg reception table with the approved oval track and a sample number. Only the host needs access to ParadeDesk.",
                    "Enter the sample and table label, start one lap and compare the resulting entry with the paper sheet. Stop the locomotive at the brass post before clearing the table.",
                    "window-parade",
                    "The Window Parade display with its own station post."),
                new("Inspect a Pocket Weather felt drop",
                    "Use the Rotterdam sample studio and the approved blue swatch. Check how the felt drop looks under the same lamp as the display sample.",
                    "Record the lot and shade, let one drop fall inside the closed case and check its seam. Hold any drop with a loose thread for Quality.",
                    "pocket-weather",
                    "A single felt drop inside the Pocket Weather display."),
                new("Stage and recover a ParadeDesk release",
                    "Use the six Hamburg display tables as the first release group. Keep the approved previous build and a paper lap sheet at each table.",
                    "Update A03 first and compare the lap count against the paper sheet. If the board lists a lap twice, restore the previous build and let the host finish their session on paper."),
                new("Name display tables and track samples",
                    "Use the label visible at the front of the table. Hamburg uses A01 through A06 and Rotterdam uses West and Photo.",
                    "Keep the sample serial when moving a product and record the time and both locations. Have the receiving host confirm the new label before changing the board."),
                new("Import a felt drop lot into BenchLedger",
                    "BenchLedger holds the supplier lot, sleeve numbers and felt swatch results. Gather the delivery note and the supplier's shade list before opening a receipt.",
                    "1. Open Lots and import the CSV with Sleeve, Lot and Shade." +
                    "\n2. Compare the sleeve labels against the preview and move any sleeve with a missing shade card to the review tray." +
                    "\n3. Ask Quality to sign the lot, then release the remaining sleeves.",
                    "pocket-weather",
                    "A sample of the finished shade in its display case.",
                    Verification: "Received equals released plus held, and the held sleeve is absent from the sample picking list."),
                new("Restore a missing lap entry in ParadeDesk",
                    "Ask the host for the paper lap sheet before recovering an incomplete rehearsal. Confirm the sample serial and session in the board.",
                    "1. Open session history and locate the first missing timestamp." +
                    "\n2. Preview just the missing range, leave Skip existing laps selected and apply the recovery once." +
                    "\n3. Attach the receipt and compare the updated count with the host's sheet.",
                    Verification: "The restored entry has its original timestamp and matches one line of the paper record."),
                new("Run a duplicate-lap acceptance test in BayTwin",
                    "BayTwin simulates the Hamburg display tables so engineers can test ParadeDesk without interrupting the showroom.",
                    "1. Duplicate the Hamburg Three Tables fixture and note the candidate build." +
                    "\n2. Record one completed lap at A03. Pause the simulated link and then restore it." +
                    "\n3. Export the session and compare it with the original fixture run.",
                    Verification: "Exactly one completed lap appears with the original timestamp and sample number.")
            ],
            ["Knowledge"] =
            [
                new("What to do when a Window Parade lap is missing",
                    "Confirm whether the locomotive finished and whether the brass flag returned to the starting post. Write the sample number and the finish time on the host's paper sheet.",
                    "Ask whether another table is affected. Keep the ticket open until the host sees the original lap exactly once in the rehearsal board.",
                    "window-parade",
                    "The locomotive returns to the same point after one lap."),
                new("Hand over a showroom session",
                    "Read the pending reset list with the incoming host. Set the Window Parade flag at the start and check that Pocket Weather has one drop in its holder.",
                    "Give the next host the paper sheet and any outstanding ticket reference. Confirm who will finish each rehearsal and when."),
                new("Request temporary access to the sample studio",
                    "Ask the studio coordinator to record the guest's role, sample table and visit dates. A showroom viewer can read the sample board during a supervised visit.",
                    "Support confirms the expiry to the request owner. Check the agreed board opens before the session and remove the temporary grant at the end of the visit."),
                new("Check whether a ParadeDesk lap is duplicated",
                    "Compare the session, sample number and original finish time. A retry can add a second entry even when the locomotive went round only once.",
                    "Keep the first entry as evidence and link the retry to the support case. If the paper sheet records two turns, keep both entries."),
                new("Hand over a pending reset in ShiftSlate",
                    "Open the showroom board and filter to Pending resets. Read the label and sample number with the incoming host before assigning work.",
                    "1. Choose Hand over and record the current sample position." +
                    "\n2. Set the next demonstration time and identify the incoming host." +
                    "\n3. Leave the existing owner assigned until the new host acknowledges.",
                    Verification: "After acknowledgement, the existing reset remains pending with the new host and the agreed demonstration time."),
                new("Replace the felt drop in Pocket Weather",
                    "Bring a spare from the approved lot and write the case serial and old sleeve number on the bench sheet.",
                    "1. Open the case at the sample bench and fit the new drop onto the holder." +
                    "\n2. Reset the brass button and run one demonstration." +
                    "\n3. Put the old piece in its marked sleeve and enter the new sleeve number beside the date.",
                    "pocket-weather",
                    "The blue felt drop held inside a Pocket Weather demonstration case.",
                    Verification: "The drop lands on the cushion and the case history lists both sleeve numbers."),
                new("Reconcile a sample transfer in StudioRoute",
                    "Use StudioRoute to trace sample cases between the Hamburg showroom and the Rotterdam studio. Locate the planned transfer before recording a late arrival.",
                    "1. Record the actual handover time with its local offset." +
                    "\n2. Attach the receiver's note and the case label." +
                    "\n3. If a case is missing or damaged, leave it in Evidence pending until the receiving lead decides whether to hold it.",
                    Verification: "The transfer shows the planned arrival, actual handover time and the named reviewer together.")
            ],
            ["Incident"] =
            [
                new("Hamburg A03 Window Parade lap missing from ParadeDesk",
                    "At 14:02, the tiny locomotive returned to the station post but the host's rehearsal board did not record the lap. The display still works and two neighbouring tables recorded their turns.",
                    "Use the paper rehearsal sheet during the afternoon session. Compare the restored entry after reconnect and confirm there is exactly one lap at 14:02.")
            ],
            ["Problem"] =
            [
                new("ParadeDesk retries a lap after reconnect",
                    "Three Hamburg tabletop sessions gained an extra lap entry after the rehearsal tablet reconnected. The visitors each ran the locomotive only once.",
                    "Replay the one-lap fixture on the bench and compare the original event ID with the retry. Ask Quality to verify the fix on a separate tablet.")
            ],
            ["Bug"] =
            [
                new("Reconnect duplicates a completed Window Parade lap",
                    "ParadeDesk 1.3 adds a second entry when a tablet reconnects immediately after a finished lap has been acknowledged.",
                    "Record one lap, pause the test link and restore it. The original time and sample serial should remain attached to exactly one entry.")
            ],
            ["Change"] =
            [
                new("Roll out ParadeDesk 1.4 to the Hamburg sample tables",
                    "Update the six showroom tablets after the afternoon demonstrations. Start at A03 and check that one finished lap yields one event before proceeding.",
                    "Keep the previous build on the service tablet. If a lap repeats, revert that tablet and have the host record demonstrations on the paper sheet.")
            ],
            ["Asset"] =
            [
                new("Window Parade display WP-HH-03",
                    "This mint and plum tabletop sample stands at Hamburg reception table A03. Product Delivery owns the display and the reception rota has access to the sample key.",
                    "Record the finish, serial and most recent one-lap check after moving or swapping the display. Keep the table label visible from the queue.")
            ],
            ["Feature"] =
            [
                new("Show pending display resets at studio handover",
                    "Hamburg hosts write open resets on a card. Rotterdam would like the same information on the rehearsal board before adding a second Pocket Weather display.",
                    "Show the product, table, time of the next demonstration and the host responsible. Observe one handover at each location before changing the reception checklist.")
            ],
            ["Requirement"] =
            [
                new("Keep one ParadeDesk entry for each completed lap",
                    "When a tablet reconnects, the replay must retain the original time and sample serial. A guest who runs one loop should appear only once in the rehearsal scrapbook.",
                    "Pause the test link, record one lap and restore the link. Match the original lap identifier and finish time in the final export.")
            ],
            ["PurchaseOrder"] =
            [
                new("Order 24 Pocket Weather felt drops for Rotterdam",
                    "Order 24 soft blue felt drops from Bracken Workshop. Request two individually sleeved consignments of 12 with a lot and shade card in each sleeve.",
                    "Send the first consignment ahead of the studio review. Ask Quality to approve the shade and seams against the display sample before releasing the stock.")
            ],
            ["Invoice"] =
            [
                new("Bracken Workshop invoice BW-6718",
                    "Bracken billed the first 12 handmade felt drops at EUR 68 each, plus EUR 22 freight. Record the EUR 838 net total against the tabletop pilot budget.",
                    "Place payment on hold until receiving clears the missing shade card for sleeve BW-4026.")
            ],
            ["Delivery"] =
            [
                new("Receive the first Rotterdam Pocket Weather consignment",
                    "Rotterdam counted 12 individually sleeved felt drops on the first delivery note. Lot one is on shelf Q2 at the sample bench.",
                    "Eleven shade cards are present. Keep sleeve BW-4026 in the review tray until the missing document arrives, then clear the partial receipt for Accounts Payable.")
            ],
            ["Onboarding"] =
            [
                new("Showroom onboarding for Samuel Mensah",
                    "Samuel joins the Hamburg sample team ahead of the Window Parade reception trial. Leo is his mentor and Nadine coordinates training and access.",
                    "Book an accompanied product demonstration and give Samuel the paper rehearsal sheet. Handover is complete when he can reset both samples and find the support rota.")
            ],
            ["ServiceRequest"] =
            [
                new("Request a Rotterdam studio viewer pass for Samuel",
                    "Samuel will join Karim for the Pocket Weather sample review. He needs read access to the west table's rehearsal board for the trial week.",
                    "Grant the sample viewer role after the studio coordinator approves. Use the shared bench tablet to administer the sample records.")
            ]
        };

        /// <summary>
        /// Returns the scenario assigned to the given class and seed position.
        /// </summary>
        /// <param name="className">The seeded object's class name.</param>
        /// <param name="workspaceKey">The workspace key.</param>
        /// <param name="index">The zero-based position within the class.</param>
        /// <returns>The scenario or <see langword="null"/> for a catalogue item.</returns>
        private static Scenario FindScenario(string className, string workspaceKey, int index) =>
            (className != "Invoice" || workspaceKey == "FIN") &&
            Scenarios.TryGetValue(className, out var items) && index < items.Length ? items[index] : null;

        /// <summary>
        /// Chooses the workflow position corresponding to the evidence available in the seed.
        /// </summary>
        /// <param name="entity">The seeded record.</param>
        /// <param name="sequence">The record position in its class.</param>
        /// <param name="count">The number of statuses in the workflow.</param>
        /// <returns>The zero-based status position.</returns>
        private static int SeedStatusIndex(Model.Entities.Object entity, int sequence, int count) =>
            Math.Min(count - 1, entity.Summary switch
            {
                "Hamburg A03 Window Parade lap missing from ParadeDesk" => 2,
                "Reconnect duplicates a completed Window Parade lap" => 2,
                "Roll out ParadeDesk 1.4 to the Hamburg sample tables" => 3,
                "Window Parade display WP-HH-03" => 3,
                "Order 24 Pocket Weather felt drops for Rotterdam" => 3,
                "Bracken Workshop invoice BW-6718" => 1,
                "Showroom onboarding for Samuel Mensah" => 1,
                "Request a Rotterdam studio viewer pass for Samuel" => 2,
                "Hire a packaging illustrator for the desk collection" => 2,
                "Review Samuel Mensah’s progression to field technician II" => 2,
                "Review Elif Demir’s annual salary adjustment" => 3,
                "Confirm the expected return for Jun’s sick leave" => 2,
                "Approve Ravi’s vacation request for the lab handover week" => 3,
                "Trial a single checklist for employee equipment returns" => 1,
                "Make right and left Button Bloom sample trays easy to tell apart" => 2,
                "Approve the Cloud Anchor display at reception" => 1,
                _ => entity.Kind == ObjectKind.Blog || entity.Kind == ObjectKind.Document ? count - 1 : sequence % count
            });

        /// <summary>
        /// Supplies operational field values for the authored scenarios.
        /// </summary>
        /// <param name="title">The record title in the scenario catalogue.</param>
        /// <param name="field">The field being seeded.</param>
        /// <returns>The specific value, or <see langword="null"/> to use the class defaults.</returns>
        private static string ScenarioFieldValue(string title, string field) => (title, field) switch
        {
            ("Hamburg A03 Window Parade lap missing from ParadeDesk", "Depot") => "Hamburg showroom, display A03",
            ("Hamburg A03 Window Parade lap missing from ParadeDesk", "ObservedSymptom") => "The flag returned at 14:02 but the rehearsal board missed the lap.",
            ("Hamburg A03 Window Parade lap missing from ParadeDesk", "RecoveryEvidence") => "One completed lap recorded on paper at 14:02. Awaiting board comparison.",
            ("Reconnect duplicates a completed Window Parade lap", "ReproductionSteps") => "On 1.3, acknowledge the finished lap and pause the tablet link. Reconnect and compare lap IDs.",
            ("Reconnect duplicates a completed Window Parade lap", "VerificationEvidence") => "Verify one completed lap with its original finish time.",
            ("Roll out ParadeDesk 1.4 to the Hamburg sample tables", "ImplementationPlan") => "Deploy after 16:30 local time. Update A03 first and compare the lap count against the paper sheet.",
            ("Roll out ParadeDesk 1.4 to the Hamburg sample tables", "RollbackPlan") => "If a lap repeats, restore 1.3 and ask the host to finish on the paper rehearsal sheet.",
            ("Window Parade display WP-HH-03", "SerialNumber") => "WP-HH-03",
            ("Window Parade display WP-HH-03", "Location") => "Hamburg reception, table A03",
            ("Order 24 Pocket Weather felt drops for Rotterdam", "SupplierQuote") => "Bracken Workshop BW-Q-609, 24 felt drops at EUR 68 net per unit.",
            ("Order 24 Pocket Weather felt drops for Rotterdam", "DeliveryInstructions") => "Two consignments of 12 felt drops. Deliver to Rotterdam studio receiving with a shade card per sleeve.",
            ("Bracken Workshop invoice BW-6718", "Amount") => "838.00",
            ("Bracken Workshop invoice BW-6718", "ReceiptReference") => "BW-6718 / Rotterdam studio, first consignment",
            ("Bracken Workshop invoice BW-6718", "ReconciliationNotes") => "12 units received. Shade card BW-4026 outstanding. Payment on hold.",
            ("Showroom onboarding for Samuel Mensah", "SiteMentor") => "Leo Moretti, Hamburg showroom",
            ("Showroom onboarding for Samuel Mensah", "ReadinessCheck") => "Badge requested and induction booked. Accompanied sample rehearsal still due.",
            ("Request a Rotterdam studio viewer pass for Samuel", "RequestedAccess") => "Rotterdam west studio table, sample viewer, review week",
            ("Hire a packaging illustrator for the desk collection", "RoleRequested") => "Packaging Illustrator",
            ("Hire a packaging illustrator for the desk collection", "HiringLead") => "Mara Voss",
            ("Hire a packaging illustrator for the desk collection", "OfferDecision") => "One role approved. The panel is reviewing the offer against the published portfolio rubric.",
            ("Approve the second service desk shift coordinator", "RoleRequested") => "Service Desk Shift Coordinator",
            ("Approve the second service desk shift coordinator", "HiringLead") => "Owen van Dijk",
            ("Review Samuel Mensah’s progression to field technician II", "EmployeeName") => "Samuel Mensah",
            ("Review Samuel Mensah’s progression to field technician II", "IncreasePercent") => "4.5",
            ("Review Elif Demir’s annual salary adjustment", "EmployeeName") => "Elif Demir",
            ("Review Elif Demir’s annual salary adjustment", "IncreasePercent") => "3.2",
            ("Review Elif Demir’s annual salary adjustment", "ApprovalEvidence") => "HR and the budget owner approved the adjustment. Payroll has received the change instruction.",
            ("Record a two-day sick leave notification for Freya", "EmployeeName") => "Freya Adler",
            ("Record a two-day sick leave notification for Freya", "CoverageContact") => "Tobias Krämer",
            ("Confirm the expected return for Jun’s sick leave", "EmployeeName") => "Jun Tanaka",
            ("Confirm the expected return for Jun’s sick leave", "CoverageContact") => "Mei Chen",
            ("Approve Ravi’s vacation request for the lab handover week", "EmployeeName") => "Ravi Mehta",
            ("Approve Ravi’s vacation request for the lab handover week", "CoverageContact") => "Freya Adler",
            ("Approve Ravi’s vacation request for the lab handover week", "LeaveBalance") => "11",
            ("Check cover for Anika’s end-of-month vacation", "EmployeeName") => "Anika Singh",
            ("Check cover for Anika’s end-of-month vacation", "CoverageContact") => "Mara Voss",
            ("Trial a single checklist for employee equipment returns", "ImprovementIdea") => "Combine the laptop, lab pass and field kit return checks on one page.",
            ("Trial a single checklist for employee equipment returns", "TrialMeasure") => "Compare missing items chased after two handovers against the previous two returns.",
            ("Make right and left Button Bloom sample trays easy to tell apart", "TrialMeasure") => "Count left and right tray mix-ups over ten packing cycles with tactile markers.",
            ("Approve the Cloud Anchor display at reception", "DecisionOwner") => "Mara Voss",
            ("Approve the Cloud Anchor display at reception", "DecisionScope") => "Product Delivery and reception trial the display for two days.",
            ("Show pending display resets at studio handover", "PilotAudience") => "Hamburg reception closing host and Rotterdam studio opening host",
            ("Show pending display resets at studio handover", "AcceptanceCriteria") => "The incoming host can identify each pending reset, its table and its owner without opening an export.",
            ("Keep one ParadeDesk entry for each completed lap", "AcceptanceCriteria") => "Exactly one row carries the original lap identifier and finish time after a reconnect.",
            _ => null
        };

        /// <summary>
        /// Places a catalogue record in a pilot location or workstream.
        /// </summary>
        /// <param name="workspaceKey">The demo workspace key.</param>
        /// <param name="index">The record position in its class.</param>
        /// <returns>The workstream shown in the record title.</returns>
        private static string CatalogueScope(string workspaceKey, int index) =>
            PickRoundRobin(workspaceKey switch
            {
                "DEV" or "PM" => ["ParadeDesk rehearsal board", "Hamburg pilot", "Rotterdam pilot", "Pocket Weather sample bench"],
                "FIN" or "PROC" => ["Pilot equipment", "Rotterdam sample studio", "Hamburg showroom", "Field spares"],
                "HR" => ["Hamburg field team", "Rotterdam operations", "Platform & Firmware", "Service Desk"],
                _ => ["Hamburg reception", "Rotterdam west", "Rotterdam photo table", "Hamburg sample bench"]
            }, index);

        /// <summary>
        /// Gives catalogue records the operational context that a colleague needs for handover.
        /// </summary>
        /// <param name="cls">The record class and workspace.</param>
        /// <param name="index">The record position in its class.</param>
        /// <returns>The background paragraph for the current workstream.</returns>
        private static string CatalogueBackground(Class cls, int index)
        {
            var scope = CatalogueScope(SeedContentWorkspaceKey(cls.Workspace), index);
            var context = cls.Name switch
            {
                "Incident" or "Ticket" => "Reconstruct the timeline in the depot's local time and record whether a second room saw the same symptom. If the team has already switched to a manual check, note who is taking the readings and when the next handover is due.",
                "Change" or "ChangeRequest" => "Confirm the proposed change against a normal dispatch shift, when a bay or shared device may be in use. The change review needs the impact window and a visible signal that tells the shift lead when to stop the work.",
                "Requirement" or "UseCase" or "Feature" => "Bring one example from the people doing the work today. Capture the information they need during a normal shift and after an interruption, then agree how the pilot reviewer can tell that the new behaviour solves the reported problem.",
                "Bug" or "Task" => "Start with a clean copy of the depot fixture and make a note of the software revision, device configuration and expected output. Keep a short record of the checks that passed as well as the first check that failed.",
                "Asset" or "Relationship" => "Until the register and the location agree, confirm the record with the field technician who last worked on the equipment. Record any other room or service that relies on the same connection so dispatch can plan coverage.",
                "Onboarding" or "Training" => "The shift lead needs to know which tasks the colleague can carry out independently. Record the tasks that still need supervision and nominate someone who can cover them if the assigned site mentor is away.",
                "Invoice" or "PurchaseOrder" or "Delivery" => "Finance and receiving keep separate evidence for the same consignment. Record the supplier reference and the quantities expected at each step so a discrepancy can be traced back to the quote, the delivery note or the invoice.",
                _ => "Keep the current decision or observation with this record so a colleague can pick up the next step from the work queue. Name the supporting system or document, explain what still needs confirmation, and note who is expected to respond."
            };

            return $"Workstream: {scope}. {context}";
        }

        /// <summary>
        /// Describes the evidence the workspace team needs to keep for a catalogue record.
        /// </summary>
        /// <param name="workspaceKey">The demo workspace key.</param>
        /// <param name="index">The record position in its class.</param>
        /// <returns>The next action for the responsible team.</returns>
        private static string CatalogueNextStep(string workspaceKey, int index) => workspaceKey switch
        {
            "CMDB" => PickRoundRobin([
                "Reconcile the physical label and the serial in the depot register before replacing anything. Keep the previous label in the asset history.",
                "Confirm who owns the record and list services sharing this cabinet or uplink before scheduling downtime."], index),
            "DEV" => PickRoundRobin([
                "Record the first build where the behaviour was observed and add the expected result to the next firmware review.",
                "Run the check with the depot fixture and a fresh test account. Attach the failing timestamp and the build identifier to the work item."], index),
            "FIN" or "PROC" => PickRoundRobin([
                "Check whether this belongs on the pilot equipment account and confirm who can approve the cost before committing the spend.",
                "Keep the supplier quote with the matching order and receipt. Record any quantity discrepancy before sending the invoice for payment."], index),
            "HR" => PickRoundRobin([
                "Confirm the site sponsor and update the onboarding checklist after the person demonstrates the task on shift.",
                "Ask the department lead to verify coverage and record the agreed date in the team calendar before sending an invitation."], index),
            "PM" => PickRoundRobin([
                "Bring one shift example to the next pilot review. Identify the operator affected and how the team will measure the improvement.",
                "Check whether both depots have the same need before putting this into the release brief. Capture the agreed acceptance criteria."], index),
            _ => PickRoundRobin([
                "Record the affected device, first observed time and what the operator saw locally before assigning the request to a resolver.",
                "Confirm the expected outcome with the requester and record the next handover time so the incoming shift knows who owns the follow-up."], index)
        };

        /// <summary>
        /// Serializes an editable description in the WebExpress prose editor format.
        /// </summary>
        /// <param name="lead">The opening paragraph.</param>
        /// <param name="detail">The instructions, findings or next step.</param>
        /// <param name="scenario">The optional authored scenario and photograph.</param>
        /// <param name="guide">Whether to include the guide navigation and headings.</param>
        /// <param name="background">Additional context for a catalogue item.</param>
        /// <param name="legacyGuide">Whether to reproduce the original guide exactly for upgrade checks.</param>
        /// <returns>The editor document JSON.</returns>
        private static string SeedProse(string lead, string detail, Scenario scenario, bool guide, string background, bool legacyGuide = false)
        {
            var blocks = new JsonArray(ProseBlock("p", lead));

            if (scenario?.Image is { } image)
            {
                blocks.Add(new JsonObject
                {
                    ["type"] = "p",
                    ["children"] = new JsonArray(new JsonObject
                    {
                        ["type"] = "image",
                        ["attrs"] = new JsonObject
                        {
                            ["src"] = KleeneStarPlugin.ImageRoot + (image.EndsWith(".svg", StringComparison.Ordinal) ? image : image + ".jpg"),
                            ["alt"] = scenario.Alt,
                            ["width"] = "720",
                            ["align"] = "inline"
                        }
                    })
                });
            }

            if (guide)
            {
                blocks.Add(new JsonObject
                {
                    ["type"] = "addon",
                    ["attrs"] = new JsonObject
                    {
                        ["name"] = "toc",
                        ["data"] = new JsonObject(),
                        ["inline"] = false,
                        ["container"] = false
                    },
                    ["children"] = new JsonArray()
                });
            }

            if (guide && !legacyGuide)
            {
                foreach (var (heading, content) in GuideSections[scenario.Title])
                {
                    AppendProseSection(blocks, heading, content ?? detail);
                }
            }
            else
            {
                if (guide)
                {
                    blocks.Add(ProseBlock("h1", "Procedure"));
                }

                AppendProseParagraphs(blocks, background);
                AppendProseParagraphs(blocks, detail);
            }

            if (guide && scenario?.Verification is { } verification)
            {
                AppendProseSection(blocks, "Verify the result", verification);
            }

            return new JsonObject
            {
                ["version"] = 1,
                ["doc"] = new JsonObject { ["type"] = "doc", ["children"] = blocks }
            }.ToJsonString();
        }

        /// <summary>
        /// Appends a named section and its paragraphs to an editable document.
        /// </summary>
        /// <param name="blocks">The document receiving the section.</param>
        /// <param name="heading">The section heading for the table of contents.</param>
        /// <param name="text">The paragraphs separated by newlines.</param>
        private static void AppendProseSection(JsonArray blocks, string heading, string text)
        {
            blocks.Add(ProseBlock("h1", heading));
            AppendProseParagraphs(blocks, text);
        }

        /// <summary>
        /// Appends individual prose paragraphs from a newline-separated block.
        /// </summary>
        /// <param name="blocks">The document receiving the paragraphs.</param>
        /// <param name="text">The paragraphs, or <see langword="null"/>.</param>
        private static void AppendProseParagraphs(JsonArray blocks, string text)
        {
            if (text is null)
            {
                return;
            }

            foreach (var paragraph in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                blocks.Add(ProseBlock("p", paragraph));
            }
        }

        /// <summary>
        /// Creates a prose block with one unformatted text node.
        /// </summary>
        /// <param name="type">The editor block type.</param>
        /// <param name="text">The content of the block.</param>
        /// <returns>The editor node.</returns>
        private static JsonObject ProseBlock(string type, string text) => new()
        {
            ["type"] = type,
            ["attrs"] = new JsonObject(),
            ["children"] = new JsonArray(new JsonObject
            {
                ["type"] = "text",
                ["text"] = text,
                ["marks"] = new JsonObject()
            })
        };
    }
}
