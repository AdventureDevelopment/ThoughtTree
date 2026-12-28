using Fluxor;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Export;

namespace ThoughtTree.Client.Export;

public sealed partial class ExportSheetView
{
    [Inject]
    private ExportDisplay Display { get; set; } = default!;

    [Inject]
    private BranchFiles Files { get; set; } = default!;

    [Inject]
    private IDispatcher AppStore { get; set; } = default!;

    [Inject]
    private IStringLocalizer<ExportTexts> Texts { get; set; } = default!;

    private bool IsOpen => this.Display.Sheet is not null;

    private ExportSheet Sheet => this.Display.Sheet!;

    private string Title => this.Texts[ExportTexts.TitleKeyOf(this.Sheet.Items), this.Sheet.Subject.Text, this.Sheet.Items.Value];

    private bool ShowsBriefWarning => this.Sheet.Warning is ExportWarning.Brief or ExportWarning.BriefExplained;

    private bool ShowsFullWarning => this.Sheet.Warning is not ExportWarning.Brief;

    private bool AsksForATick => this.Sheet.Warning is ExportWarning.FullUnread or ExportWarning.FullRead;

    private bool IsTicked => this.Sheet.Warning is ExportWarning.FullRead;

    private string AriaExplained => this.ShowsFullWarning ? Aria.True : Aria.False;

    private string AriaDisabled => this.Sheet.MayExport() ? Aria.False : Aria.True;

    private static string NameKeyOf(FormatChoice format) => format switch
    {
        FormatChoice.Markdown => ExportTexts.Markdown,
        FormatChoice.Opml => ExportTexts.Opml,
    };

    private static string PurposeKeyOf(FormatChoice format) => format switch
    {
        FormatChoice.Markdown => ExportTexts.MarkdownDetail,
        FormatChoice.Opml => ExportTexts.OpmlDetail,
    };

    private string DetailKeyOf(FormatChoice format) => format == this.Sheet.LastFormat ? ExportTexts.AsLastTime : PurposeKeyOf(format);

    private bool IsChosen(FormatChoice format) => format == this.Sheet.Format;

    private void Choose(FormatChoice format) => this.AppStore.Dispatch(new ChooseFormat(format));

    private void Tick() => this.AppStore.Dispatch(new ConfirmWarning());

    private void Explain() => this.AppStore.Dispatch(new ExplainWarning());
}
