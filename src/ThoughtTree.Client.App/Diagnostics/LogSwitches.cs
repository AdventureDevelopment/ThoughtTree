namespace ThoughtTree.Client.App.Diagnostics;

internal readonly record struct LogSwitches(int Count)
{
    public LogSwitches OneMore() => new(this.Count + 1);
}
