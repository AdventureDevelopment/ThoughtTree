using CsCheck;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Model;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Properties.Generators;
using ThoughtTree.Domain.Properties.Support;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Properties.Outline;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-002")]
[Trait("ADR", "ADR-004")]
[Trait("ADR", "ADR-005")]
[Trait("ADR", "ADR-014")]
[Trait("ADR", "ADR-016")]
[Trait("ADR", "ADR-023")]
public sealed class OutlineProperties
{
    [Fact]
    public void Generated_histories_hit_the_hard_cases()
    {
        var samples = new List<(DomainEvent[] History, IReadOnlyList<Anomaly> Reports)>();
        HistoryGen.History.SampleFixed(history =>
        {
            history.Select(domainEvent => domainEvent.EventId).Distinct().Count().ShouldBe(history.Length);
            history.Select(domainEvent => domainEvent.DeviceId).Distinct().Count().ShouldBeLessThanOrEqualTo(HistoryGen.Devices.Count);
            samples.Add((history, Projection.Replay(history).Anomalies));
        }, 500);

        samples.Count(sample => HasTwoEventsOnOneClockOfOneDevice(sample.History)).ShouldBeGreaterThan(samples.Count / 10);
        samples.Count(sample => HasOneClockOnTwoDevices(sample.History)).ShouldBeGreaterThan(samples.Count / 4);
        samples.Count(sample => HasAClockFarAhead(sample.History)).ShouldBeGreaterThan(samples.Count / 4);
        samples.Count(sample => RestoresAnArchivedItem(sample.History)).ShouldBeGreaterThan(samples.Count / 4);
        samples.Count(sample => ArchivesTheTree(sample.History)).ShouldBeGreaterThan(samples.Count / 10);
        samples.Count(sample => MarksAnInbox(sample.History)).ShouldBeGreaterThan(samples.Count / 10);
        samples.Count(sample => ExportsAnItem(sample.History)).ShouldBeGreaterThan(samples.Count / 10);
        foreach (var kind in Enum.GetValues<AnomalyKind>())
        {
            samples.Count(sample => sample.Reports.Any(report => report.Kind == kind)).ShouldBeGreaterThan(samples.Count / 10, kind.ToString());
        }
    }

    [Fact]
    public void INV_1_any_shuffle_gives_the_same_tree_and_the_same_reports()
    {
        HistoryGen.HistoryAndShuffle.SampleFixed(histories => CanonicalTree.OfReplay(histories.Shuffled).ShouldBe(CanonicalTree.OfReplay(histories.Events)));
    }

    private const int DuplicatePickRange = 1000;

    [Fact]
    public void INV_2_duplicates_are_harmless()
    {
        Gen.Select(HistoryGen.History, Gen.Int[0, DuplicatePickRange].List[0, 12], (history, picks) =>
        {
            var withDuplicates = history.ToList();
            foreach (var pick in picks)
            {
                DomainEvent duplicate = history[pick % history.Length];
                withDuplicates.Insert((pick * 7) % (withDuplicates.Count + 1), duplicate);
            }

            return (history, withDuplicates);
        }).SampleFixed(histories => CanonicalTree.OfReplay(histories.withDuplicates).ShouldBe(CanonicalTree.OfReplay(histories.history)));
    }

    private static readonly Gen<(DomainEvent[] All, List<DomainEvent> A, List<DomainEvent> B, List<DomainEvent> C)> ThreeLogs =
        Gen.Select(HistoryGen.History, Gen.Int[0, 5].List[0, 40], (all, assign) =>
        {
            var (firstLog, secondLog, thirdLog) = SplitIntoThreeOverlappingLogs(all, assign);
            return (all, firstLog, secondLog, thirdLog);
        });

    [Fact]
    public void INV_3_merge_is_union_in_any_split_and_grouping()
    {
        ThreeLogs.SampleFixed(logs =>
        {
            var expected = CanonicalTree.OfReplay(logs.All);
            CanonicalTree.OfReplay(logs.A.Concat(logs.B).Concat(logs.C)).ShouldBe(expected);
            CanonicalTree.OfReplay(logs.A.Concat(logs.B.Concat(logs.C))).ShouldBe(expected);
            CanonicalTree.OfReplay(logs.C.Concat(logs.B).Concat(logs.A)).ShouldBe(expected);
            CanonicalTree.OfReplay(logs.B.Concat(logs.A).Concat(logs.C).Concat(logs.A)).ShouldBe(expected);
            CanonicalTree.OfReplay(logs.A.Concat(logs.B).Concat(logs.C).Concat(logs.C)).ShouldBe(expected);
        });
    }

    [Fact]
    public void INV_3_a_device_receiving_the_other_logs_event_by_event_ends_with_the_full_tree()
    {
        ThreeLogs.SampleFixed(logs =>
        {
            var projector = Projector.Empty.TakingOneAtATime(logs.A.Concat(logs.B).Concat(logs.C));
            CanonicalTree.Render(projector.Tree).ShouldBe(CanonicalTree.OfReplay(logs.All));
        });
    }

