using LambdaTale;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;
using ThoughtTree.Testing.General;

namespace ThoughtTree.Client.Specs.General;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-063")]
public sealed class WordingEveryMessageSpecs
{
    private const string English = "";

    private const string German = "de";

    private static readonly string KeyOfOne = MessageTexts.KeyOf(PlantedMessage.Id, new(1));

    private static readonly string KeyOfMany = MessageTexts.KeyOf(PlantedMessage.Id, new(2));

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
        ["a message whose id no feature has texts for"] = (
            messages => messages with { Texts = [.. messages.Texts.Where(texts => texts.Id != PlantedMessage.Id)], Files = [.. messages.Files.Where(file => !IsPlanted(file))] },
            "'planted' is not in exactly one feature's texts"),
        ["a message whose id two features have texts for"] = (
            messages => messages with { Texts = [.. messages.Texts, MessageTexts.In<PlantedSheet>(PlantedMessage.Id)] },
            "'planted' is not in exactly one feature's texts"),
        ["a message without an English text"] = (
            messages => WithTexts(messages, English, texts => texts.Remove(KeyOfOne)),
            "'message.planted.one' has no text"),
        ["a message without a German text for many"] = (
            messages => WithTexts(messages, German, texts => texts.Remove(KeyOfMany)),
            "'message.planted.many' has no text in de"),
        ["a text left over"] = (
            messages => WithTexts(messages, English, texts => texts.Add("message.gone", "Gone")),
            "'message.gone' belongs to no message"),
        ["a text that asks for a value too many"] = (
            messages => WithTexts(messages, German, texts => texts[KeyOfMany] = "{0:N0} {1} {2}"),
            "'message.planted.many' does not ask for the values of its message in de"),
        ["a text that asks for a value too few"] = (
            messages => WithTexts(messages, English, texts => texts[KeyOfOne] = "{0}"),
            "'message.planted.one' does not ask for the values of its message"),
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
    public void A_new_message_with_its_words_and_an_example_lacks_nothing()
    {
        WordedMessages messages = default!;

        "When a feature brings a message that counts something, its texts and an example"
            .x(async () => messages = await WithAPlantedMessageAsync());

        "Then no message lacks anything"
            .x(() => messages.Problems().ShouldBeEmpty());
    }

    [Scenario]
    [InlineData(1, "message.planted.one")]
    [InlineData(2, "message.planted.many")]
    public void A_message_finds_its_text_by_its_id_and_its_count(int count, string key)
    {
        FeatureText text = default!;

        $"When the words are looked up for a message that counts {count}"
            .x(() => text = new MessageWordings([MessageTexts.In<WordingEveryMessageSpecs>(PlantedMessage.Id)], OlderWordings.All).Of(Planted(count)));

        "Then they are the text of its id with its values"
            .x(() => (text.Texts, text.Key, string.Join(", ", text.Values)).ShouldBe((typeof(WordingEveryMessageSpecs), key, $"{count}, plan.md")));
    }

    [Scenario]
    [MemberData(nameof(BreachNames))]
    public void A_mistake_in_the_words_of_a_message_is_found(string breach)
    {
        WordedMessages messages = default!;

        $"When the app has {breach}"
            .x(async () => messages = Breaches[breach].Plant(await WithAPlantedMessageAsync()));

        "Then this is found, and nothing else"
            .x(() => messages.Problems().ShouldBe([Breaches[breach].Found]));
    }

    private static PlantedMessage Planted(int count) => new(MessageValue.Of(new ItemCount(count)), MessageValue.Of(new MessageWords("plan.md")));

    private static async Task<WordedMessages> WithAPlantedMessageAsync()
    {
        var messages = await WordedMessages.OfTheAppAsync(OlderKinds);
        return messages with
        {
            Kinds = [.. messages.Kinds, typeof(PlantedMessage)],
            Examples = [.. messages.Examples, Planted(1)],
            Texts = [.. messages.Texts, MessageTexts.In<WordingEveryMessageSpecs>(PlantedMessage.Id)],
            Files = [.. messages.Files, PlantedFile(English), PlantedFile(German)],
        };
    }

    private static TextsFile PlantedFile(string language) =>
        new(typeof(WordingEveryMessageSpecs).FullName!, language, new Dictionary<string, string> { [KeyOfOne] = "{0} as {1}", [KeyOfMany] = "{0:N0} as {1}" });

    private static bool IsPlanted(TextsFile file) => file.Name == typeof(WordingEveryMessageSpecs).FullName;

    private static WordedMessages WithTexts(WordedMessages messages, string language, Action<Dictionary<string, string>> change)
    {
        var planted = messages.Files.Single(file => IsPlanted(file) && file.Language == language);
        var texts = new Dictionary<string, string>(planted.Texts);
        change(texts);
        return messages with { Files = [.. messages.Files.Except([planted]), planted with { Texts = texts }] };
    }
}
