using Fluxor;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed class RecordingAnExport : Listener<RecordExport>
{
    private readonly ITreeWriting tree;

    public RecordingAnExport(ITreeWriting tree, ListenerErrors errors)
        : base(errors) => this.tree = tree;

    protected override void Hear(RecordExport heard, IDispatcher appStore)
    {
        var export = heard.Saved.Export;
        this.tree.Write(stamp => OutlineCommands.Export(stamp, export.Item, export.Format.ToFormat(), export.Seen));
        appStore.Dispatch(new Exported(export.Written.Items, export.Written.File.Name));
    }
}
