namespace ThoughtTree.Client.Trial.App.Core;

public interface IPage
{
    public event Action? WentToBackground;

    public event Action? CameBack;

    public event Action? KeyboardOpened;

    public Task Drawn();

    public Task<KeyboardAnswer> ReopenKeyboard();
}
