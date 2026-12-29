using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Capture;

public sealed record CaptureView(TitleText Inbox, TreeName Tree, IReadOnlyList<OutlineNode> Lines);
