using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

public sealed record NotSavedMessage : ResultMessage
{
    public static MessageName Id { get; } = MessageName.Of("not-saved");

    public override MessageName Name => Id;

    public override IReadOnlyList<MessageValue> Values => [];
}
