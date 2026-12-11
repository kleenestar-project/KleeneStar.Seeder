using KleeneStar.Model;
using KleeneStar.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Seeds internal coordination and depot feedback on the ACME sample records.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// Represents a formatted sample comment or a reply to an earlier sample comment.
        /// </summary>
        /// <param name="Author">The author's demo account name.</param>
        /// <param name="Html">The comment body in the editor's HTML format.</param>
        /// <param name="ReplyTo">The zero-based index of the parent comment, if any.</param>
        private sealed record SeedNote(string Author, string Html, int? ReplyTo = null);

        /// <summary>
        /// Writes conversations with varied lengths, cross-team replies and occasional acknowledgements.
        /// </summary>
        /// <param name="db">The database context containing the seeded people and records.</param>
        private static void SeedComments(KleeneStarDbContext db)
        {
            var workspaceIds = DemoWorkspaceIds;
            var objects = db.Objects.AsNoTracking().Include(x => x.Class).Include(x => x.Workspace)
                .Where(x => workspaceIds.Contains(x.WorkspaceId) && x.Id != x.Workspace.HomeId)
                .ToList();
            SeedComments(db, objects);
        }

        /// <summary>
        /// Seeds ordered discussion threads on the supplied demonstration records.
        /// </summary>
        /// <param name="db">The database context holding the authors and target records.</param>
        /// <param name="objects">The objects receiving the discussion threads.</param>
        private static void SeedComments(KleeneStarDbContext db, IEnumerable<Model.Entities.Object> objects)
        {
            var authors = db.Identities.AsNoTracking().ToDictionary(x => x.UserName, x => x.Id);
            foreach (var obj in objects)
            {
                var notes = BuildSeedThread(obj);
                var isScenario = Scenarios.TryGetValue(obj.Class.Name, out var stories) && stories.Any(x => x.Title == obj.Summary);
                var ids = new Guid?[notes.Count];

                for (var i = 0; i < notes.Count; i++)
                {
                    var note = notes[i];
                    var parent = note.ReplyTo is int index ? ids[index] : null;
                    if (!authors.TryGetValue(note.Author, out var author) || note.ReplyTo.HasValue && !parent.HasValue)
                    {
                        continue;
                    }

                    var created = obj.Created.AddHours(3).AddMinutes(i * 35);
                    var id = Guid.NewGuid();
                    db.Comments.Add(new Comment
                    {
                        Id = id,
                        ObjectId = obj.Id,
                        AuthorId = author,
                        ParentCommentId = parent,
                        Content = note.Html,
                        State = CommentState.Active,
                        IsPinned = i == 0 && isScenario && obj.Kind == ObjectKind.Issue,
                        Created = created,
                        Updated = created
                    });
                    ids[i] = id;

                    if (i == 1 && isScenario && ids[0] is Guid first)
                    {
                        db.CommentLikes.Add(new CommentLike
                        {
                            Id = Guid.NewGuid(),
                            CommentId = first,
                            AuthorId = author,
                            Created = created
                        });
                        db.CommentReactions.Add(new CommentReaction
                        {
                            Id = Guid.NewGuid(),
                            CommentId = first,
                            AuthorId = author,
                            Emoji = "👍",
                            Created = created
                        });
                    }
                }
            }
        }

        /// <summary>
        /// Builds a discussion whose format and length suit the sample record.
        /// </summary>
        /// <param name="obj">The seeded object, with its class and workspace loaded.</param>
        /// <returns>Ordered comment notes with optional replies.</returns>
        private static IReadOnlyList<SeedNote> BuildSeedThread(Model.Entities.Object obj)
        {
            var specific = AuthoredSeedThread(obj.Summary);
            if (specific is not null)
            {
                return specific;
            }

            var (author, note, responder, reply) = SeedConversation(obj);
            var ordinal = int.TryParse(obj.Key[(obj.Key.LastIndexOf('-') + 1)..], out var number) ? number : 0;
            var variant = ordinal % 5;
            var notes = new List<SeedNote> { new(author, FormatNote(variant % 2 == 0 ? "Update" : "Handover", note)) };

            if (variant > 0)
            {
                notes.Add(new(responder, FormatNote("Follow-up", reply), 0));
            }

            if (variant > 1)
            {
                var (reviewer, review) = SeedContentWorkspaceKey(obj.Workspace) switch
                {
                    "HR" => ("ingrid.falk", "Add the agreed date to this record. Keep the department handover limited to what colleagues need to do."),
                    "FIN" or "PROC" => ("henk.bakker", "Please record the reference used for reconciliation so invoices and receipts can be traced separately."),
                    "DEV" => ("ravi.mehta", "Use the same fixture for the second check. If the result changes, keep the first export with the record."),
                    "CMDB" => ("lina.park", "Photograph the current label at the next visit if the register and the equipment do not agree."),
                    "PM" or "ACME" => ("mara.voss", "Record the decision and the person responsible for reviewing the next sample."),
                    _ => ("support.user", "Keep this in the shift notes until the next owner confirms their handover.")
                };
                notes.Add(new(reviewer, FormatNote("Review", review)));
            }

            if (variant > 2)
            {
                notes.Add(new(author, "<p><em>Added to the handover agenda for the next review.</em></p>", 2));
            }

            if (variant > 3)
            {
                notes.Add(new(responder, "<p>The next reviewer has the current notes. They will record the outcome here after the check.</p>", 2));
            }

            return notes;
        }

        /// <summary>
        /// Returns selected conversations with detailed evidence and intentional structure.
        /// </summary>
        /// <param name="title">The object's authored title.</param>
        /// <returns>The bespoke notes, or <see langword="null"/> for a catalogue discussion.</returns>
        private static IReadOnlyList<SeedNote> AuthoredSeedThread(string title) => title switch
        {
            DeskWorkflowCollectionTitle =>
            [
                new("vesper.null", "<p><strong>From the launch review</strong></p><blockquote>It is a pleasure to approve something that leaves only a tiny star. Thank you to everyone who helped us get the saucer glaze right.</blockquote>"),
                new("anika.singh", "<p>The carousel now has three identical blank tickets. I will keep one spare set in the sample drawer so the showroom can replace a bent ticket.</p>", 0),
                new("isabel.costa", "<p>At reception, please keep the ivory saucer under the stamp. The display note tells visitors how to wipe the star away before the next turn.</p>"),
                new("henk.bakker", "<p>The glass bars look best on the west shelf after lunch. The photo team confirmed the frame has room for all three colours.</p>")
            ],
            "Hamburg A03 Window Parade lap missing from ParadeDesk" =>
            [
                new("alice.engineer", "<p><strong>Reception log</strong></p><ul><li>A03 is on the paper lap sheet.</li><li>One lap finished at 14:02.</li><li>A02 recorded its turn normally.</li></ul>"),
                new("ravi.mehta", "<p>The tablet reconnected at <strong>14:03</strong>. Please keep the original finish time on the paper sheet while I compare the board.</p>", 0),
                new("leo.moretti", "<p>The picture shows the A03 locomotive. The timeline in Files has the flag's return to the station and the tablet reconnect.</p>"
                    + CommentPicture("window-parade.jpg", "A tiny locomotive and one felt flag under a glass dome."))
            ],
            "Meet Cloud Anchor, a tiny cloud with a very official tether" =>
            [
                new("vesper.null", "<p><strong>From the launch table</strong></p><blockquote>The cloud seems perfectly content. Thank you to everyone who tied practice bows with me.</blockquote>"),
                new("marketing.user", $"<p>The <a href=\"{KleeneStarPlugin.DocumentRoot}cloud-anchor-press-card.txt\">Cloud Anchor press card</a> lists the cloud, plinth and ribbon. Please use its plain-language product description in the catalogue.</p>", 0),
                new("anika.singh", "<p>The pale set makes the soft ribbon visible at desk scale. This shot shows where the little plinth ends.</p>"
                    + CommentPicture("cloud-anchor.jpg", "The ceramic cloud with its ribbon and plinth.")),
                new("mara.voss", "<p><em>Approved for the first page of the launch deck.</em> Thanks for keeping the bow in the final shot.</p>", 2)
            ],
            "Button Bloom puts one petal on the agenda" =>
            [
                new("elif.demir", "<p><strong>Copy check</strong></p><ul><li>Name the fabric daisy and the brass button.</li><li>Show one gentle petal movement.</li><li>Let the visitor try it before offering the instruction card.</li></ul>")
            ],
            "ACME presents Status Stone, the pebble with a status" =>
            [
                new("vesper.null", "<p><strong>Executive launch note</strong></p><blockquote>The stone is present. We have met every objective.</blockquote>"),
                new("marketing.user", $"<p>Use the <a href=\"{KleeneStarPlugin.DocumentRoot}status-stone-press-card.txt\">Status Stone press card</a> when writing the catalogue entry. The amber light means the pebble is present.</p>", 0),
                new("anika.singh", "<p>The small cradle photographed better with a slightly off-centre stone. The alternate shot makes the scale clearer.</p>"
                    + CommentPicture("status-stone.jpg", "The pebble in its titanium cradle.")),
                new("mara.voss", "<p><em>Approved for the first page of the launch deck.</em></p>", 2)
            ],
            "QuietBell Reserve rings in a new era of silence" =>
            [
                new("elif.demir", "<p><strong>Copy check</strong></p><ul><li>Describe the dome as satin brass.</li><li>State that the bell is silent.</li><li>Leave the clapper out of the box contents.</li></ul>")
            ],
            "Puddle Patrol, the tiny robot watchdog for an empty coaster" =>
            [
                new("mara.voss", "<p><strong>Launch sample checked.</strong> The dog can stay beside the coaster in the catalogue photograph.</p>"
                    + CommentPicture("puddle-patrol.jpg", "Puddle Patrol posing beside its felt coaster.")),
                new("ravi.mehta", "<p>The paw button produces <em>one</em> wag. I confirmed the dog has no sensors or alert features.</p>", 0),
                new("vesper.null", "<blockquote>The coaster has never looked more secure or been any more secure.</blockquote>", 0),
                new("support.user", "<p><strong>Support note</strong> If a visitor wants to know what it guards, point to the empty coaster and let the visitor make up the rest.</p>"),
                new("elif.demir", "<p>The instruction card will say <code>Press paw once</code> and show where to place the coaster.</p>", 3)
            ],
            "ACME organisation chart" =>
            [
                new("ingrid.falk", "<p><strong>Directory review</strong> The chart matches the current department leads. PROD is the department abbreviation for the Product Management workspace.</p>"),
                new("vesper.null", "<p>Approved. Keep a single chart for all six departments and put dated changes in the company handbook.</p>", 0)
            ],
            "Review Samuel Mensah’s progression to field technician II" =>
            [
                new("nadine.okafor", "<p><strong>For the HR reviewer</strong></p><ul><li>The supervisor confirmed the three qualified tasks.</li><li>Confirm the internal band before sending the increase to Finance.</li></ul>"),
                new("ingrid.falk", "<p>The role evidence matches the responsibilities. Record the approved effective date before sending the payroll notice.</p>", 0)
            ],
            "Trial a single checklist for employee equipment returns" =>
            [
                new("imani.brooks", "<p>The first trial includes two scheduled returns. The <em>equipment return checklist</em> in Files uses the three records already required by the teams.</p>"),
                new("nadine.okafor", "<p>Record the time spent chasing items after each handover. Compare the total after the second return.</p>", 0),
                new("ingrid.falk", "<p><strong>Decision gate</strong> Adopt the checklist if the number of missing items drops and the shift leads can still find the pass and kit entries.</p>")
            ],
            _ => null
        };

        /// <summary>
        /// Formats a note whose text may include the object summary.
        /// </summary>
        /// <param name="label">The short purpose of the note.</param>
        /// <param name="text">The plain-text note.</param>
        /// <returns>Escaped HTML for the comment control.</returns>
        private static string FormatNote(string label, string text) =>
            $"<p><strong>{WebUtility.HtmlEncode(label)}</strong> {WebUtility.HtmlEncode(text)}</p>";

        /// <summary>
        /// Creates a compact embedded figure for an illustrated comment.
        /// </summary>
        /// <param name="file">The bundled photograph file name.</param>
        /// <param name="alt">The photograph's alternative text.</param>
        /// <returns>The figure markup accepted by the comment control.</returns>
        private static string CommentPicture(string file, string alt) =>
            $"<figure><img src=\"{KleeneStarPlugin.ImageRoot}{WebUtility.HtmlEncode(file)}\" alt=\"{WebUtility.HtmlEncode(alt)}\" width=\"320\"></figure>";

        /// <summary>
        /// Returns a conversation about the record, with detailed notes for the pilot story.
        /// </summary>
        /// <param name="obj">The seeded object, with its workspace loaded.</param>
        /// <returns>The initial author and comment followed by the responding author and reply.</returns>
        private static (string Author, string Note, string Responder, string Reply) SeedConversation(Model.Entities.Object obj) =>
            obj.Summary switch
            {
                "Hamburg A03 Window Parade lap missing from ParadeDesk" =>
                    ("alice.engineer", "A03 is on the paper lap sheet. The first entry after the gap was 3.2 °C at 02:20. A02 recorded its turn normally.",
                     "ravi.mehta", "The A03 tablet reconnected one minute after the paper entry. I will compare the recorded events."),
                "ParadeDesk retries a lap after reconnect" =>
                    ("mateo.vega", "The duplicate entries have the same finish time and sample serial. Both appeared after the tablet came back.",
                     "freya.adler", "The replay starts at the last acknowledged lap. I saved the trace as a BayTwin case."),
                "Reconnect duplicates a completed Window Parade lap" =>
                    ("declan.byrne", "On ParadeDesk 1.3 I can reproduce it by acknowledging one lap before pausing the fixture's link.",
                     "lina.park", "I will run the same sequence against 1.4 and compare the number of unique laps."),
                "Roll out ParadeDesk 1.4 to the Hamburg sample tables" =>
                    ("leo.moretti", "Reception is free after 16:30. Start at table A03, which has a spare paper sheet.",
                     "freya.adler", "The previous build is on the service tablet. I will check one lap at A03 before the other five are updated."),
                "Window Parade display WP-HH-03" =>
                    ("samuel.mensah", "The base stamp WP-HH-03 agrees with the sample record and the display is on table A03.",
                     "lina.park", "The spare pennant matches the approved swatch. Record it with the original packing list before handover."),
                "Show pending display resets at studio handover" =>
                    ("anika.singh", "Two Hamburg hosts wanted to see the next owner beside each pending reset before they accepted the board.",
                     "isabel.costa", "Rotterdam uses table names on the printed rota. Keep the labels West and Photo beside the product name."),
                "Keep one ParadeDesk entry for each completed lap" =>
                    ("mara.voss", "One completed lap must appear once before the second showroom uses ParadeDesk. Give the host the export so they can compare the total.",
                     "declan.byrne", "The fixture now compares the original finish time and lap ID with the single row in the export."),
                "Order 24 Pocket Weather felt drops for Rotterdam" =>
                    ("willem.smit", "Bracken can ship 12 sleeves now and 12 after the Rotterdam studio review.",
                     "jun.tanaka", "Send the sleeve numbers and the lot sheet before delivery. I will compare the shade cards against the first sample."),
                "Bracken Workshop invoice BW-6718" =>
                    ("klara.neumann", "The price and freight match the order. The missing shade card keeps the receipt open.",
                     "lina.park", "Sleeve BW-4026 is on the review tray. I asked Bracken for its original shade card before clearing the receipt."),
                "Showroom onboarding for Samuel Mensah" =>
                    ("nadine.okafor", "Samuel's showroom induction is booked for Wednesday morning. The reception lead approved his temporary sample-cabinet access.",
                     "leo.moretti", "I will show Samuel how to run one lap and where the checked felt drops are stored."),
                "Request a Rotterdam studio viewer pass for Samuel" =>
                    ("karim.haddad", "The west table viewer role is sufficient. I approved it for the review week and will meet Samuel at reception.",
                     "isabel.costa", "The pass expires Friday at 18:00. I will check that the viewer can open the West board before the review."),
                "Window Parade 1.4 keeps one lap in the scrapbook" =>
                    ("lina.park", "The Hamburg acceptance run kept the original lap time after reconnect. The bench record has both exports.",
                     "marketing.user", "The announcement now says that Rotterdam takes 1.4 after the joint review."),
                "Hamburg opens the Window Parade sample table" =>
                    ("alice.engineer", "The paper lap sheet is next to the display key. I added the table labels so hosts can match each lap to a sample.",
                     "mateo.vega", "The overnight desk now asks for the last reading before escalating a gap. Call us if the local display also freezes."),
                "Nap Nook opens for one very tired paperclip" =>
                    ("mateo.vega", "The reception sample fits the standard silver clip. I tried a larger clip and it hung over the cushion, so I asked the catalogue team to include the supported size.",
                        "leo.moretti", "The velvet picked up lint on the walk from the photo room. I put a soft brush in the display drawer for the afternoon handover."),
                "Moon Mail sends a tiny blank card straight back to you" =>
                    ("mateo.vega", "The crescent flag stayed upright for twenty demonstrations. I marked the blank sample card so we can return it to the box at the end of the day.",
                        "leo.moretti", "Reception tried the slot with the supplied card and asked us to leave a spare by the display. I added the spare to the launch kit."),
                "Approve the Cloud Anchor display at reception" =>
                    ("mateo.vega", "The smaller plinth fits beside the sign-in tablet with room for a cup. I taped its outline down so the reception team can try the layout tomorrow.",
                        "leo.moretti", "The morning rota will count only guests who try to sign in on the plinth. We will move it if the queue reaches the lift."),
                "Agree the Button Bloom demonstration at reception" =>
                    ("mateo.vega", "The front desk tried five demonstrations during the morning handover. The simple instruction 'Press once and watch the petal' worked for every guest.",
                        "leo.moretti", "I will bring the sign and sample back to Product Delivery on Friday so they can decide where it should live."),
                "Make right and left Button Bloom sample trays easy to tell apart" =>
                    ("imani.brooks", "Two colleagues picked the same tray by mistake. I added raised dots and a left or right label so the trays can be identified by touch and by sight.",
                        "leo.moretti", "I will check whether the labels can be read from the receiving side before we make a second set."),
                "Set up a Window Parade demonstration" =>
                    ("jun.tanaka", "Please keep the paper lap step. The A03 test needs a timestamp from outside the board for comparison.",
                     "elif.demir", "The guide now asks the host to confirm the flag returned to the brass post before checking the board."),
                _ => SeedContentWorkspaceKey(obj.Workspace) switch
                {
                    "DEV" => ("freya.adler", $"I added {obj.Summary} to the next engineering review. I will bring the build and fixture details.",
                        "declan.byrne", "Send the expected result with the build number so I can check the same case on the bench."),
                    "PM" => ("anika.singh", $"I added {obj.Summary} to the depot feedback review. I will check it with the incoming shift.",
                        "leo.moretti", "Use the physical room names during the review. Operators refer to those names when they report a problem."),
                    "FIN" or "PROC" => ("klara.neumann", $"I am checking {obj.Summary} against the pilot cost-centre register before the next review.",
                        "willem.smit", "Send me any gaps between the order and the receipt. I can confirm quantities with the supplier."),
                    "HR" => ("imani.brooks", $"I will check coverage for {obj.Summary} with the site supervisor before booking time on shift.",
                        "leo.moretti", "Send the agreed time to Field Operations. The late shift needs a named contact for the handover."),
                    "CMDB" => ("samuel.mensah", $"I will take {obj.Summary} to the depot walkthrough so we can reconcile the register with the labels.",
                        "jun.tanaka", "If a label changed, keep the old one in the history. It helps us match calibration evidence."),
                    _ => ("mateo.vega", $"I added {obj.Summary} to the next shift briefing with the current owner.",
                        "leo.moretti", "I will check with the depot before the briefing and flag anything that still needs a site visit.")
                }
            };
    }
}
