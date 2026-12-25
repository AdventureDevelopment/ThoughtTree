using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Testing.Diagnostics;

public sealed class FakeLogStore : ILogStore
{
    private readonly SortedDictionary<string, StoredPage> pages = new(StringComparer.Ordinal);
    private LogKeeping keeping = LogKeeping.Off;
    private LogStorage storage = LogStorage.Kept;

    public IReadOnlyCollection<string> Keys => this.pages.Keys;

    public int Writes { get; private set; }

    public string Text => string.Join('\n', this.pages.Values.Select(page => page.Text.Text));

    public void Refuse() => this.storage = LogStorage.NotKept;

    public void Put(string key, string text) => this.pages[key] = new StoredPage(new LogPageKey(key), new LogText(text));

    public Task<StoredLog> ReadAsync() =>
        Task.FromResult(this.storage is LogStorage.Kept ? new StoredLog([.. this.pages.Values], this.keeping, this.storage) : StoredLog.NotKept);

    public Task<LogStorage> WriteAsync(LogChange change)
    {
        this.Writes++;
        if (this.storage is LogStorage.Kept)
        {
            this.Keep(change);
        }

        return Task.FromResult(this.storage);
    }

    private void Keep(LogChange change)
    {
        this.keeping = change.Keeping;
        foreach (var key in change.Dropped)
        {
            this.pages.Remove(key.Text);
        }

        foreach (var page in change.Written)
        {
            this.pages[page.Key.Text] = page;
        }
    }
}
