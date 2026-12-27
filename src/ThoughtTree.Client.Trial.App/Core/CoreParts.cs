namespace ThoughtTree.Client.Trial.App.Core;

public static class CoreParts
{
    public static IReadOnlyList<Type> All { get; } =
        [typeof(OpenLine), typeof(TreeListener), typeof(PageListener), typeof(LineListener), typeof(LineDisplay)];
}
