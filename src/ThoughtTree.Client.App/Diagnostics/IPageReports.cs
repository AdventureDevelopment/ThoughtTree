namespace ThoughtTree.Client.App.Diagnostics;

public interface IPageReports
{
    public Task<PageFacts> FactsAsync();

    public PageOpening? Opening();

    public Task WatchAsync(PageLog reports);

    public Task UnwatchAsync();
}
