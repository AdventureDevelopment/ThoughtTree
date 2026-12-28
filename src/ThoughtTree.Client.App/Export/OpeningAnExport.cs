using Fluxor;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed class OpeningAnExport : Listener<OpenExport>
{
    private readonly TreeInMemory tree;

    public OpeningAnExport(TreeInMemory tree, ListenerErrors errors)
        : base(errors) => this.tree = tree;

    protected override void Hear(OpenExport heard, IDispatcher appStore)
    {
        FormatChoice? lastFormat = this.tree.LatestExportOf(heard.Item) is { } last ? FormatChoices.Of(last.Format) : null;
        var warning = this.tree.HasExported() ? ExportWarning.Brief : ExportWarning.FullUnread;
        appStore.Dispatch(new ExportOpened(new ExportChoice(heard.Item, lastFormat, warning)));
    }
}
