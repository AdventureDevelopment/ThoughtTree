using AppStore.Flux.General;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Message;

/// All a message needs for its words: a name, how many, and which action Undo would take back, if any.
public sealed record ShownMessage(MessageId Name, int Count, ActionId? Undo);

public sealed record MessageState(ShownMessage? Shown);

public sealed class MessageFeature : Feature<MessageState>
{
    public static readonly MessageId Archived = new("archived");

    public override string GetName() => "message";

    protected override MessageState GetInitialState() => new((ShownMessage?)null);
}

public static class MessageReducers
{
    [ReducerMethod]
    public static MessageState On(MessageState state, TreeEventsArrived arrived)
    {
        if (arrived.Origin == Origin.OtherDevice)
        {
            return state;
        }

        var archived = arrived.Events.OfType<Archived>().ToList();
        return new MessageState(archived.Count == 0 ? null : new ShownMessage(MessageFeature.Archived, archived.Count, archived[0].Action));
    }

    [ReducerMethod]
    public static MessageState On(MessageState state, WorkFinished finished) => new(new ShownMessage(finished.Work, finished.Count, null));
}

public static class MessageDisplay
{
    public static readonly Words Archived = new(MessageFeature.Archived, "Archived 1 thought", "Archived {0:N0} thoughts");

    public static string? Text(ShownMessage? shown, IEnumerable<Words> words) => shown is null
        ? null
        : words.SingleOrDefault(one => one.Name == shown.Name) is { } found ? string.Format(shown.Count == 1 ? found.One : found.Many, shown.Count) : null;
}
