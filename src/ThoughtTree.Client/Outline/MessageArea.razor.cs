using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Parts.Message;
using ThoughtTree.Client.Diagnostics;
using ThoughtTree.Client.Export;
using ThoughtTree.Client.Import;

namespace ThoughtTree.Client.Outline;

public sealed partial class MessageArea : IScreenMessageVisitor<string>
{
    [Inject]
    private MessageDisplay Display { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    [Inject]
    private IStringLocalizer<ExportTexts> ExportWords { get; set; } = default!;

    [Inject]
    private IStringLocalizer<ImportTexts> ImportWords { get; set; } = default!;

    [Inject]
    private IStringLocalizer<AppLogTexts> AppLogWords { get; set; } = default!;

    private bool ShowsMessage => this.Display.Message is not null;

    private string MessageText => this.Display.Message?.Accept(this) ?? "";

    public string Visit(CaptureMessage message) =>
        this.Texts[OutlineTexts.CapturedKeyOf(message.Captured), message.Captured.Value, message.Inbox.Text];

    public string Visit(MoveMessage message) => this.Texts[OutlineTexts.MovedTo, message.Target.Text];

    public string Visit(ExportMessage message) =>
        this.ExportWords[ExportTexts.ExportedKeyOf(message.Exported), message.Exported.Value, message.File.Text];

    public string Visit(NotSavedMessage message) => this.ExportWords[ExportTexts.NotSaved];

    public string Visit(LogCopiedMessage message) => this.AppLogWords[AppLogTexts.Copied];

    public string Visit(ImportMessage message)
    {
        var words = this.ImportWords[message.Imported.OneOrMany(ImportTexts.ImportedOne, ImportTexts.ImportedMany), message.Imported.Value, message.Into.Text];
        return message.Report switch
        {
            ReportKept.NoReport => words,
            ReportKept.InTheBranch => this.ImportWords[ImportTexts.WithReport, words.Value],
        };
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        this.SubscribeToAction<IAppEvent>(this.DrawAgain);
    }

    private void DrawAgain(IAppEvent happened) => this.StateHasChanged();
}
