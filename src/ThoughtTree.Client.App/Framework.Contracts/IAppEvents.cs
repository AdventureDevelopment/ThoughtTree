namespace ThoughtTree.Client.App.Framework.Contracts;

public interface IAppEvents
{
    public void Tell(IAppEvent appEvent);
}
