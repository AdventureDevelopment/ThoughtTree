namespace ThoughtTree.Client.App.Outline;

public sealed class PageKeyboard
{
    private KeyboardInUse keyboard = KeyboardInUse.None;

    public KeyboardInUse Keyboard => this.keyboard;

    public void Report(KeyboardInUse reported) => this.keyboard = reported;
}
