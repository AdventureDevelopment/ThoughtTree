using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

internal sealed record NodeLook(string Class, string AriaSelected, bool ShowsMenuButton)
{
    public static NodeLook Of(NodeState state) => state switch
    {
        NodeState.Plain => new("node", Aria.False, false),
        NodeState.Selected => new("node selected", Aria.True, true),
        NodeState.Editing => new("node editing", Aria.True, false),
        NodeState.Lifted => new("node selected lifted", Aria.False, true),
        NodeState.LandingAbove => new("node landing-above", Aria.False, false),
        NodeState.LandingInside => new("node landing-inside", Aria.False, false),
        NodeState.LandingBelow => new("node landing-below", Aria.False, false),
    };
}
