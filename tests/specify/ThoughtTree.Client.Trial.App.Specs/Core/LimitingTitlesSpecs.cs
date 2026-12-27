using LambdaTale;
using ThoughtTree.Client.Trial.App.Specs.Support;

namespace ThoughtTree.Client.Trial.App.Specs.Core;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-087")]
public sealed class LimitingTitlesSpecs
{
    private const int Longest = 1_000;

    private const string LetterInTwoParts = "e\u0301";

    private const string Emoji = "🌳";

    private Writer user = default!;

    [Background]
    public void Background() =>
        "Given the title of 'Paper' is open"
            .x(async () =>
            {
                this.user = await Writer.Of("Paper");
                this.user.Open("Paper");
            });

    [Scenario]
    public void A_longer_paste_is_cut_at_the_limit()
    {
        "When the user pastes 1,500 characters and leaves the line"
            .x(() => this.PasteAndLeave(new string('a', 1_500)));

        "Then the title holds the first 1,000"
            .x(() => this.Title().ShouldBe(new string('a', Longest)));
    }

    [Scenario]
    public void A_character_typed_into_a_full_title_is_not_taken_and_the_end_stays()
    {
        var full = new string('a', Longest - 1) + "z";

        "Given a title of 1,000 characters that ends with 'z'"
            .x(() => this.user.Type(full));

        "When the user types 'x' at the start and leaves the line"
            .x(() => this.PasteAndLeave("x" + full));

        "Then the title is as it was"
            .x(() => this.Title().ShouldBe(full));
    }

    [Scenario]
    [InlineData(LetterInTwoParts)]
    [InlineData(Emoji)]
    public void A_character_made_of_several_units_counts_once(string character)
    {
        "When the user pastes it 1,001 times and leaves the line"
            .x(() => this.PasteAndLeave(string.Concat(Enumerable.Repeat(character, Longest + 1))));

        "Then the title holds it 1,000 times"
            .x(() => this.Title().EnumerateRunes().Count().ShouldBe(Longest));
    }

    [Scenario]
    public void A_title_entered_with_Enter_is_cut_too()
    {
        "When the user enters 1,500 characters with a line break at the end"
            .x(() => this.user.Type(new string('a', 1_500) + "\n"));

        "Then no title in the tree is longer than 1,000"
            .x(() => this.user.Tree.Tree.AllItems.Max(item => item.Title.Text.Length).ShouldBe(Longest));
    }

    private void PasteAndLeave(string text)
    {
        this.user.Type(text);
        this.user.Leave();
    }

    private string Title() => this.user.Tree.Tree.AllItems.Single().Title.Text;
}
