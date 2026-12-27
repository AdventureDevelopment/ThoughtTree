using System.Collections.Immutable;
using Fluxor;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.App.Parts.Logging;

[FeatureState(CreateInitialStateMethodName = nameof(Empty))]
public sealed record LogText
{
    private const int MostLines = 5_000;

    public LogCopy Copy { get; private init; }

    private ImmutableList<LogLine> Lines { get; init; } = [];

    public static LogText Empty() => new();

    [ReducerMethod]
    public static LogText On(LogText state, LogWritten written) =>
        state with { Lines = (state.Lines.Count < MostLines ? state.Lines : state.Lines.RemoveAt(0)).Add(written.Line) };

    [ReducerMethod]
    public static LogText On(LogText state, LogCopied copied) => state with { Copy = LogCopy.Made };

    [ReducerMethod]
    public static LogText On(LogText state, UserEvent userEvent) => state with { Copy = LogCopy.NotMade };

    [ReducerMethod]
    public static LogText On(LogText state, LogClearAsked asked) => state with { Lines = [] };

    public override string ToString() => string.Join('\n', this.Lines.Select(line => line.Text));
}
