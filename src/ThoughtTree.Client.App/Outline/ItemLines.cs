using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal static class ItemLines
{
    public static LogLine Tap { get; } = LogLine.Of("item.tap");

    public static LogLine PressEnter { get; } = LogLine.Of("item.press-enter");

    public static LogLine Edit { get; } = LogLine.Of("item.edit");

    public static LogLine Toggle { get; } = LogLine.Of("item.toggle");

    public static LogLine AddHere { get; } = LogLine.Of("item.add-here");

    public static LogLine Confirm { get; } = LogLine.Of("item.confirm");

    public static LogLine Tab { get; } = LogLine.Of("item.tab");

    public static LogLine ShiftTab { get; } = LogLine.Of("item.shift-tab");

    public static LogLine Finish { get; } = LogLine.Of("item.finish");

    public static LogLine Cancel { get; } = LogLine.Of("item.cancel");

    public static LogLine Indent { get; } = LogLine.Of("item.indent");

    public static LogLine Outdent { get; } = LogLine.Of("item.outdent");

    public static LogLine MoveUp { get; } = LogLine.Of("item.move-up");

    public static LogLine MoveDown { get; } = LogLine.Of("item.move-down");

    public static LogLine Drop { get; } = LogLine.Of("item.drop");

    private static LogLine Lift { get; } = LogLine.Of("item.lift");

    private static LogLine Expand { get; } = LogLine.Of("item.expand");

    private static LogLine Collapse { get; } = LogLine.Of("item.collapse");

    public static LogLine Lifted(LiftOutcome outcome) => outcome switch
    {
        LiftOutcome.Lifted => Lift,
        LiftOutcome.Refused => Lift.With(LogKeys.Outcome, LogWord.OfCase(outcome)),
    };

    public static LogLine Expanded(ItemCount inside) => Expand.With(LogKeys.Items, inside.ForTheLog());

    public static LogLine Collapsed(ItemCount inside) => Collapse.With(LogKeys.Items, inside.ForTheLog());
}
