using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

public static class Marks
{
    public static Mark Of(ItemCount inside, Expansion expansion) => inside.IsNone()
        ? Mark.Dot
        : expansion switch
        {
            Expansion.Expanded => Mark.Expanded,
            Expansion.Collapsed => Mark.Collapsed,
        };
}
