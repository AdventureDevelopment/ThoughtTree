using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Parts.Message;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    public string? CaptureSheet => this.screen.Capture is { } sheet ? OutlineText.Of(Lines(sheet.Lines, 0)) : null;

    public string? CaptureSheetInbox => this.screen.Capture?.Inbox.Text;

    public ScreenMessage? Message => this.appStore.Get<MessageDisplay>().Message;

    public Mark CapturedMarkOf(string title) => AllNodes(this.CaptureLines()).Single(node => node.Title.Text == title).Mark;

    public Device Capture() => this.Do(this.screen.StartCapture);

    public Device CloseCapture() => this.Do(this.screen.CloseCapture);

    public Device LeaveTheCaptureLine()
    {
        var field = AllNodes(this.CaptureLines()).Single(node => node.State == NodeState.Editing).Key;
        this.screen.Leave(field);
        return this;
    }

    private IReadOnlyList<OutlineNode> CaptureLines() => this.screen.Capture?.Lines ?? throw new InvalidOperationException("The capture sheet is not open.");
}
