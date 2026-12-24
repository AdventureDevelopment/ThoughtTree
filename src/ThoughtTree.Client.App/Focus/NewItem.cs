using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record NewItem(int Depth, TitleText Title, NoteText Note)
{
    public override string ToString() => $"New item at depth {this.Depth}";
}
