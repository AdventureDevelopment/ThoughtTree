using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Diagnostics;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Import;

namespace ThoughtTree.Client.Outline;

public static class OlderWordings
{
    public static IReadOnlyList<MessageWording> All { get; } =
    [
        MessageWording.For<CaptureMessage>(message => FeatureText.Of<OutlineTexts>(OutlineTexts.CapturedKeyOf(message.Captured), message.Captured.Value, message.Inbox.Text)),
        MessageWording.For<MoveMessage>(message => FeatureText.Of<OutlineTexts>(OutlineTexts.MovedTo, message.Target.Text)),
        MessageWording.For<LogCopiedMessage>(_ => FeatureText.Of<AppLogTexts>(AppLogTexts.Copied)),
        MessageWording.For<ImportMessage>(OfAnImport),
    ];

    private static FeatureText OfAnImport(ImportMessage message)
    {
        var words = FeatureText.Of<ImportTexts>(message.Imported.OneOrMany(ImportTexts.ImportedOne, ImportTexts.ImportedMany), message.Imported.Value, message.Into.Text);
        return message.Report switch
        {
            ReportKept.NoReport => words,
            ReportKept.InTheBranch => FeatureText.Of<ImportTexts>(ImportTexts.WithReport, words),
        };
    }
}
