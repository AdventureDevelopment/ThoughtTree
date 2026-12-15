namespace ThoughtTree.Client;

public interface IPageVisibility
{
    public Task WatchAsync(Func<PageVisibility, Task> changed);

    public Task UnwatchAsync();
}
