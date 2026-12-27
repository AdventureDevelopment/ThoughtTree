using Fluxor;

namespace ThoughtTree.Client.Trial.App.Core;

[FeatureState(CreateInitialStateMethodName = nameof(None))]
public sealed record OpenLine
{
    public Line? Line { get; private init; }

    public static OpenLine None() => new();

    [ReducerMethod]
    public static OpenLine On(OpenLine state, LineOpened opened) => new() { Line = opened.Line };

    [ReducerMethod]
    public static OpenLine On(OpenLine state, LineTyped typed) => state.With(typed.Line, line => line.Typed(typed.Text));

    [ReducerMethod]
    public static OpenLine On(OpenLine state, LineEntered entered) => state.With(entered.Line, line => line.Typed(entered.Text));

    [ReducerMethod]
    public static OpenLine On(OpenLine state, LineContinued continued) => state.With(continued.Line, line => line.Continued());

    [ReducerMethod]
    public static OpenLine On(OpenLine state, LineClosed closed) => None();

    public Line? Named(LineName name) => this.Line is { } line && line.Name == name ? line : null;

    private OpenLine With(LineName name, Func<Line, Line> change) => this.Named(name) is { } line ? new() { Line = change(line) } : this;
}
