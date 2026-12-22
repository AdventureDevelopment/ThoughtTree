using System.Text;
using ThoughtTree.Client.App.Export;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class FakeReadableFiles : IReadableFiles
{
    private readonly List<ReadableFile> saved = [];
    private TaskCompletionSource? open;
    private SaveOutcome outcome = SaveOutcome.Saved;

    public IReadOnlyList<string> Names => this.saved.Select(file => file.Name.Text).ToList();

    public IReadOnlyList<string> Contents => this.saved.Select(file => Encoding.UTF8.GetString(file.Content.Span)).ToList();

    public void Refuse() => this.outcome = SaveOutcome.Failed;

    public void HoldTheNext() => this.open = new TaskCompletionSource();

    public void FinishTheHeld() => this.open?.SetResult();

    public async Task<SaveOutcome> SaveAsync(ReadableFile file)
    {
        if (this.open is { } held)
        {
            await held.Task;
        }

        this.saved.Add(file);
        return this.outcome;
    }
}
