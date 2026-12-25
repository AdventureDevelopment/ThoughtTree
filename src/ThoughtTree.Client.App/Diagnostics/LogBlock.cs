namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogBlock
{
    public const int MostLines = 100;

    private const char LineEnd = '\n';

    private readonly IReadOnlyList<string> stored;
    private readonly List<LogEntry> entries = [];

    public LogBlock(int number)
        : this(number, [])
    {
    }

    private LogBlock(int number, IReadOnlyList<string> stored)
    {
        this.Number = number;
        this.stored = stored;
    }

    public int Number { get; }

    public int Count => this.stored.Count + this.entries.Count;

    public IEnumerable<string> Lines => this.stored.Concat(this.entries.Select(entry => entry.ToString()));

    public static LogBlock From(KnownBlock block) => new(block.Place.Block, block.Text.Text.Split(LineEnd, StringSplitOptions.RemoveEmptyEntries));

    public bool IsFull() => this.Count >= MostLines;

    public void Add(LogEntry entry) => this.entries.Insert(this.entries.FindLastIndex(earlier => !earlier.IsAfter(entry)) + 1, entry);

    public LogText ToText() => new(string.Join(LineEnd, this.Lines));
}
