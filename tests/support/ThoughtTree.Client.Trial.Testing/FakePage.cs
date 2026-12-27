using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.Testing;

public sealed class FakePage : IPage
{
    public event Action? WentToBackground;

    public event Action? CameBack;

    public event Action? KeyboardOpened;

    public KeyboardAnswer Keyboard { get; set; } = KeyboardAnswer.NotNeeded;

    public Task Drawn() => Task.CompletedTask;

    public Task<KeyboardAnswer> ReopenKeyboard() => Task.FromResult(this.Keyboard);

    public void Hide() => this.WentToBackground?.Invoke();

    public void Show() => this.CameBack?.Invoke();

    public void OpenKeyboard() => this.KeyboardOpened?.Invoke();
}
