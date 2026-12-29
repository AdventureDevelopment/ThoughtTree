namespace ThoughtTree.Client.App.General;

public sealed class ListenerErrors
{
    public event Action<Exception>? Happened;

    internal void Tell(Exception error) => this.Happened?.Invoke(error);
}
