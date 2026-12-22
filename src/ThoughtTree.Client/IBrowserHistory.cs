using ThoughtTree.Client.App.Capture;

namespace ThoughtTree.Client;

public interface IBrowserHistory
{
    public HistoryEntry CurrentEntry { get; }

    public Task AddSheetEntryAsync();

    public Task AddExportSheetEntryAsync();

    public Task LeaveReloadedSheetEntryAsync();

    public Task GoBackAsync();
}
