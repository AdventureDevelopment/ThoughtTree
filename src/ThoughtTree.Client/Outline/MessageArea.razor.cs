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
using ThoughtTree.Client.General;
using ThoughtTree.Client.Import;

namespace ThoughtTree.Client.Outline;

public sealed partial class MessageArea : IScreenMessageVisitor<string>
{
    [Inject]
    private MessageDisplay Display { get; set; } = default!;

    [Inject]
    private IStringLocalizer<OutlineTexts> Texts { get; set; } = default!;

    [Inject]
    private MessageWordings Wordings { get; set; } = default!;

    [Inject]
    private IStringLocalizer<ImportTexts> ImportWords { get; set; } = default!;

    [Inject]
    private IStringLocalizer<AppLogTexts> AppLogWords { get; set; } = default!;

    private bool ShowsMessage => this.Display.Message is not null;

    private FeatureText? Brought => this.Display.Message is { } message ? this.Wordings.Find(message) : null;

    private RenderFragment? BroughtText => this.Brought is { } text ? builder =>
    {
        builder.OpenComponent<FeatureTextView>(0);
        builder.AddComponentParameter(1, nameof(FeatureTextView.Text), text);
        builder.CloseComponent();
    }
    : null;

    private string OlderText => this.Brought is null ? this.Display.Message?.Accept(this) ?? "" : "";

    public string Visit(CaptureMessage message) =>
        this.Texts[OutlineTexts.CapturedKeyOf(message.Captured), message.Captured.Value, message.Inbox.Text];

    public string Visit(MoveMessage message) => this.Texts[OutlineTexts.MovedTo, message.Target.Text];

    public string Visit(ExportMessage message) => "";

    public string Visit(NotSavedMessage message) => "";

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
}
