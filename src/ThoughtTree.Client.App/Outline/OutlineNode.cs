namespace ThoughtTree.Client.App.Outline;

public sealed record OutlineNode(NodeKey Key, TitleText Title, NodeState State, IReadOnlyList<OutlineNode> Children);
