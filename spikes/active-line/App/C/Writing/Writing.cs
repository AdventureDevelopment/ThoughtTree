using System.Text.Json;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.C.Writing;

/// Somebody began to write; whoever else has a line hears it.
public sealed record WritingBegan(ItemId Item, Opening Opening) : IEvent;

public sealed record WritingOverEnded : IEvent;

public enum Standing
{
    Written,
    Paused,
}

/// A line as each opener keeps it in its own state.
public sealed record HeldLine(Line Line, Standing Standing)
{
    public static HeldLine? From(Rehydrated device, string name) =>
        device.Kept.TryGetValue(name, out var kept) ? JsonSerializer.Deserialize<HeldLine?>(kept) : null;

    public static string ToKeep(HeldLine? line) => JsonSerializer.Serialize(line);
}

/// The rules every opener shares. No state of its own.
public sealed class LineWriting(TreeStore tree, INames names)
{
    private readonly TreeStore tree = tree;
    private readonly INames names = names;

    /// What becomes of the opener's line after any event of the app.
    public HeldLine? After(HeldLine? held, IEvent happened) => happened switch
    {
        _ when held is null => null,
        LineKeyPressed pressed when held.Standing is Standing.Written && pressed.Item == held.Line.Item => this.Step(held, pressed.Key),
        PageHidden => this.Step(held, new SaveAndGoOn()),
        SheetWanted { By: WantedBy.User } => this.Step(held, new Leave()),
        WritingBegan began when began.Item == held.Line.Item => held,
        WritingBegan { Opening: Opening.Instead } => this.Step(held, new Leave()),
        WritingBegan { Opening: Opening.Over } => this.Step(held, new SaveAndGoOn())! with { Standing = Standing.Paused },
        WritingOverEnded => held with { Standing = Standing.Written },
        _ => held,
    };

    private HeldLine? Step(HeldLine held, LineKey key)
    {
        var (line, events) = held.Line.After(key, this.tree.Tree, this.names);
        this.tree.Write(events);
        return line is null ? null : held with { Line = line };
    }
}
