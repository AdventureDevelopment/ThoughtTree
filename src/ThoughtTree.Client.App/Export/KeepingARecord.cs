using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed class KeepingARecord : Listener<FileSaved>
{
    public KeepingARecord(ListenerErrors errors)
        : base(errors)
    {
    }

    protected override void Hear(FileSaved heard, IDispatcher appStore) => appStore.Dispatch(new RecordExport(heard));
}
