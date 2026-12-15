using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client;

public interface IPageVisibility
{
    public Task WatchAsync(Func<Task> left, Func<KeyboardReturn, Task> returned);

    public Task UnwatchAsync();
}
