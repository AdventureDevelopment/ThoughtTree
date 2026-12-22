using System.Text.RegularExpressions;
using ThoughtTree.Contracts.Formatting;
using ThoughtTree.Domain.Budgets.Support;

namespace ThoughtTree.Domain.Budgets.Formatting;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-052")]
public sealed class LongLineBudgets
{
    private const int CharactersPerSize = 10;

    [Theory]
    [InlineData("# a", " ")]
    [InlineData("# a ", "#")]
    [InlineData("#", " #")]
    public void A_long_line_is_checked_for_a_heading_in_about_linear_time(string start, string repeated) =>
        AssertLinear(MarkdownLines.Heading(), start, repeated);

    [Theory]
    [InlineData("", " ")]
    [InlineData("-", " ")]
    [InlineData("", "-")]
    [InlineData("", "- |")]
    public void A_long_line_is_checked_for_a_table_in_about_linear_time(string start, string repeated) =>
        AssertLinear(MarkdownLines.TableDelimiter(), start, repeated);

    private static void AssertLinear(Regex pattern, string start, string repeated) =>
        LinearGrowth.Assert(size =>
        {
            var line = start + string.Concat(Enumerable.Repeat(repeated, size * CharactersPerSize / repeated.Length)) + "x";
            return () => pattern.IsMatch(line);
        });
}
