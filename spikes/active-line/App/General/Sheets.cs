using System.Collections.Immutable;
using Fluxor;

namespace LineSpike.App.General;

public enum WantedBy
{
    User,
    Itself,
}

/// A sheet the user asks for ends the writing; one that arrives by itself waits.
public sealed record SheetWanted(string Name, WantedBy By) : IEvent;

public sealed record SheetClosed : IEvent;

/// Whoever may be writing answers; the sheets wait as long as one does.
public interface IWriter
{
    bool IsWriting { get; }
}

public sealed record SheetsState(ImmutableList<string> Waiting);

public sealed class SheetsFeature : Feature<SheetsState>
{
    public override string GetName() => "sheets";

    protected override SheetsState GetInitialState() => new([]);
}

public static class SheetsReducers
{
    [ReducerMethod]
    public static SheetsState On(SheetsState state, SheetWanted wanted) => new(state.Waiting.Add(wanted.Name));

    [ReducerMethod(typeof(SheetClosed))]
    public static SheetsState OnClosed(SheetsState state) => new(state.Waiting.RemoveAt(0));
}

public sealed class SheetsDisplay(IState<SheetsState> sheets, IEnumerable<IWriter> writers)
{
    private readonly IState<SheetsState> sheets = sheets;
    private readonly IEnumerable<IWriter> writers = writers;

    public string? Shown => this.writers.Any(writer => writer.IsWriting) ? null : this.sheets.Value.Waiting.FirstOrDefault();
}
