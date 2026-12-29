using LambdaTale;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-063")]
public sealed class WordingMessagesSpecs : IBringMessageExamples
{
    private static readonly TitleText Ideas = new("Ideas");

    private static readonly Dictionary<string, (ScreenMessage Message, string English, string German)> Messages = new()
    {
        ["one captured"] = (new CaptureMessage(new(1), new("Inbox")), "1 thought captured in Inbox", "1 Gedanke in „Inbox“ festgehalten"),
        ["two captured"] = (new CaptureMessage(new(2), new("Inbox")), "2 thoughts captured in Inbox", "2 Gedanken in „Inbox“ festgehalten"),
        ["moved"] = (new MoveMessage(Ideas), "Moved to ‘Ideas’", "Verschoben nach ‘Ideas’"),
        ["one imported"] = (new ImportMessage(new(1), Ideas, ReportKept.NoReport), "Imported 1 thought into ‘Ideas’", "1 Gedanke in „Ideas“ importiert"),
        ["many imported"] = (new ImportMessage(new(1200), Ideas, ReportKept.NoReport), "Imported 1,200 thoughts into ‘Ideas’", "1.200 Gedanken in „Ideas“ importiert"),
        ["imported with a report"] = (new ImportMessage(new(2), Ideas, ReportKept.InTheBranch), "Imported 2 thoughts into ‘Ideas’, with an import report", "2 Gedanken in „Ideas“ importiert, mit einem Importbericht"),
        ["log copied"] = (new LogCopiedMessage(), "Copied. Nothing was sent.", "Kopiert. Nichts wurde gesendet."),
    };

    public static TheoryData<string> Kinds => [.. Messages.Keys];

    public IReadOnlyList<ScreenMessage> Examples => [.. Messages.Values.Select(row => row.Message)];

    [Scenario]
    [MemberData(nameof(Kinds))]
    public void A_message_shows_in_the_words_of_its_kind(string kind)
    {
        ScreenMessage message = default!;
        var shown = ("", "");

        "Given a message of this kind"
            .x(() => message = Messages[kind].Message);

        "When it shows in English and in German"
            .x(async () => shown = (await MessageOnThePage.TextOfAsync(message, "en"), await MessageOnThePage.TextOfAsync(message, "de")));

        "Then it has the words of its kind"
            .x(() => shown.ShouldBe((Messages[kind].English, Messages[kind].German)));
    }
}
