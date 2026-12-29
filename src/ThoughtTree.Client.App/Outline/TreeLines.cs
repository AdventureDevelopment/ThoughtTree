using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Parts.Logging;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class TreeLines
{
    private static readonly LogWord Levels = LogWord.Of(nameof(Levels));

    private static readonly LogWord Widest = LogWord.Of(nameof(Widest));

    private static readonly LogLine Describe = LogLine.Of("log.describe-tree");

    private static readonly Dictionary<Type, LogLine> OfTheOutline = new()
    {
        [typeof(ItemCreated)] = LogLine.Of("item.create"),
        [typeof(ItemTitleChanged)] = LogLine.Of("item.change-title"),
        [typeof(ItemNoteChanged)] = LogLine.Of("item.change-note"),
        [typeof(ItemMoved)] = LogLine.Of("item.move"),
        [typeof(ItemLifecycleChanged)] = LogLine.Of("item.change-lifecycle"),
        [typeof(TreeInboxSet)] = LogLine.Of("tree.set-inbox"),
        [typeof(TreeLifecycleChanged)] = LogLine.Of("tree.change-lifecycle"),
    };

    private readonly Dictionary<Type, LogLine> lines;

    public TreeLines(IEnumerable<EventInTheLog> ofTheFeatures) =>
        this.lines = OfTheOutline.Concat(ofTheFeatures.Select(written => KeyValuePair.Create(written.Kind, CommandLines.Of(written.Name)))).ToDictionary();

    public static LogLine Of(TreeShape shape) =>
        Describe.With(LogKeys.Items, shape.Items.ForTheLog()).With(Levels, shape.Levels).With(Widest, shape.Widest.ForTheLog());

    public LogLine Of(Type kindOfEvent) => this.lines[kindOfEvent];
}
