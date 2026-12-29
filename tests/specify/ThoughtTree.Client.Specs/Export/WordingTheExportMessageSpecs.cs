using LambdaTale;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-063")]
public sealed class WordingTheExportMessageSpecs : IBringMessageExamples
{
    private static readonly ReadableFileName File = new("Ideas-UNENCRYPTED.md");

    private static readonly Dictionary<string, (ScreenMessage Message, string English, string German)> Messages = new()
    {
        ["one exported"] = (new ExportMessage(new(1), File), "Exported 1 thought as Ideas-UNENCRYPTED.md", "1 Gedanke als Ideas-UNENCRYPTED.md exportiert"),
        ["two exported"] = (new ExportMessage(new(2), File), "Exported 2 thoughts as Ideas-UNENCRYPTED.md", "2 Gedanken als Ideas-UNENCRYPTED.md exportiert"),
        ["not saved"] = (new NotSavedMessage(), "Couldn't save the file", "Die Datei konnte nicht gespeichert werden"),
    };

    public static TheoryData<string> Kinds => [.. Messages.Keys];

    public IReadOnlyList<ScreenMessage> Examples => [.. Messages.Values.Select(row => row.Message)];

    [Scenario]
    [MemberData(nameof(Kinds))]
    public void The_message_after_an_export_shows_in_its_words(string kind)
    {
        ScreenMessage message = default!;
        var shown = ("", "");

        "Given a message of this kind"
            .x(() => message = Messages[kind].Message);

        "When it shows in English and in German"
            .x(async () => shown = (await MessageOnThePage.TextOfAsync(message, "en"), await MessageOnThePage.TextOfAsync(message, "de")));

        "Then it has its words"
            .x(() => shown.ShouldBe((Messages[kind].English, Messages[kind].German)));
    }
}
