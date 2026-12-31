using System.Collections.Immutable;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Export;

public sealed record PastExports
{
    private PastExports()
    {
    }

    public static PastExports Empty { get; } = new();

    private ImmutableDictionary<ItemId, ItemExported> LatestByItem { get; init; } = ImmutableDictionary<ItemId, ItemExported>.Empty;

    private ImmutableHashSet<DeviceId> Devices { get; init; } = [];

    public PastExports After(EventLogChange change) => change.Replay(this, Empty, (past, treeEvent) => treeEvent is ItemExported exported ? past.With(exported) : past);

    public ItemExported? LatestExportOf(ItemId item) => this.LatestByItem.GetValueOrDefault(item);

    public bool HasExportFrom(DeviceId device) => this.Devices.Contains(device);

    public override string ToString() => $"Past exports of {this.LatestByItem.Count} items from {this.Devices.Count} devices";

    private PastExports With(ItemExported exported) => this with
    {
        LatestByItem = this.LatestByItem.SetItem(exported.ItemId, exported),
        Devices = this.Devices.Add(exported.DeviceId),
    };
}
