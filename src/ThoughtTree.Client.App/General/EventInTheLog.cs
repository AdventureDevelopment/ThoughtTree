using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.General;

public sealed record EventInTheLog
{
    private EventInTheLog(Type kind, CommandName name)
    {
        this.Kind = kind;
        this.Name = name;
    }

    public Type Kind { get; }

    public CommandName Name { get; }

    public static EventInTheLog Of<TEvent>(CommandName name)
        where TEvent : TreeEvent => new(typeof(TEvent), name);
}
