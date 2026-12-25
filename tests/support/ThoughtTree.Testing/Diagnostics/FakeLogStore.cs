using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Testing.Diagnostics;

public sealed class FakeLogStore : ILogStore
{
    private readonly SortedDictionary<string, StoredPage> pages = new(StringComparer.Ordinal);
    private TaskCompletionSource reading = Finished();
    private TaskCompletionSource answering = Finished();
    private LogChoice choice = LogChoice.Off;
    private LogStorage storage = LogStorage.Kept;

    public IReadOnlyCollection<string> Keys => this.pages.Keys;

    public int Writes { get; private set; }

    public string Text => string.Join('\n', this.pages.Values.Select(page => page.Text.Text));

    public void Refuse() => this.storage = LogStorage.NotKept;

    public void Put(string key, string text) => this.pages[key] = new StoredPage(new LogPageKey(key), new LogText(text));

    public void HoldReading() => this.reading = new TaskCompletionSource();

    public void FinishReading() => this.reading.SetResult();

    public void HoldAnswers() => this.answering = new TaskCompletionSource();

    public void Answer() => this.answering.SetResult();

    public async Task<StoredLog> ReadAsync()
    {
        await this.reading.Task;
        return this.storage is LogStorage.Kept ? new StoredLog([.. this.pages.Values], this.choice, this.storage) : StoredLog.NotKept;
    }

    public async Task<LogWritten> WriteAsync(LogChange change)
    {
        this.Writes++;
        if (this.storage is LogStorage.NotKept)
        {
            return LogWritten.NotKept;
        }

        this.Keep(change);
        var written = new LogWritten(this.storage, this.choice);
        await this.answering.Task;
        return written;
    }

    public Task<LogStorage> ChooseAsync(LogChoice choice)
    {
        this.choice = choice;
        return Task.FromResult(this.storage);
    }

    private static TaskCompletionSource Finished()
    {
        var finished = new TaskCompletionSource();
        finished.SetResult();
        return finished;
    }

    private void Keep(LogChange change)
    {
        if (change.Earlier is EarlierPages.Go)
        {
            this.pages.Clear();
        }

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
