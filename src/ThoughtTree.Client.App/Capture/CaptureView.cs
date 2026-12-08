using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Capture;

public sealed record CaptureView(TitleText Inbox, IReadOnlyList<OutlineNode> Lines);
