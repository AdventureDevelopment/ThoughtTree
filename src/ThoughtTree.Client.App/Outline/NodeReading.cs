using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Outline;

internal sealed record NodeReading(NodeKey Key, TitleText Title, NoteText Note, ShownNotes Notes, NodeState State, NodeKeyboard Keyboard, ItemMenu Menu, ItemCount Inside, Expansion Expansion)
{
    public override string ToString() => $"{this.State} node with {this.Inside.Value} items inside";
}
