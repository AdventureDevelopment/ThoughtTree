namespace ThoughtTree.Client.App.Outline;

internal abstract record KeptState : ScreenState
{
    private protected KeptState()
    {
    }

    public sealed override KeptState Kept => this;
}
