using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Domain.Budgets.Export;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-052")]
public sealed class DeepDocumentBudgets
{
    private const int Depth = 800;

    private const int Lines = 2_000;

    private const int Rounds = 5;

    private const double MostTimeAgainstPlainText = 5;

    private const string PropertyBlock = "---\nthoughttree-document: 1\n---\n";

    private const string ListMarker = "<!-- thoughts -->";

    private const string ListItem = "- a";

    [Theory]
    [InlineData("a")]
    [InlineData("   - a")]
    public void The_lines_of_a_deep_item_are_read_about_as_fast_as_the_same_text_without_levels(string line)
    {
        var deep = DocumentWith(string.Concat(Enumerable.Repeat(line + "\n", Lines)));
        var plain = deep.Replace(ListMarker, "", StringComparison.Ordinal).Replace(ListItem, "a", StringComparison.Ordinal);

        var (inLevels, asPlainText) = (FastestReading(deep), FastestReading(plain));

        (inLevels / asPlainText).ShouldBeLessThan(
            MostTimeAgainstPlainText,
            $"{Lines:N0} lines at depth {Depth}: {inLevels:F1} ms; as plain text: {asPlainText:F1} ms");
    }

    private static string DocumentWith(string deepestLines)
    {
        var headings = Enumerable.Range(1, 6).Select(level => new string('#', level) + " a\n");
        var lists = Enumerable.Range(0, Depth).Select(level => new string(' ', 2 * level)).Select(indent => $"{indent}{ListMarker}\n{indent}{ListItem}\n");
        return PropertyBlock + string.Concat(headings) + string.Concat(lists) + deepestLines;
    }

    private static double FastestReading(string text) => Enumerable.Range(0, Rounds).Min(_ => TimeToRead(text));

    private static double TimeToRead(string text)
    {
        var start = TimeProvider.System.GetTimestamp();
        GC.KeepAlive(ReadableDocument.Reading(text).ReadToTheEnd());
        return TimeProvider.System.GetElapsedTime(start).TotalMilliseconds;
    }
}
