namespace ThoughtTree.Testing.General;

public sealed record PlantedOlderMessage : ScreenMessage
{
    public override MessageName Name => MessageName.Of("planted-older");
}
