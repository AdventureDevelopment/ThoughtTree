using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.Harness;

/// Not part of the app: a log that can be slow or fail, names, and what the device keeps. Handing the same one to a second app is a reload.
public sealed class Memory : ITreeLog, INames, IDevice
{
    private readonly List<TreeEvent> written = [];
    private readonly Dictionary<string, string> kept = [];
    private int last;

    /// Not completed: saving takes that long.
    public Task Slowness { get; set; } = Task.CompletedTask;

    public bool Fails { get; set; }

    public IReadOnlyList<TreeEvent> Written => this.written;

    public void Restore(IEnumerable<TreeEvent> events) => this.written.AddRange(events);

    IReadOnlyList<TreeEvent> ITreeLog.Load() => [.. Seed(), .. this.written];

    public async Task Append(IReadOnlyList<TreeEvent> events)
    {
        await this.Slowness;
        if (this.Fails)
        {
            throw new IOException("no space");
        }

        this.written.AddRange(events);
    }

    public ItemId Next() => new($"new-{++this.last}");

    IReadOnlyDictionary<string, string> IDevice.Load() => new Dictionary<string, string>(this.kept);

    public void Keep(string name, string value) => this.kept[name] = value;

    private static TreeEvent[] Seed() =>
    [
        One("ideas", "Ideas", null, null),
        One("book", "Write a book", "ideas", null),
        One("travel", "Travel", null, "ideas"),
        One("rome", "Rome", "travel", null),
        One("lisbon", "Lisbon", "travel", "rome"),
        One("inbox", "Inbox", null, "travel"),
    ];

    private static Created One(string item, string title, string? parent, string? after) =>
        new(new(item), title, new(parent is null ? null : new ItemId(parent), after is null ? null : new ItemId(after)));
}
