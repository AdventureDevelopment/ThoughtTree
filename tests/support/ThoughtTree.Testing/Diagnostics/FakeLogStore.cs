using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Testing.Diagnostics;

public sealed class FakeLogStore : ILogStore
{
    private readonly SortedDictionary<string, StoredBlock> blocks = new(StringComparer.Ordinal);
    private TaskCompletionSource reading = Finished();
    private TaskCompletionSource answering = Finished();
    private LogChoice choice = LogChoice.Off;
    private LogStorage storage = LogStorage.Kept;

    public IReadOnlyCollection<string> Keys => this.blocks.Keys;

    public int Writes { get; private set; }

    public string Text => string.Join('\n', this.blocks.Values.Select(block => block.Text.Text));

    public void Refuse() => this.storage = LogStorage.NotKept;

    public void Put(string key, string text) => this.blocks[key] = new StoredBlock(new LogBlockKey(key), new LogText(text));

    public void HoldReading() => this.reading = new TaskCompletionSource();

    public void FinishReading() => this.reading.SetResult();

    public void HoldAnswers() => this.answering = new TaskCompletionSource();

    public void Answer() => this.answering.SetResult();

    public async Task<StoredLog> ReadAsync()
    {
        await this.reading.Task;
        return this.storage is LogStorage.Kept ? new StoredLog([.. this.blocks.Values], this.choice, this.storage) : StoredLog.NotKept;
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
        if (change.Earlier is EarlierBlocks.Go)
        {
            this.blocks.Clear();
        }

        foreach (var key in change.Dropped)
        {
            this.blocks.Remove(key.Text);
        }

        foreach (var block in change.Written)
        {
            this.blocks[block.Key.Text] = block;
        }
    }
}
