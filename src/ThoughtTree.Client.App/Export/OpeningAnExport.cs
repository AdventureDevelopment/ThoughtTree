using Fluxor;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Export;

namespace ThoughtTree.Client.App.Export;

internal sealed class OpeningAnExport : Listener<OpenExport>
{
    private readonly ITreeReading tree;

    public OpeningAnExport(ITreeReading tree, ListenerErrors errors)
        : base(errors) => this.tree = tree;

    protected override void Hear(OpenExport heard, IDispatcher appStore)
    {
        FormatChoice? lastFormat = this.tree.Projector.LatestExportOf(heard.Item) is { } last ? FormatChoices.Of(last.Format) : null;
        var warning = this.tree.Projector.HasExportFrom(this.tree.Device) ? ExportWarning.Brief : ExportWarning.FullUnread;
        appStore.Dispatch(new ExportOpened(new ExportChoice(heard.Item, lastFormat, warning)));
    }
}
