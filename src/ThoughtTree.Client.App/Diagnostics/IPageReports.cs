using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.App.Diagnostics;

public interface IPageReports
{
    public Task<PageFacts> FactsAsync();

    public Task WatchAsync(PageLog reports);

    public Task UnwatchAsync();

    public Task NextPictureAsync();

    public ByteCount? Memory();
}
