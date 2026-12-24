using LambdaTale;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-087")]
public sealed class MeasuringTextSpecs
{
    [Scenario]
    public void A_text_is_as_long_as_its_code_points_after_normalisation()
    {
        IReadOnlyList<int> lengths = [];

        "When 'Café' with a combining accent, and an inbox tray followed by a line break and 'a', are measured"
            .x(() => lengths = [TextLength.Of(new Title("Cafe\u0301").Text).Characters, TextLength.Of(new Note("\U0001F4E5\r\na").Text).Characters]);

        "Then the accent counts with its letter, and the tray and the line break count one each"
            .x(() => lengths.ShouldBe([4, 3]));
    }

    [Scenario]
    public void A_title_holds_1000_and_a_note_50000_characters()
    {
        (int Title, int Note) longest = default;

        "When the longest title and note are asked for"
            .x(() => longest = (Title.Longest.Characters, Note.Longest.Characters));

        "Then they are the limits of stored text"
            .x(() => longest.ShouldBe((1_000, 50_000)));
    }

    [Scenario]
    [InlineData(999, false)]
    [InlineData(1_000, false)]
    [InlineData(1_001, true)]
    public void A_title_is_too_long_from_the_first_character_over_the_limit(int characters, bool isTooLong)
    {
        var exceeds = !isTooLong;

        $"When a title of {characters} characters is measured against the limit"
            .x(() => exceeds = TextLength.Of(new Title(new string('a', characters)).Text).Exceeds(Title.Longest));

        "Then it is too long only beyond it"
            .x(() => exceeds.ShouldBe(isTooLong));
    }

    [Scenario]
    [Trait("ADR", "ADR-052")]
    public void D_204_The_deepest_level_is_the_100th()
    {
        var levels = 0;

        "When the levels from the top to the deepest are counted"
            .x(() =>
            {
                var depth = Depth.TopLevel;
                for (levels = 1; depth != Depth.Deepest && levels < 1_000; levels++)
                {
                    depth = depth.Below();
                }
            });

        "Then there are 100"
            .x(() => levels.ShouldBe(100));
    }
}
