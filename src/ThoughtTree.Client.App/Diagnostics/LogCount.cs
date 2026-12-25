namespace ThoughtTree.Client.App.Diagnostics;

public readonly record struct LogCount(int Value)
{
    public static LogCount None { get; } = new(0);

    public static LogCount One { get; } = new(1);

    public LogCount And(LogCount more) => new(this.Value + more.Value);
}
