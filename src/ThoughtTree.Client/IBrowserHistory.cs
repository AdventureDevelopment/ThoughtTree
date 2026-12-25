using ThoughtTree.Client.App.Capture;

namespace ThoughtTree.Client;

public interface IBrowserHistory
{
    public HistoryEntry CurrentEntry { get; }

    public Task AddCaptureSheetEntryAsync();

    public Task AddPageSheetEntryAsync();

    public Task LeaveReloadedSheetEntryAsync();

    public Task GoBackAsync();
}
