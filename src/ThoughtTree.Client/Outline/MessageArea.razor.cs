using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Export;
using ThoughtTree.Client.Import;

namespace ThoughtTree.Client.Outline;

public sealed partial class MessageArea
{
    [Parameter]
    [EditorRequired]
    public ScreenMessage? Message { get; set; }

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    [Inject]
    private IStringLocalizer<ExportTexts> ExportWords { get; set; } = default!;

    [Inject]
    private IStringLocalizer<ImportTexts> ImportWords { get; set; } = default!;

    private bool ShowsMessage => this.Message is not null;

    private string MessageText => this.Message?.TextOf(this.CapturedText, this.MovedText, this.ExportedText, () => this.ExportWords[ExportTexts.NotSaved], this.ImportedText) ?? "";

    private string CapturedText(CaptureMessage message) =>
        this.Texts[OutlineTexts.CapturedKeyOf(message.Captured), message.Captured.Value, message.Inbox.Text];

    private string MovedText(MoveMessage message) => this.Texts[OutlineTexts.MovedTo, message.Target.Text];

    private string ExportedText(ExportMessage message) =>
        this.ExportWords[ExportTexts.ExportedKeyOf(message.Exported), message.Exported.Value, message.File.Text];

    private string ImportedText(ImportMessage message)
    {
        var words = this.ImportWords[message.Imported.OneOrMany(ImportTexts.ImportedOne, ImportTexts.ImportedMany), message.Imported.Value, message.Into.Text];
        return message.Report switch
        {
            ReportKept.NoReport => words,
            ReportKept.InTheBranch => this.ImportWords[ImportTexts.WithReport, words.Value],
        };
    }
}
