using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

/// <summary>The outline screen: the tree's lines, the bottom bar and, while a title is edited, the editing toolbar (D-52, D-54, D-91).</summary>
public sealed partial class OutlinePage
{
    private static string RowClass(RowState state) => state switch
    {
        RowState.Plain => "row",
        RowState.Selected => "row selected",
        RowState.Editing => "row editing",
    };

    private static string? Current(RowState state) => state switch
    {
        RowState.Plain => null,
        RowState.Selected or RowState.Editing => "true",
    };
}
