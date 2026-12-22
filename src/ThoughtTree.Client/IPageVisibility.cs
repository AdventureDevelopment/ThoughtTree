using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client;

public interface IPageVisibility
{
    public Task WatchAsync(Func<Task> hidden, Func<KeyboardReturn, Task> returned, Func<KeyboardInUse, Task> keyboardChanged);

    public Task UnwatchAsync();
}
