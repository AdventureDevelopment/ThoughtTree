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
            .x(() => lengths = [new Title("Cafe\u0301").Length().Characters, new Note("\U0001F4E5\r\na").Length().Characters]);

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
}
