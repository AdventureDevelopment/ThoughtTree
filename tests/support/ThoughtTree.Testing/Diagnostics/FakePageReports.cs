using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Testing.Diagnostics;

public sealed class FakePageReports : IPageReports
{
    private static readonly PageFacts Phone = new(LogWord.Of("android"), LogWord.Of("phone"), LogWord.Of("chrome"));

    private TaskCompletionSource picture = new();

    public PageLog? Watching { get; private set; }

    public Task<PageFacts> FactsAsync() => Task.FromResult(Phone);

    public Task WatchAsync(PageLog reports)
    {
        this.Watching = reports;
        return Task.CompletedTask;
    }

    public Task UnwatchAsync()
    {
        this.Watching = null;
        return Task.CompletedTask;
    }

    public Task NextPictureAsync() => this.picture.Task;

    public void Draw()
    {
        var drawn = this.picture;
        this.picture = new TaskCompletionSource();
        drawn.SetResult();
    }

    public ByteCount? Memory() => new ByteCount(80 * 1024 * 1024);
}
