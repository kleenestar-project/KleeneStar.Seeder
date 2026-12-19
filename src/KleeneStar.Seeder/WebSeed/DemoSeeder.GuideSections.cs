using System;
using System.Collections.Generic;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Defines the substantive sections of the ACME handbook and operational guides.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// The current executive introduction in the organisation chart article.
        /// </summary>
        private const string ExecutiveGuideIntroduction = "Dr. Vesper Null hosts an open review for decisions that span departments. She invites colleagues to share ideas and ask questions, listens to concerns and thanks the people who tried a change. Bring a proposal and a willing owner. Vesper usually brings biscuits.";

        /// <summary>
        /// The original executive introduction, used to identify an untouched article.
        /// </summary>
        private const string EarlierExecutiveGuideIntroduction = "Dr. Vesper Null chairs a short, open review for decisions that span departments. Bring a proposal, a willing owner and any questions the teams have. Vesper calls it the Grand Council, thanks the people who did the work and usually brings biscuits.";

        /// <summary>
        /// The safety wording for the current desktop collection.
        /// </summary>
        private const string DeskProductExpectations = "Avoid claims that suggest a desk toy provides protection or surveillance. Puddle Patrol is displayed beside an empty coaster and follows its one-wag routine. Button Bloom opens one fabric petal for a moment, then folds it back.";

        /// <summary>
        /// The former collection's wording, used to identify an original handbook page.
        /// </summary>
        private const string EarlierDeskProductExpectations = "Avoid claims that suggest a desk toy provides protection or surveillance. Puddle Patrol is displayed beside an empty coaster and follows its one-wag routine. QuietBell Reserve stays silent and never summons a person.";

        /// <summary>
        /// Maps a guide title to its section headings and content. A null body uses the
        /// original scenario's instructions, which remain available for the seed upgrade.
        /// </summary>
        private static readonly Dictionary<string, (string Heading, string Text)[]> GuideSections = new(StringComparer.Ordinal)
        {
            ["ACME organisation chart"] =
            [
                ("Executive Office", ExecutiveGuideIntroduction),
                ("HR · Human Resources", "Ingrid Falk owns hiring, compensation reviews and employee policy. Nadine coordinates operational coverage and Imani runs workplace improvement trials. Use the HR workspace for individual personnel records."),
                ("SD · Service Desk", "Owen van Dijk runs the support rota and assigns the owner of open incidents. Send SD the task, site and date needed for provisioning. The department handles staff support and the fictional depot rehearsal, including overnight handovers."),
                ("DEV · Development", "Ravi Mehta leads software and firmware. His team runs BayTwin and the ParadeDesk bench, and owns technical verification. Include the build, fixture and expected result in reports of reproducible defects."),
                ("FIN · Finance", "Henk Bakker owns budget approval and financial reconciliation. Finance records the spend decision and checks the match between the invoice and receipt before payment."),
                ("PROD · Product", "Mara Voss runs Product Delivery. Her team turns comments from showroom visitors into sample revisions and works with Communications on photography and launch copy. The team works in Product Management."),
                ("PROC · Procurement", "Willem Smit owns supplier quotes, lead times and receiving coordination. Procurement follows a purchase through to its delivery and passes the matched evidence to Finance.")
            ],
            ["The ACME standard for delightful desk objects"] =
            [
                ("Purpose of the collection", "Use a familiar desk ritual as the starting point for each object. Give the visitor one small movement to try and observe what they do without prompting. A great result can be as simple as leaving a star on a saucer."),
                ("Claims and demonstration", null),
                ("Materials and finish", "Look at the sample at arm's length under ordinary office light. Check edges, the feel of moving parts, surface marks and the packaging fit. Use the actual production materials for approval, including the felt base where supplied."),
                ("Safety and expectations", DeskProductExpectations),
                ("Release handover", "Send the approved sample, a catalogue photograph and the box contents to Communications. Say plainly when a prop is supplied separately and credit the people who prepared the sample. Thank the trial participants and tell them which suggestions went into the release.")
            ],
            ["How to submit a decision to the Executive Office"] =
            [
                ("Which decisions belong here", "Use the company workspace when two or more departments must agree a change, when a trial would otherwise have no owner, or when the executive office needs to choose between alternatives. Keep routine team decisions within that team's workspace."),
                ("Prepare the record", null),
                ("Consult the affected teams", "Ask each department for the constraint it wants reflected in the decision. Finance can confirm the spend limit, Service Desk can check support coverage, and Product can confirm what the public communication will promise."),
                ("Set a trial and decision date", "Use a reversible trial where the result is uncertain. Ask the people affected what would make the change easier to try. Name who measures the result and agree when to stop. A reception display can be tried with spare equipment."),
                ("Publish the outcome", "Record approval, revision or rejection in the workflow. Summarise the reason and the next responsible person. Keep supporting personnel and budget details in their own workspaces.")
            ],
            ["Set up a Window Parade demonstration"] =
            [
                ("Prepare the table", "Start at the Hamburg reception table with the approved oval track and a sample number. Only the host needs access to ParadeDesk."),
                ("Record the first lap", null),
                ("Check the stop position", "Watch the locomotive return to the brass post."),
                ("Recover a missing entry", "Keep the paper finish time and use the recovery guide if the entry is missing."),
                ("Hand the display over", "Leave the sample key and session sheet with the next host.")
            ],
            ["Inspect a Pocket Weather felt drop"] =
            [
                ("Check the supplied shade", "Use the Rotterdam sample studio and the approved blue swatch. Check how the felt drop looks under the same lamp as the display sample."),
                ("Inspect the drop", null),
                ("Hold an irregular sample", "Hold a drop if the seam opens or the supplier shade differs."),
                ("Label the released sleeve", "Put the sleeve number on the release tag."),
                ("File the bench evidence", "Ask another technician to trace an approved sleeve back to its shade card.")
            ],
            ["Stage and recover a ParadeDesk release"] =
            [
                ("Choose the first tablet", "Use the six Hamburg display tables as the first release group. Keep the approved previous build and a paper lap sheet at each table."),
                ("Run the staged rollout", null),
                ("Check the next rehearsal", "Confirm the next completed lap appears once."),
                ("Restore the prior build", "Switch the host to paper if a duplicate appears."),
                ("Close the release window", "Record which tablets are on the new build before handing off to Rotterdam.")
            ],
            ["Name display tables and track samples"] =
            [
                ("Find the printed label", "Use the label visible at the front of the table. Hamburg uses A01 through A06 and Rotterdam uses West and Photo."),
                ("Update the location", null),
                ("Compare the three records", "Compare the printed label, asset record and rehearsal board."),
                ("Trace a previous move", "Retain the sample serial and leave the old table name in the move history."),
                ("Sign off with the host", "Ask a different host to find the unit using only the board.")
            ],
            ["Import a felt drop lot into BenchLedger"] =
            [
                ("Gather supplier evidence", "BenchLedger holds the supplier lot, sleeve numbers and felt swatch results. Gather the delivery note and the supplier's shade list before opening a receipt."),
                ("Import the lot", null),
                ("Separate an unmatched sleeve", "Preserve leading zeroes in sleeve identifiers."),
                ("Release available stock", "The released plus held total should equal the received quantity."),
                ("Confirm the receipt", "Give receiving the lot reference and the open supplier question.")
            ],
            ["Restore a missing lap entry in ParadeDesk"] =
            [
                ("Confirm the missing lap", "Ask the host for the paper lap sheet before recovering an incomplete rehearsal. Confirm the sample serial and session in the board."),
                ("Run a scoped recovery", null),
                ("Review the preview", "If the board already contains this lap, close the preview without submitting."),
                ("Keep the original time", "Retain the original finish time on the recovered row."),
                ("Confirm the count", "Ask the host to count the visible laps before closing the session.")
            ],
            ["Run a duplicate-lap acceptance test in BayTwin"] =
            [
                ("Copy the showroom fixture", "BayTwin simulates the Hamburg display tables so engineers can test ParadeDesk without interrupting the showroom."),
                ("Record and reconnect", null),
                ("Compare the session exports", "Match the lap ID, table label and original finish time against the baseline."),
                ("File a failing run", "Record the first extra row and attach both exports to the support case."),
                ("Repeat on the accepted build", "Ask Quality to run the unchanged fixture after the fix.")
            ],
            ["What to do when a Window Parade lap is missing"] =
            [
                ("Ask the host what happened", "Confirm whether the locomotive finished and whether the brass flag returned to the starting post. Write the sample number and the finish time on the host's paper sheet."),
                ("Write a paper entry", null),
                ("Check neighbouring tables", "If other tables were affected, include those labels in the incident."),
                ("Reconcile the board", "Check that the original finish time appears on exactly one board entry."),
                ("Close the support ticket", "Give the next host the result and link the rehearsal to the incident.")
            ],
            ["Hand over a showroom session"] =
            [
                ("Prepare the sample board", "Read the pending reset list with the incoming host. Set the Window Parade flag at the start and check that Pocket Weather has one drop in its holder."),
                ("Review pending resets", null),
                ("Name the next host", "Ask the incoming host to confirm the next demonstration time."),
                ("Review the next booking", "Keep unfinished resets visible on the board."),
                ("Confirm the handover", "Both hosts acknowledge the handover in ShiftSlate.")
            ],
            ["Request temporary access to the sample studio"] =
            [
                ("Agree the scope of access", "Ask the studio coordinator to record the guest's role, sample table and visit dates. A showroom viewer can read the sample board during a supervised visit."),
                ("Enter the request", null),
                ("Check board visibility", "Ask the visitor to open the named board during the supervised session."),
                ("Review any extension", "Record the new reason if the coordinator agrees to extend access."),
                ("Confirm expiry", "Confirm the grant has expired and close the request.")
            ],
            ["Check whether a ParadeDesk lap is duplicated"] =
            [
                ("Collect the references", "Compare the session, sample number and original finish time. A retry can add a second entry even when the locomotive went round only once."),
                ("Compare the finish times", null),
                ("Check the retry window", "Check if the second row appeared after the tablet reconnected."),
                ("Keep the original entry", "Keep the original row as the primary reference and link the retry."),
                ("Verify with the host", "Ask the host to confirm the corrected session total.")
            ],
            ["Hand over a pending reset in ShiftSlate"] =
            [
                ("Find the showroom board", "Open the showroom board and filter to Pending resets. Read the label and sample number with the incoming host before assigning work."),
                ("Transfer the reset", null),
                ("Deal with an unavailable host", "If the incoming host is away, ask reception to appoint a deputy."),
                ("Check the next display time", "Include the next visitor slot and the sample position in the note."),
                ("Tell the service desk", "Use the existing incident reference if the reset already has an engineer assigned.")
            ],
            ["Replace the felt drop in Pocket Weather"] =
            [
                ("Reserve the approved drop", "Bring a spare from the approved lot and write the case serial and old sleeve number on the bench sheet."),
                ("Fit and test the spare", null),
                ("Compare the shade", "Check the installed drop against its approved shade card."),
                ("Label the old sleeve", "Keep the old sleeve number and observed fault with the returned part."),
                ("Sign off the reset", "Ask the host to demonstrate one successful reset.")
            ],
            ["Reconcile a sample transfer in StudioRoute"] =
            [
                ("Find the transfer", "Use StudioRoute to trace sample cases between the Hamburg showroom and the Rotterdam studio. Locate the planned transfer before recording a late arrival."),
                ("Record the actual handover", null),
                ("Hold incomplete evidence", "Request a photograph of any damaged case and keep it held."),
                ("Agree the disposition", "Log the approved hold or release alongside the recorded arrival time."),
                ("Notify the receiving studio", "Tell both locations where the sample is held and who can authorise another transfer.")
            ]
        };
    }
}
