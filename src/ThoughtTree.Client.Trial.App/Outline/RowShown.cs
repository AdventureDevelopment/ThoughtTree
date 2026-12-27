using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.App.Outline;

public sealed record RowShown(RowKey Key, RowLevel Level, RowTitle Title, RowState State, UserEvent WhenTapped, IReadOnlyList<RowShown> Rows)
{
    public bool IsWriting() => this.State switch
    {
        RowState.Writing => true,
        RowState.Plain or RowState.Selected => false,
    };

    public bool IsSelected() => this.State switch
    {
        RowState.Writing or RowState.Selected => true,
        RowState.Plain => false,
    };

    public bool HasRows() => this.Rows.Count > 0;
}
