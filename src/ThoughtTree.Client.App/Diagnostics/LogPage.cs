namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogPage
{
    public const int MostLines = 100;

    private const char LineEnd = '\n';

    private readonly IReadOnlyList<string> stored;
    private readonly List<LogEntry> entries = [];

    public LogPage(int number)
        : this(number, [])
    {
    }

    private LogPage(int number, IReadOnlyList<string> stored)
    {
        this.Number = number;
        this.stored = stored;
    }

    public int Number { get; }

    public int Count => this.stored.Count + this.entries.Count;

    public IEnumerable<string> Lines => this.stored.Concat(this.entries.Select(entry => entry.ToString()));

    public static LogPage From(StoredPage page) => new(page.Key.Page(), page.Text.Text.Split(LineEnd, StringSplitOptions.RemoveEmptyEntries));

    public bool IsFull() => this.Count >= MostLines;

    public void Add(LogEntry entry) => this.entries.Insert(this.entries.FindLastIndex(earlier => !earlier.IsAfter(entry)) + 1, entry);

    public void Remove(LogEntry entry) => this.entries.Remove(entry);

    public LogText ToText() => new(string.Join(LineEnd, this.Lines));
}
