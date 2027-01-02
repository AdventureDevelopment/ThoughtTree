using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Graph;
using ThoughtTree.Testing.Graph;

namespace ThoughtTree.Domain.Specs.Graph;

internal sealed class Log(string device = Log.Laptop)
{
    public const string Laptop = "a0000000-0000-0000-0000-000000000001";

    public const string Phone = "b0000000-0000-0000-0000-000000000002";

    public const string Tablet = "c0000000-0000-0000-0000-000000000003";

    private readonly string device = device;

    private int count;

    public List<DomainEvent> Events { get; } = [];

    public static ItemId Id(string name) => new(name);

    public Log Create(long time, string item, string title, string? parent = null, string? after = null, string? eventId = null) =>
        this.Add(time, eventId, header => new ItemCreated(header.EventId, header.Device, header.Clock, header.Action, Id(item),
            OptionalId(parent), OptionalId(after), new Title(title)));

    public Log CreateWithNote(long time, string item, string title, string note) =>
        this.Add(time, null, header => new ItemCreated(header.EventId, header.Device, header.Clock, header.Action, Id(item),
            null, null, new Title(title), new Note(note)));

    public Log CreateWithoutText(long time, string item) =>
        this.Add(time, null, header => new ItemCreated(header.EventId, header.Device, header.Clock, header.Action, Id(item), null, null));

    public Log Rename(long time, string item, string title, string? eventId = null) =>
        this.Add(time, eventId, header => new ItemTitleChanged(header.EventId, header.Device, header.Clock, header.Action, Id(item), new Title(title)));

    public Log RenameWithoutValue(long time, string item) =>
        this.Add(time, null, header => new ItemTitleChanged(header.EventId, header.Device, header.Clock, header.Action, Id(item), null));

    public Log ChangeNote(long time, string item, string note) =>
        this.Add(time, null, header => new ItemNoteChanged(header.EventId, header.Device, header.Clock, header.Action, Id(item), new Note(note)));

    public Log ChangeNoteWithoutValue(long time, string item) =>
        this.Add(time, null, header => new ItemNoteChanged(header.EventId, header.Device, header.Clock, header.Action, Id(item), null));

    public Log Move(long time, string item, string? parent, string? after = null) =>
        this.Add(time, null, header => new ItemMoved(header.EventId, header.Device, header.Clock, header.Action, Id(item),
            OptionalId(parent), OptionalId(after)));

    public Log Archive(long time, string item) => this.ChangeLifecycle(time, item, Lifecycle.Archived);

    public Log Restore(long time, string item) => this.ChangeLifecycle(time, item, Lifecycle.Live);

    public Log ArchiveTree(long time) => this.ChangeTreeLifecycle(time, Lifecycle.Archived);

    public Log RestoreTree(long time) => this.ChangeTreeLifecycle(time, Lifecycle.Live);

    public Log MarkInbox(long time, string item) =>
        this.Add(time, null, header => new TreeInboxSet(header.EventId, header.Device, header.Clock, header.Action, Id(item)));

    public Log Export(long time, string item, ExportFormat format) =>
        this.Add(time, null, header => new ItemExported(header.EventId, header.Device, header.Clock, header.Action, Id(item), format, Projector.Empty.Seen()));

    public Log Unknown(long time) =>
        this.Add(time, null, header => new FutureEvent(header.EventId, header.Device, header.Clock, header.Action));

    public Projector Replay() => Projector.Empty.AddRange(this.Events);

    private static ItemId? OptionalId(string? name) => name is null ? null : Id(name);

    private Log ChangeLifecycle(long time, string item, Lifecycle lifecycle) =>
        this.Add(time, null, header => new ItemLifecycleChanged(header.EventId, header.Device, header.Clock, header.Action, Id(item), lifecycle));

    private Log ChangeTreeLifecycle(long time, Lifecycle lifecycle) =>
        this.Add(time, null, header => new TreeLifecycleChanged(header.EventId, header.Device, header.Clock, header.Action, lifecycle));

    private Log Add(long time, string? eventId, Func<(EventId EventId, DeviceId Device, EventClock Clock, ActionId Action), DomainEvent> write)
    {
        this.count++;
        var header = (
            new EventId(eventId ?? $"{this.device}-{time}-{this.count:D4}"),
            new DeviceId(this.device),
            new EventClock(time),
            new ActionId($"action-{this.count}"));
        this.Events.Add(write(header));
        return this;
    }
}
