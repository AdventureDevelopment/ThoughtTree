using System.Text.RegularExpressions;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Domain.Budgets.Support;

namespace ThoughtTree.Domain.Budgets.Formatting;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-052")]
public sealed partial class LongLineBudgets
{
    [Theory]
    [InlineData("# a", " ")]
    [InlineData("# a ", "#")]
    [InlineData("#", " #")]
    public void A_long_line_is_checked_for_a_heading_in_about_linear_time(string start, string repeated) =>
        LineLengthGrowth.Assert(MarkdownLines.Heading(), start, repeated);

    [Theory]
    [InlineData("", " ")]
    [InlineData("-", " ")]
    [InlineData("", "-")]
    [InlineData("", "- |")]
    public void A_long_line_is_checked_for_a_table_in_about_linear_time(string start, string repeated) =>
        LineLengthGrowth.Assert(MarkdownLines.TableDelimiter(), start, repeated);

    [Theory]
    [InlineData("# a", " ")]
    public void A_heading_pattern_that_takes_quadratic_time_fails(string start, string repeated) =>
        Should.Throw<ShouldAssertException>(() => LineLengthGrowth.Assert(QuadraticHeading(), start, repeated)).Message.ShouldContain(LineLengthGrowth.OneLongLine);

    [Theory]
    [InlineData("", " ")]
    [InlineData("-", " ")]
    public void A_table_pattern_that_takes_quadratic_time_fails(string start, string repeated) =>
        Should.Throw<ShouldAssertException>(() => LineLengthGrowth.Assert(QuadraticTableDelimiter(), start, repeated)).Message.ShouldContain(LineLengthGrowth.OneLongLine);

    [GeneratedRegex(@"^ {0,3}(?<marker>#{1,6})(?:[ \t]+(?<content>.*?))?(?:[ \t]+#+)?[ \t]*$")]
    private static partial Regex QuadraticHeading();

    [GeneratedRegex(@"^ *\|?(?: *:?-+:? *\|)* *:?-+:? *\|? *$")]
    private static partial Regex QuadraticTableDelimiter();
}
