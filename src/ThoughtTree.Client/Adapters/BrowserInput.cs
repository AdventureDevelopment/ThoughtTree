using System.Globalization;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public static class BrowserInput
{
    private const char Between = '|';

    private const string Mouse = "mouse";

    private const string PressedByAKey = "0";

    public static UserInput? Of(string? facts) => facts?.Split(Between) switch
    {
        [var happened, var pointer, var clicks, var part, var row, var waited, var repeated] =>
            new UserInput(KindOf(happened, pointer, clicks), PartWords.Of(part), RowOf(row), TimeSpan.FromMilliseconds(double.Parse(waited, CultureInfo.InvariantCulture)), bool.Parse(repeated) ? KeyRepeat.Held : KeyRepeat.First),
        _ => null,
    };

    private static InputKind KindOf(string happened, string pointer, string clicks) => (happened, pointer, clicks) switch
    {
        ("keydown", _, _) or ("click", _, PressedByAKey) => InputKind.Key,
        ("paste", _, _) => InputKind.Paste,
        ("dragreport", _, _) => InputKind.Drag,
        (_, Mouse, _) => InputKind.Click,
        _ => InputKind.Tap,
    };

    private static RowNumber? RowOf(string row) => int.TryParse(row, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? new RowNumber(number) : null;
}
