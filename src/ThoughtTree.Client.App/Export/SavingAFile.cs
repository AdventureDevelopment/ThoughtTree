using Fluxor;
using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed class SavingAFile : WaitingListener<ExportConfirmed>
{
    private readonly IReadableFiles files;

    public SavingAFile(IReadableFiles files, ListenerErrors errors)
        : base(errors) => this.files = files;

    protected override async Task HearAsync(ExportConfirmed heard, IDispatcher appStore)
    {
        var outcome = await this.files.SaveAsync(heard.Written.File);
        appStore.Dispatch(EventOf(outcome, heard));
    }

    private static IAppEvent EventOf(SaveOutcome outcome, ExportConfirmed export) => outcome switch
    {
        SaveOutcome.Saved => new FileSaved(export),
        SaveOutcome.Failed => new FileNotSaved(),
    };
}
