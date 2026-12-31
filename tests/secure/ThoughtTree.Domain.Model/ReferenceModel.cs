using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Model;

public static partial class ReferenceModel
{
    public static string ReplayToCanonicalText(IEnumerable<DomainEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        var state = new State();
        foreach (var domainEvent in Order(events))
        {
            state.Apply(domainEvent);
        }

        return state.Render();
    }

    private static List<DomainEvent> Order(IEnumerable<DomainEvent> events)
    {
        // R1
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var kept = new List<DomainEvent>();
        foreach (var domainEvent in events)
        {
            if (seen.Add(domainEvent.EventId.Value))
            {
                kept.Add(domainEvent);
            }
        }

        // R2, R3
        kept.Sort((first, second) =>
        {
            var byClock = first.Clock.Value.CompareTo(second.Clock.Value);
            return byClock != 0 ? byClock : string.CompareOrdinal(first.EventId.Value, second.EventId.Value);
        });
        return kept;
    }

    private static string? IdOrNone(ItemId? id) =>
        id?.Value is { Length: > 0 } text ? text : null;

    // R26, R27
    private static string TitleText(string text) =>
        LineBreak().Replace(UnpairedSurrogate().Replace(text, "\uFFFD"), " ").Normalize(NormalizationForm.FormC);

    // R26, R27
    private static string NoteText(string text) =>
        LineBreak().Replace(UnpairedSurrogate().Replace(text, "\uFFFD"), "\n").Normalize(NormalizationForm.FormC);

    [GeneratedRegex("\r\n|[\r\n\u0085\u2028\u2029\v\f]", RegexOptions.CultureInvariant)]
    private static partial Regex LineBreak();

    [GeneratedRegex("[\uD800-\uDBFF](?![\uDC00-\uDFFF])|(?<![\uD800-\uDBFF])[\uDC00-\uDFFF]", RegexOptions.CultureInvariant)]
    private static partial Regex UnpairedSurrogate();

    private static string Quote(string text)
    {
        var builder = new StringBuilder();
        builder.Append('"');
        foreach (var character in text)
        {
            if (character == '"')
            {
                builder.Append("\\\"");
            }
            else if (character == '\\')
            {
                builder.Append("\\\\");
            }
            else if (character >= 0x20 && character <= 0x7E)
            {
                builder.Append(character);
            }
            else
            {
                builder.Append("\\u").Append(((int)character).ToString("X4", CultureInfo.InvariantCulture));
            }
        }

        builder.Append('"');
        return builder.ToString();
    }

    private sealed class Node
    {
        public required string Id { get; init; }

        public string? Parent { get; set; }

        public Lifecycle Lifecycle { get; set; } = Lifecycle.Live;

        public string Title { get; set; } = "";

        public string Note { get; set; } = "";
    }

    private sealed record Report(string Kind, string EventId, string? ItemId);

