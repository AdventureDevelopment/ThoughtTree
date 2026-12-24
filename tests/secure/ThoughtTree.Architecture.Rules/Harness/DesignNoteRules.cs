using System.Globalization;
using ThoughtTree.Architecture.Rules.Support;

namespace ThoughtTree.Architecture.Rules.Harness;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-097")]
public sealed class DesignNoteRules
{
    private const int MostWords = 1_000;

    private const string Folder = "docs/design";

    private const string Guide = "README.md";

    private const string DateInTheName = "yyyy-MM-dd";

    private static readonly DateOnly LastDayWithoutTheLimit = new(2026, 12, 24);

    [Fact]
    public void No_design_note_written_since_the_limit_is_longer() =>
        Repository.Files(Folder, "*.md").Where(file => Path.GetFileName(file) != Guide)
            .Where(file => IsTooLong(Path.GetFileName(file), File.ReadAllText(file)))
            .Select(Repository.Relative)
            .ShouldBeEmpty($"keep it to {MostWords:N0} words and move details into the specs ({Folder}/{Guide})");

    [Theory]
    [InlineData("2026-12-25-later.md", 1_001, true)]
    [InlineData("2026-12-25-later.md", 1_000, false)]
    [InlineData("2026-12-24-earlier.md", 1_001, false)]
    [InlineData("undated.md", 1_001, true)]
    public void A_later_or_undated_text_over_the_limit_is_found(string name, int words, bool expected) =>
        IsTooLong(name, string.Join("\n", Enumerable.Repeat("a word", words / 2)) + (words % 2 == 0 ? "" : " more")).ShouldBe(expected);

    private static bool IsTooLong(string name, string text) => HasTheLimit(name) && text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length > MostWords;

    private static bool HasTheLimit(string name) =>
        !DateOnly.TryParseExact(name.AsSpan(0, Math.Min(name.Length, DateInTheName.Length)), DateInTheName, CultureInfo.InvariantCulture, DateTimeStyles.None, out var written)
        || written > LastDayWithoutTheLimit;
}
