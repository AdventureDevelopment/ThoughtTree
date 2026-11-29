using System.Globalization;
using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

/// <summary>Pointers in the docs lead to a work queue entry that exists, and accepted ADR rules hold no open wording (AGENTS.md section 4).</summary>
[Trait("Intent", "Secure")]
public sealed partial class DocPointerRules
{
    private const string Queue = "docs/plan/next-work.md";
    private const string OpenWording = "eng/open-wording.txt";
    private const string Reviews = "docs/reviews/";

    [Fact]
    public void Every_named_queue_entry_exists()
    {
        var titles = QueueTitlesIn(File.ReadAllText(Repository.PathOf(Queue))).ToHashSet(StringComparer.Ordinal);
        var stale = PointingDocs()
            .SelectMany(file => NumberedLines(file).SelectMany(line => NamedEntriesIn(line.Text).Select(title => (line.Where, Entry: title))))
            .Where(pointer => !titles.Contains(pointer.Entry))
            .Select(pointer => $"{pointer.Where}: \"{pointer.Entry}\"")
            .ToList();

        stale.ShouldBeEmpty($"point to an entry of {Queue} that exists, or name the former entry without the pointer");
    }

    [Fact]
    public void Every_entry_number_inside_the_queue_exists()
    {
        var text = File.ReadAllText(Repository.PathOf(Queue));
        var last = QueueTitlesIn(text).Count();
        var beyond = EntryNumbersIn(text).Where(number => number < 1 || number > last).ToList();

        beyond.ShouldBeEmpty($"{Queue} has {last} entries; renumber the pointers");
    }

    [Fact]
    public void No_accepted_adr_rule_keeps_open_wording()
    {
        var phrases = EntriesOf(OpenWording).ToList();
        var offenders = Repository.Files("docs/adr", "ADR-*.md")
            .Where(file => IsAccepted(File.ReadAllText(file)))
            .SelectMany(NumberedLines)
            .Where(line => IsRuleLine(line.Text))
            .SelectMany(line => OpenPhrasesIn(line.Text, phrases).Select(phrase => $"{line.Where}: \"{phrase}\""))
            .ToList();

        offenders.ShouldBeEmpty($"an accepted rule says what holds; replace the wording listed in {OpenWording} (docs/adr/README.md)");
    }

    [Theory]
    [InlineData("see `docs/plan/next-work.md`, item \"Spike 2: replay\" (owner)", "Spike 2: replay")]
    [InlineData("see docs/plan/next-work.md, item \"Spike 2: replay\"", "Spike 2: replay")]
    [InlineData("see next-work.md item \"Spike 2: replay\"", "Spike 2: replay")]
    public void Named_entries_are_found(string line, string title)
    {
        NamedEntriesIn(line).ShouldBe([title]);
    }

    [Theory]
    [InlineData("former next-work entry \"Spike 2: replay\"")]
    [InlineData("see `docs/plan/next-work.md` (owner)")]
    public void Text_without_a_named_entry_passes(string line)
    {
        NamedEntriesIn(line).ShouldBeEmpty();
    }

    [Fact]
    public void Queue_titles_are_the_bold_text_after_the_number()
    {
        QueueTitlesIn("1. **First step** (owner): text with **bold**\n   more\n12. **Twelfth step**: text\n")
            .ShouldBe(["First step", "Twelfth step"]);
    }

    [Fact]
    public void Entry_numbers_are_found_in_queue_text()
    {
        EntryNumbersIn("before the wrapper (item 7), after items 2 and 3; 4 items in all").ShouldBe([7, 2]);
    }

    [Theory]
    [InlineData("- **MUST** pad to the buckets for now", true)]
    [InlineData("- **SHOULD** keep a list; a smaller one is To Be Proposed", true)]
    [InlineData("- **MUST** pad to the buckets of the next rule", false)]
    [InlineData("why: the list was open for now", false)]
    public void Open_wording_is_found_in_rule_lines_only(string line, bool found)
    {
        (IsRuleLine(line) && OpenPhrasesIn(line, ["for now", "to be proposed"]).Any()).ShouldBe(found);
    }

    [Theory]
    [InlineData("id: ADR-001 · status: Accepted · kind: constraint", true)]
    [InlineData("id: ADR-002 · status: Proposed · kind: bet", false)]
    [InlineData("id: ADR-003 · status: Superseded by ADR-004 · kind: constraint", false)]
    public void Only_accepted_adrs_are_checked(string header, bool accepted)
    {
        IsAccepted(header).ShouldBe(accepted);
    }

    private static IEnumerable<string> PointingDocs() =>
        Repository.Files("docs", "*.md")
            .Where(file => !Repository.Relative(file).StartsWith(Reviews, StringComparison.Ordinal))
            .Append(Repository.PathOf("AGENTS.md"))
            .Append(Repository.PathOf("README.md"));

    private static IEnumerable<(string Where, string Text)> NumberedLines(string file) =>
        File.ReadLines(file).Select((text, index) => ($"{Repository.Relative(file)}:{index + 1}", text));

    private static IEnumerable<string> NamedEntriesIn(string line) =>
        NamedEntry().Matches(line).Select(match => match.Groups["title"].Value);

    private static IEnumerable<string> QueueTitlesIn(string queue) =>
        QueueTitle().Matches(queue).Select(match => match.Groups["title"].Value);

    private static IEnumerable<int> EntryNumbersIn(string queue) =>
        EntryNumber().Matches(queue).Select(match => int.Parse(match.Groups["number"].Value, CultureInfo.InvariantCulture));

    private static bool IsAccepted(string adr) => AcceptedStatus().IsMatch(adr);

    private static bool IsRuleLine(string line) => RuleLine().IsMatch(line);

    private static IEnumerable<string> OpenPhrasesIn(string line, IEnumerable<string> phrases) =>
        phrases.Where(phrase => line.Contains(phrase, StringComparison.OrdinalIgnoreCase));

    private static IEnumerable<string> EntriesOf(string list) =>
        File.ReadAllLines(Repository.PathOf(list)).Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#'));

    [GeneratedRegex(@"next-work\.md`?,? item ""(?<title>[^""]+)""", RegexOptions.CultureInvariant)]
    private static partial Regex NamedEntry();

    [GeneratedRegex(@"^\d+\. \*\*(?<title>[^*]+)\*\*", RegexOptions.Multiline | RegexOptions.CultureInvariant)]
    private static partial Regex QueueTitle();

    [GeneratedRegex(@"\bitems? (?<number>\d+)\b", RegexOptions.CultureInvariant)]
    private static partial Regex EntryNumber();

    [GeneratedRegex(@"^id: ADR-\d{3} · status: Accepted ·", RegexOptions.Multiline | RegexOptions.CultureInvariant)]
    private static partial Regex AcceptedStatus();

    [GeneratedRegex(@"^\s*- \*\*(MUST|SHOULD|MAY)", RegexOptions.CultureInvariant)]
    private static partial Regex RuleLine();
}
