using ThoughtTree.Client.App.General;


namespace ThoughtTree.Client.App.Export;

public sealed record NotSavedMessage : ScreenMessage
{
    public override MessageName Name => MessageName.Of("not-saved");
}
