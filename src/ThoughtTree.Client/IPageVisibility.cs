using ThoughtTree.Client.App.Focus;

namespace ThoughtTree.Client;

public interface IPageVisibility
{
    public Task WatchAsync(Func<Task> left, Func<KeyboardReturn, Task> returned);

    public Task UnwatchAsync();
}
