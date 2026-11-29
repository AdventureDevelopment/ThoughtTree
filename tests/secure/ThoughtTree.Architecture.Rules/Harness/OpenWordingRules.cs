using System.Text.RegularExpressions;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

/// <summary>The rules of an accepted ADR hold no phrase of eng/open-wording.txt (docs/adr/README.md, AGENTS.md section 2).</summary>
[Trait("Intent", "Secure")]
public sealed partial class OpenWordingRules
{
    private const string OpenWording = "eng/open-wording.txt";

    private const string SampleAdr = """
        # ADR-001: Sample
        id: ADR-001 · status: Accepted · kind: constraint
        Amends ADR-002 (for now); owner decision 2026-11-29.
        - **MUST** pad to the buckets of the next rule
          - **Term:** the text (unchanged from today's list)
        - The list is to be proposed
        - **MAY** keep the list
        verify:
        dotnet test   # the list for now
        why: the list was open for now
        """;

    [Fact]
    public void No_accepted_adr_rule_keeps_open_wording()
    {
        var phrases = OpenPhrases(Repository.ListedLines(OpenWording));
        var offenders = Repository.Files("docs/adr", "ADR-*.md")
            .Select(file => (Name: Repository.Relative(file), Lines: File.ReadAllLines(file)))
            .Where(adr => IsAccepted(adr.Lines))
            .SelectMany(adr => OpenWordingIn(adr.Lines, phrases).Select(finding => $"{adr.Name}:{finding}"))
            .ToList();

        offenders.ShouldBeEmpty($"an accepted rule says what holds; replace the wording listed in {OpenWording} (docs/adr/README.md)");
    }

    [Fact]
    public void Open_wording_is_found_in_every_line_of_a_rule_and_nowhere_else()
    {
        OpenWordingIn(SampleAdr.Split('\n'), OpenPhrases(["for now", "to be proposed", "today"]))
            .ShouldBe(["5: \"today\"", "6: \"to be proposed\""]);
    }

    [Theory]
    [InlineData("pad to the buckets For Now", true)]
    [InlineData("for nowhere", false)]
    [InlineData("todays", false)]
    public void Open_phrases_match_whole_words_ignoring_case(string line, bool found)
    {
        OpenPhrases(["for now", "today"]).IsMatch(line).ShouldBe(found);
    }

    [Theory]
    [InlineData("id: ADR-001 · status: Accepted · kind: constraint", true)]
    [InlineData("id: ADR-002 · status: Proposed · kind: bet", false)]
    [InlineData("id: ADR-003 · status: Superseded by ADR-004 · kind: constraint", false)]
    public void Only_accepted_adrs_are_checked(string header, bool accepted)
    {
        IsAccepted([header]).ShouldBe(accepted);
    }

    private static Regex OpenPhrases(IEnumerable<string> phrases) => WholeWords.Matching(phrases, RegexOptions.IgnoreCase);

    private static bool IsAccepted(IEnumerable<string> adr) => adr.Any(line => AcceptedStatus().IsMatch(line));

    private static IEnumerable<string> OpenWordingIn(IReadOnlyList<string> adr, Regex phrases) =>
        RuleLines(adr).SelectMany(line => phrases.Matches(line.Text).Select(match => $"{line.Number}: \"{match.Value}\""));

    private static IEnumerable<(int Number, string Text)> RuleLines(IReadOnlyList<string> adr) =>
        adr.Select((text, index) => (Number: index + 1, Text: text))
            .SkipWhile(line => !line.Text.StartsWith("- ", StringComparison.Ordinal))
            .TakeWhile(line => line.Text.Trim() != "verify:");

    [GeneratedRegex(@"^id: ADR-\d{3} · status: Accepted ·", RegexOptions.CultureInvariant)]
    private static partial Regex AcceptedStatus();
}
