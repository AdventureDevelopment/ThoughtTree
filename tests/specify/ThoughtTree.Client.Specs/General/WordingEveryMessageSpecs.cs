using LambdaTale;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Specs.Support;
using ThoughtTree.Testing.General;

namespace ThoughtTree.Client.Specs.General;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-063")]
public sealed class WordingEveryMessageSpecs
{
    private static readonly IReadOnlyList<Type> OlderKinds =
        [typeof(CaptureMessage), typeof(MoveMessage), typeof(LogCopiedMessage), typeof(ImportMessage), typeof(ExportMessage), typeof(NotSavedMessage)];

    private static readonly Dictionary<string, (Func<WordedMessages, WordedMessages> Plant, string Found)> Breaches = new()
    {
        ["a message without an example"] = (
            messages => messages with { Examples = [.. messages.Examples.Where(example => example.GetType() != typeof(MoveMessage))] },
            "MoveMessage has no example"),
        ["a new message that takes the older way"] = (
            messages => messages with { Kinds = [.. messages.Kinds, typeof(PlantedOlderMessage)], Examples = [.. messages.Examples, new PlantedOlderMessage()] },
            "PlantedOlderMessage takes the older way"),
        ["an older message that is gone"] = (
            messages => messages with { Kinds = [.. messages.Kinds.Where(kind => kind != typeof(MoveMessage))] },
            "MoveMessage is no older message any more"),
        ["an older message without a wording"] = (
            messages => messages with { OlderWordings = [.. messages.OlderWordings.Where(wording => wording.Message != typeof(MoveMessage))] },
            "MoveMessage has not exactly one wording"),
        ["an older message with two wordings"] = (
            messages => messages with { OlderWordings = [.. messages.OlderWordings, MessageWording.For<MoveMessage>(_ => default!)] },
            "MoveMessage has not exactly one wording"),
    };

    public static TheoryData<string> BreachNames => [.. Breaches.Keys];

    [Scenario]
    public void Every_message_has_its_words_and_an_example()
    {
        WordedMessages messages = default!;

        "When the app is put together"
            .x(async () => messages = await WordedMessages.OfTheAppAsync(OlderKinds));

        "Then no message lacks anything"
            .x(() => messages.Problems().ShouldBeEmpty());
    }

    [Scenario]
    [MemberData(nameof(BreachNames))]
    public void A_mistake_in_the_words_of_a_message_is_found(string breach)
    {
        WordedMessages messages = default!;

        $"When the app has {breach}"
            .x(async () => messages = Breaches[breach].Plant(await WordedMessages.OfTheAppAsync(OlderKinds)));

        "Then this is found, and nothing else"
            .x(() => messages.Problems().ShouldBe([Breaches[breach].Found]));
    }
}
