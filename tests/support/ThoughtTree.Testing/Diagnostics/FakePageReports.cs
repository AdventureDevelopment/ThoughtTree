using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Testing.Diagnostics;

public sealed class FakePageReports : IPageReports, IPagePictures
{
    private static readonly PageFacts Phone = new(LogWord.Of("android"), LogWord.Of("phone"), LogWord.Of("chrome"), null);

    private readonly PageOpening opening;
    private readonly TaskCompletionSource<FirstPicture?> tree = new();
    private TaskCompletionSource<TimeSpan?> picture = new();

    public FakePageReports()
        : this(new PageOpening(TimeSpan.Zero, null, null))
    {
    }

    public FakePageReports(PageOpening opening) => this.opening = opening;

    public FakeInputCause Cause { get; } = new();

    public TimeSpan? Painting { get; set; }

    public PageLog? Watching { get; private set; }

    public Task<PageFacts> FactsAsync() => Task.FromResult(Phone with { Opening = this.opening });

    public Task WatchAsync(PageLog reports)
    {
        this.Watching = reports;
        this.Cause.RememberFromNowOn();
        return Task.CompletedTask;
    }

    public Task UnwatchAsync()
    {
        this.Watching = null;
        return this.Cause.ForgetAsync();
    }

    public Task<FirstPicture?> TreeShownAsync() => this.tree.Task;

    public void ShowTheTree(FirstPicture? first) => this.tree.SetResult(first);

    public Task<TimeSpan?> NextPictureAsync() => this.picture.Task;

    public void Draw()
    {
        var drawn = this.picture;
        this.picture = new TaskCompletionSource<TimeSpan?>();
        drawn.SetResult(this.Painting);
    }

    public LogSize? Memory() => new LogSize(80 * 1024 * 1024);
}
