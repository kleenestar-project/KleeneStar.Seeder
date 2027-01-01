using KleeneStar.Core.WebControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using WebExpress.WebUI.WebEditor;

namespace KleeneStar.Seeder
{
    /// <summary>
    /// Writes the authored texts of the demo as the documents the prose editor stores.
    /// </summary>
    public static partial class DemoSeeder
    {
        /// <summary>
        /// The width a photograph is shown in inside a comment.
        /// </summary>
        private const int CommentPictureWidth = 320;

        /// <summary>
        /// Matches what stands out in a line: bold, italic and code runs, and links.
        /// </summary>
        [GeneratedRegex(@"\*\*(?<bold>[^*]+)\*\*|\*(?<italic>[^*]+)\*|`(?<code>[^`]+)`|\[(?<text>[^\]]+)\]\((?<href>[^)]+)\)")]
        private static partial Regex RunRegex();

        /// <summary>
        /// Matches a line that is a picture.
        /// </summary>
        [GeneratedRegex(@"^!\[(?<alt>[^\]]*)\]\((?<src>[^)]+)\)$")]
        private static partial Regex PictureRegex();

        /// <summary>
        /// Writes an authored text as an editor document. Every line is a block: <c>#</c> starts a
        /// heading, <c>-</c> a list entry, <c>&gt;</c> a quotation, <c>![alt](address)</c> is a
        /// picture and everything else a paragraph.
        /// </summary>
        /// <param name="text">The authored text.</param>
        /// <param name="picture">A picture the document starts with, or null.</param>
        /// <returns>The serialized editor document.</returns>
        private static string SeedDocument(string text, JsonNode picture = null)
        {
            var document = new ProseDocument();
            var entries = new List<IEnumerable<JsonNode>>();

            void Flush()
            {
                if (entries.Count > 0)
                {
                    document.List(false, entries);
                    entries = [];
                }
            }

            if (picture is not null)
            {
                document.Paragraph(picture);
            }

            foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                if (line.StartsWith("- ", StringComparison.Ordinal))
                {
                    entries.Add(SeedRuns(line[2..]));

                    continue;
                }

                Flush();

                if (line.StartsWith("# ", StringComparison.Ordinal))
                {
                    document.Heading(line[2..]);
                }
                else if (line.StartsWith("> ", StringComparison.Ordinal))
                {
                    document.Quote(SeedRuns(line[2..]));
                }
                else if (PictureRegex().Match(line) is { Success: true } match)
                {
                    document.Paragraph(ProseDocument.Image(match.Groups["src"].Value, match.Groups["alt"].Value, CommentPictureWidth));
                }
                else
                {
                    document.Paragraph(SeedRuns(line));
                }
            }

            Flush();

            return document.ToString();
        }

        /// <summary>
        /// Splits a line into its runs of text.
        /// </summary>
        /// <param name="line">The line.</param>
        /// <returns>The runs.</returns>
        private static List<JsonNode> SeedRuns(string line)
        {
            var runs = new List<JsonNode>();
            var position = 0;

            foreach (Match match in RunRegex().Matches(line))
            {
                if (match.Index > position)
                {
                    runs.Add(ProseDocument.Text(line[position..match.Index]));
                }

                var mark = new[] { "bold", "italic", "code" }.FirstOrDefault(x => match.Groups[x].Success);

                runs.Add(mark is null
                    ? ProseDocument.Link(match.Groups["text"].Value, match.Groups["href"].Value)
                    : ProseDocument.Text(match.Groups[mark].Value, mark));
                position = match.Index + match.Length;
            }

            if (position < line.Length)
            {
                runs.Add(ProseDocument.Text(line[position..]));
            }

            return runs;
        }

        /// <summary>
        /// Reduces a stored text to its words and pictures, so a text an earlier version seeded as
        /// markup is recognised by the document written today.
        /// </summary>
        /// <param name="stored">The stored text.</param>
        /// <returns>The words and the addresses of the pictures.</returns>
        private static string SeedContentKey(string stored)
        {
            if (string.IsNullOrWhiteSpace(stored))
            {
                return string.Empty;
            }

            var document = stored.StartsWith('<') ? EditorState.FromHtml(stored) : stored;

            return Regex.Replace(ProseText.ToPlainText(document), @"\s+", " ").Trim() + "\n" + string.Join('\n', ProseText.Images(document));
        }

        /// <summary>
        /// Decides whether a stored text still says what the demo wrote.
        /// </summary>
        /// <param name="stored">The stored text.</param>
        /// <param name="seeded">The text of the demo.</param>
        /// <returns>True when words and pictures agree.</returns>
        private static bool SameSeedContent(string stored, string seeded)
        {
            return string.Equals(stored, seeded, StringComparison.Ordinal)
                || string.Equals(SeedContentKey(stored), SeedContentKey(seeded), StringComparison.Ordinal);
        }
    }
}
