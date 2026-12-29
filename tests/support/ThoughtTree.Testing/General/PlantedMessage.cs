namespace ThoughtTree.Testing.General;

public sealed record PlantedMessage(params IReadOnlyList<MessageValue> Said) : ResultMessage
{
    public static MessageName Id { get; } = MessageName.Of("planted");

    public override MessageName Name => Id;

    public override IReadOnlyList<MessageValue> Values => this.Said;
}