    private static (List<DomainEvent> A, List<DomainEvent> B, List<DomainEvent> C) SplitIntoThreeOverlappingLogs(
        DomainEvent[] all, List<int> assign)
    {
        int AssignmentOf(int index) => assign.Count == 0 ? 0 : assign[index % assign.Count];
        bool IsInLog(int assignment, int log) => assignment % 3 == log || (assignment >= 3 && (assignment - 2) % 3 == log);
        List<DomainEvent> LogOf(int log) => [.. all.Where((_, index) => IsInLog(AssignmentOf(index), log))];

        List<DomainEvent> firstLog = LogOf(0), secondLog = LogOf(1), thirdLog = LogOf(2);
        var inNoLog = all.Except(firstLog.Concat(secondLog).Concat(thirdLog));
        firstLog.AddRange(inNoLog);
        return (firstLog, secondLog, thirdLog);
    }

    [Fact]
    public void INV_4_every_parent_exists_and_no_parent_chain_is_a_cycle()
    {
        HistoryGen.HistoryAndShuffle.SampleFixed(histories =>
        {
            var items = Projection.Replay(histories.Shuffled).AllItems.ToDictionary(item => item.Id);
            foreach (Item item in items.Values)
            {
                var steps = 0;
                for (ItemId? ancestor = item.Parent; ancestor is { } id; ancestor = items[id].Parent)
                {
                    items.ContainsKey(id).ShouldBeTrue();
                    steps++;
                    steps.ShouldBeLessThanOrEqualTo(items.Count);
                }
            }
        });
    }

    [Fact]
    public void INV_4_every_item_is_in_exactly_one_sibling_list_the_one_of_its_parent()
    {
        HistoryGen.HistoryAndShuffle.SampleFixed(histories =>
        {
            Tree tree = Projection.Replay(histories.Shuffled);
            var items = tree.AllItems.ToDictionary(item => item.Id);
            List<ItemId> listed = [.. tree.StoredChildrenOf(null), .. items.Values.SelectMany(item => tree.StoredChildrenOf(item.Id))];

            listed.Count.ShouldBe(items.Count);
            listed.Distinct().Count().ShouldBe(items.Count);
            tree.StoredChildrenOf(null).ShouldAllBe(id => items[id].Parent == null);
            foreach (Item item in items.Values)
            {
                tree.StoredChildrenOf(item.Id).ShouldAllBe(child => items[child].Parent == item.Id);
            }
        });
    }

    [Fact]
    public void INV_4_every_visible_item_is_reachable_from_top_level_once()
    {
        HistoryGen.HistoryAndShuffle.SampleFixed(histories =>
        {
            Tree tree = Projection.Replay(histories.Shuffled);
            var outline = tree.VisibleOutline().Select(row => row.Item.Id).ToList();

            outline.Distinct().Count().ShouldBe(outline.Count);
            outline.ToHashSet().SetEquals(tree.AllItems.Where(item => !Hiding.IsHidden(tree, item)).Select(item => item.Id)).ShouldBeTrue();
        });
    }

    [Fact]
    public void INV_5_nothing_lost_every_created_item_is_in_the_projection()
    {
        HistoryGen.HistoryAndShuffle.SampleFixed(histories =>
        {
            var created = histories.Shuffled.OfType<ItemCreated>().Select(createdEvent => createdEvent.ItemId).ToHashSet();
            var present = Projection.Replay(histories.Shuffled).AllItems.Select(item => item.Id).ToHashSet();
            present.SetEquals(created).ShouldBeTrue();
        });
    }

    [Fact]
    public void Projection_equals_the_reference_model_on_every_history()
    {
        HistoryGen.HistoryAndShuffle.SampleFixed(histories =>
            CanonicalTree.OfReplay(histories.Shuffled).ShouldBe(ReferenceModel.ReplayToCanonicalText(histories.Shuffled)));
    }

    private static bool HasTwoEventsOnOneClockOfOneDevice(DomainEvent[] history) =>
        history.GroupBy(domainEvent => (domainEvent.Clock, domainEvent.DeviceId)).Any(onOneClockAndDevice => onOneClockAndDevice.Count() > 1);

    private static bool HasOneClockOnTwoDevices(DomainEvent[] history) =>
        history.GroupBy(domainEvent => domainEvent.Clock).Any(onOneClock => onOneClock.Select(domainEvent => domainEvent.DeviceId).Distinct().Count() > 1);

    private static bool HasAClockFarAhead(DomainEvent[] history) => history.Any(domainEvent => domainEvent.Clock.Value > 1_000_000_000_000);

    private static bool RestoresAnArchivedItem(DomainEvent[] history) =>
        history.OfType<ItemLifecycleChanged>().Any(restored => restored.Lifecycle == Lifecycle.Live
            && history.OfType<ItemLifecycleChanged>().Any(archived => archived.Lifecycle == Lifecycle.Archived && archived.ItemId == restored.ItemId));

    private static bool ArchivesTheTree(DomainEvent[] history) =>
        history.OfType<TreeLifecycleChanged>().Any(changed => changed.Lifecycle == Lifecycle.Archived);

    private static bool MarksAnInbox(DomainEvent[] history) => history.OfType<TreeInboxSet>().Any();

    private static bool ExportsAnItem(DomainEvent[] history) => history.OfType<ItemExported>().Any();
}