    private sealed class State
    {
        private readonly Dictionary<string, Node> items = new(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> children = new(StringComparer.Ordinal);
        private readonly List<string> topLevel = [];
        private readonly List<Report> reports = [];
        private Lifecycle treeLifecycle = Lifecycle.Live;
        private string? inbox;

        public void Apply(DomainEvent domainEvent)
        {
            switch (domainEvent)
            {
                case ItemCreated creation:
                    this.Create(creation);
                    break;
                case ItemTitleChanged titleChange:
                    if (this.Existing(titleChange, titleChange.ItemId) is { } renamedNode && titleChange.Title is { } title)
                    {
                        renamedNode.Title = TitleText(title.Text); // R7, R9
                    }

                    break;
                case ItemNoteChanged noteChange:
                    if (this.Existing(noteChange, noteChange.ItemId) is { } notedNode && noteChange.Note is { } note)
                    {
                        notedNode.Note = NoteText(note.Text); // R7, R9
                    }

                    break;
                case ItemMoved move:
                    this.Move(move);
                    break;
                case ItemLifecycleChanged lifecycleChange:
                    this.Existing(lifecycleChange, lifecycleChange.ItemId)?.Lifecycle = lifecycleChange.Lifecycle; // R8
                    break;
                case TreeLifecycleChanged treeLifecycleChange:
                    this.treeLifecycle = treeLifecycleChange.Lifecycle; // R28
                    break;
                case TreeInboxSet inboxMarking:
                    if (this.Existing(inboxMarking, inboxMarking.ItemId) is { } inboxNode)
                    {
                        this.inbox = inboxNode.Id; // R29
                    }

                    break;
                case ItemExported exportEvent:
                    _ = this.Existing(exportEvent, exportEvent.ItemId); // R31
                    break;
                default:
                    this.reports.Add(new Report("unknown-event-type", domainEvent.EventId.Value, null)); // R16
                    break;
            }
        }

        public string Render()
        {
            var lines = new List<string>();
            var ids = this.items.Keys.ToList();
            ids.Sort(string.CompareOrdinal);
            lines.Add("items " + ids.Count.ToString(CultureInfo.InvariantCulture));
            foreach (var id in ids)
            {
                var node = this.items[id];
                var position = this.SiblingsOf(node.Parent).IndexOf(id);
                lines.Add(
                    "item " + Quote(id)
                    + " parent " + (node.Parent is null ? "none" : Quote(node.Parent))
                    + " position " + position.ToString(CultureInfo.InvariantCulture)
                    + " archived " + (node.Lifecycle == Lifecycle.Archived ? "true" : "false")
                    + " visible " + (this.IsVisible(node) ? "true" : "false")
                    + " title " + Quote(node.Title)
                    + " note " + Quote(node.Note));
            }

            lines.Add("tree " + (this.treeLifecycle == Lifecycle.Archived ? "archived" : "live"));
            lines.Add("inbox " + (this.inbox is null ? "none" : Quote(this.inbox)));
            var top = new StringBuilder("top");
            foreach (var id in this.TopLevelShown())
            {
                top.Append(' ').Append(Quote(id));
            }

            lines.Add(top.ToString());

            // R18, R19: the sort is stable, so replay order stays inside a group.
            var ordered = this.reports
                .OrderBy(report => report.ItemId is null ? 1 : 0)
                .ThenBy(report => report.ItemId ?? "", StringComparer.Ordinal)
                .ToList();
            lines.Add("reports " + ordered.Count.ToString(CultureInfo.InvariantCulture));
            foreach (var report in ordered)
            {
                // R17
                lines.Add("report " + report.Kind + " event " + Quote(report.EventId) + " item " + (report.ItemId is null ? "none" : Quote(report.ItemId)));
            }

            return string.Join("\n", lines);
        }

        private void Create(ItemCreated creation)
        {
            var id = creation.ItemId.Value;
            if (this.items.ContainsKey(id))
            {
                this.reports.Add(new Report("duplicate-create", creation.EventId.Value, id)); // R5
                return;
            }

            var parent = IdOrNone(creation.ParentId);
            if (parent is not null && !this.items.ContainsKey(parent))
            {
                this.reports.Add(new Report("unknown-parent", creation.EventId.Value, id)); // R12
                parent = null;
            }

            var after = IdOrNone(creation.AfterItemId);
            if (after is not null && (after == id || !this.items.ContainsKey(after)))
            {
                this.reports.Add(new Report("unknown-after", creation.EventId.Value, id)); // R13
                after = null;
            }

            // R4
            this.items[id] = new Node { Id = id, Parent = parent, Title = TitleText(creation.Title?.Text ?? ""), Note = NoteText(creation.Note?.Text ?? "") };
            this.Place(id, parent, after);
        }

        private void Move(ItemMoved move)
        {
            var node = this.Existing(move, move.ItemId);
            if (node is null)
            {
                return;
            }

            var id = node.Id;
            var parent = IdOrNone(move.ParentId);
            var after = IdOrNone(move.AfterItemId);
            if (parent is not null && !this.items.ContainsKey(parent))
            {
                this.reports.Add(new Report("unknown-parent", move.EventId.Value, id)); // R14
                return;
            }

            if (after is not null && (after == id || !this.items.ContainsKey(after)))
            {
                this.reports.Add(new Report("unknown-after", move.EventId.Value, id)); // R14
                return;
            }

            if (parent is not null && this.IsSelfOrDescendant(parent, id))
            {
                this.reports.Add(new Report("cycle", move.EventId.Value, id)); // R15
                return;
            }

            this.SiblingsOf(node.Parent).Remove(id);
            node.Parent = parent;
            this.Place(id, parent, after);
        }

        private Node? Existing(DomainEvent domainEvent, ItemId itemId)
        {
            if (this.items.TryGetValue(itemId.Value, out var node))
            {
                return node;
            }

            this.reports.Add(new Report("unknown-item", domainEvent.EventId.Value, itemId.Value)); // R6
            return null;
        }

        private void Place(string id, string? parent, string? after)
        {
            var siblings = this.SiblingsOf(parent);

            // R10, R11
            var index = after is null ? -1 : siblings.IndexOf(after);
            siblings.Insert(index + 1, id);
        }

        private List<string> SiblingsOf(string? parent)
        {
            if (parent is null)
            {
                return this.topLevel;
            }

            if (!this.children.TryGetValue(parent, out var list))
            {
                list = [];
                this.children[parent] = list;
            }

            return list;
        }

        private bool IsSelfOrDescendant(string candidate, string ancestor)
        {
            for (var current = candidate; current is not null; current = this.items[current].Parent)
            {
                if (current == ancestor)
                {
                    return true;
                }
            }

            return false;
        }

        private List<string> TopLevelShown()
        {
            // R30
            var shown = this.topLevel.Where(id => this.items[id].Lifecycle == Lifecycle.Live).ToList();
            if (this.inbox is { } inboxId && shown.Remove(inboxId))
            {
                shown.Add(inboxId);
            }

            return shown;
        }

        private bool IsVisible(Node node)
        {
            // R9
            for (var current = node; ; current = this.items[current.Parent])
            {
                if (current.Lifecycle == Lifecycle.Archived)
                {
                    return false;
                }

                if (current.Parent is null)
                {
                    return true;
                }
            }
        }
    }
}
