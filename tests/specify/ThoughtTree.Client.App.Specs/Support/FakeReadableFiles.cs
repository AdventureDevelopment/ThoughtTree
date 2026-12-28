using System.Text;
using ThoughtTree.Client.App.Export;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class FakeReadableFiles : IReadableFiles
{
    private readonly List<ReadableFile> saved = [];
    private TaskCompletionSource? next;
    private TaskCompletionSource? held;
    private Task started = Task.CompletedTask;
    private SaveOutcome outcome = SaveOutcome.Saved;

    public IReadOnlyList<string> Names => this.saved.Select(file => file.Name.Text).ToList();

    public IReadOnlyList<string> Contents => this.saved.Select(file => Encoding.UTF8.GetString(file.Content.Span)).ToList();

    public void Refuse() => this.outcome = SaveOutcome.Failed;

    public void HoldTheNext() => this.next = new TaskCompletionSource();

    public void FinishTheHeld() => this.held?.SetResult();

    public Task TakeTheStartedSave()
    {
        var save = this.started;
        this.started = Task.CompletedTask;
        return save;
    }

    public Task<SaveOutcome> SaveAsync(ReadableFile file)
    {
        var save = this.KeepAsync(file);
        this.started = save;
        return save;
    }

    private async Task<SaveOutcome> KeepAsync(ReadableFile file)
    {
        if (this.next is { } hold)
        {
            this.held = hold;
            this.next = null;
            await hold.Task;
        }

        this.saved.Add(file);
        return this.outcome;
    }
}
