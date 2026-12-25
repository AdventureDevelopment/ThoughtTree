using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Outline;

public sealed class PageKeyboard
{
    private readonly FeatureLog log;

    public PageKeyboard(FeatureLog log) => this.log = log;

    public KeyboardInUse Keyboard { get; private set; } = KeyboardInUse.None;

    public void Report(KeyboardInUse reported)
    {
        var (before, now) = (IsOnScreen(this.Keyboard), IsOnScreen(reported));
        this.Keyboard = reported;
        if (now != before)
        {
            this.log.Tell(now ? OutlineLines.ShowKeyboard : OutlineLines.HideKeyboard);
        }
    }

    private static bool IsOnScreen(KeyboardInUse keyboard) => keyboard is KeyboardInUse.OnScreen;
}
