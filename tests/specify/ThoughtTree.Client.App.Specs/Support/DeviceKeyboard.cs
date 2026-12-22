using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private readonly PageKeyboard keyboard = new();

    public KeyboardInUse KeyboardInUse => this.keyboard.Keyboard;

    public Device ReportKeyboard(KeyboardInUse reported)
    {
        this.keyboard.Report(reported);
        return this;
    }
}
