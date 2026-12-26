using AppStore.Shared.Events;
using AppStore.Shared.States;
using Fluxor;

namespace AppStore.Flux.States;

public sealed class ImportFeature : Feature<ImportState>
{
    public override string GetName() => "import";

    protected override ImportState GetInitialState() => ImportState.Idle;
}

public static class ImportReducers
{
    [ReducerMethod]
    public static ImportState On(ImportState state, ImportStarted started) => state is NoImport ? new ReadingFile(started.Run) : state;

    [ReducerMethod]
    public static ImportState On(ImportState state, ImportFileRead read) =>
        state is ReadingFile step && step.Run == read.Run ? new AskingUser(step.Run, read.Count) : state;

    [ReducerMethod]
    public static ImportState On(ImportState state, ImportConfirmed yes) =>
        state is AskingUser step && step.Run == yes.Run ? new Preparing(step.Run, step.Count, yes.TreeVersion, []) : state;

    [ReducerMethod]
    public static ImportState On(ImportState state, ImportPartPrepared part) =>
        state is Preparing step && step.Run == part.Run ? step with { Prepared = step.Prepared.AddRange(part.Part) } : state;

    [ReducerMethod]
    public static ImportState On(ImportState state, ImportPrepared done) =>
        state is Preparing step && step.Run == done.Run ? new HangingIn(step.Run, step.Count, step.TreeVersion, step.Prepared) : state;

    [ReducerMethod]
    public static ImportState On(ImportState state, ImportOvertaken moved) => state switch
    {
        Preparing step when step.Run == moved.Run => new Preparing(step.Run, step.Count, moved.TreeVersion, []),
        HangingIn step when step.Run == moved.Run => new Preparing(step.Run, step.Count, moved.TreeVersion, []),
        _ => state,
    };

    [ReducerMethod]
    public static ImportState On(ImportState state, ImportFinished finished) =>
        state is HangingIn step && step.Run == finished.Run ? ImportState.Idle : state;

    [ReducerMethod]
    public static ImportState On(ImportState state, ImportCancelled cancelled) =>
        state is ReadingFile or AskingUser or Preparing ? ImportState.Idle : state;
}
