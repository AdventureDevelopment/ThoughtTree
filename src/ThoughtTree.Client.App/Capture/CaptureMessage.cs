using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Capture;

public sealed record CaptureMessage(ItemCount Captured, TitleText Inbox);
