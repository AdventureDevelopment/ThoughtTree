using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class VisibilityReport
{
    private const string NoKeyboard = "none";
    private const string OnScreenKeyboard = "onScreen";
    private const string HardwareKeyboard = "hardware";

    private readonly PageLog log;
    private readonly Func<Task> hidden;
    private readonly Func<KeyboardReturn, Task> returned;
    private readonly Func<KeyboardInUse, Task> keyboardChanged;

    public VisibilityReport(PageLog log, Func<Task> hidden, Func<KeyboardReturn, Task> returned, Func<KeyboardInUse, Task> keyboardChanged)
    {
        this.log = log;
        this.hidden = hidden;
        this.returned = returned;
        this.keyboardChanged = keyboardChanged;
    }

    [JSInvokable]
    public Task Left()
    {
        this.log.Left();
        return this.hidden();
    }

    [JSInvokable]
    public Task Returned(bool keyboardUsable)
    {
        this.log.Returned();
        return this.returned(keyboardUsable ? KeyboardReturn.Usable : KeyboardReturn.Closed);
    }

    [JSInvokable]
    public Task KeyboardChanged(string keyboard) => this.keyboardChanged(KeyboardOf(keyboard));

    private static KeyboardInUse KeyboardOf(string keyboard) => keyboard switch
    {
        NoKeyboard => KeyboardInUse.None,
        OnScreenKeyboard => KeyboardInUse.OnScreen,
        HardwareKeyboard => KeyboardInUse.Hardware,
        _ => throw new ArgumentOutOfRangeException(nameof(keyboard), keyboard, null),
    };
}
