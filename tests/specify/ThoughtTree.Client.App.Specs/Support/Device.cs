using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Testing;
using ThoughtTree.Testing.Diagnostics;
using ThoughtTree.Testing.General;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private static readonly TitleText InboxTitle = new("Inbox");

    private readonly OutlineScreen screen;
    private readonly SpecClock clock = new();
    private readonly SpecApp app;
    private readonly FakeNoteEditor editor;
    private readonly NoteFormatting formatting;
    private readonly PageKeyboard keyboard;

    public Device()
        : this(IndentedTree.Parse(""))
    {
    }

    private Device(Tutorial tutorial)
        : this(tutorial, AppPlace.Unknown, new FakeLogStore(), new FakePageReports())
    {
    }

    private Device(Tutorial tutorial, AppPlace place, FakeLogStore logStore, FakePageReports page)
        : this(tutorial, place, logStore, page, [ExportOrItsStandIn()])
    {
    }

    private Device(Tutorial tutorial, AppPlace place, FakeLogStore logStore, FakePageReports page, IReadOnlyList<IAppPart> features)
    {
        var build = new AppBuild(place, LogWord.Of("7f3k2m9"), LogWord.Of("aot"));
        this.page = page;
        this.logStore = logStore;
        this.log = new AppLog(this.clock, new CountingIds(), logStore, build);
        var pictures = new PictureLog(this.log, this.page);
        var actions = new ActionLog(this.log, pictures, page.Cause);
        var featureLog = new FeatureLog(this.log, actions, pictures);
        this.reports = new PageLog(this.log, this.clock);
        this.app = new SpecApp(this.clock, new TreeStart(tutorial, InboxTitle), featureLog, this.files, [.. features]);
        this.screen = this.app.Screen;
        this.controls = new AppLogControls(this.log, actions, pictures, this.reports, this.page, this.page.Cause, build, new LogOnScreen(this.screen));
        this.editor = new FakeNoteEditor(this.screen);
        this.formatting = new NoteFormatting(this.editor, featureLog);
        this.editor.ReportTo(this.formatting);
        this.keyboard = new PageKeyboard(featureLog);
    }

    public string Outline => OutlineText.Of(Lines(this.screen.Nodes.Where(node => node.Title != InboxTitle).ToList(), 0));

    public string OutlineWithInbox => OutlineText.Of(Lines(this.screen.Nodes, 0));

    public static Device With(params IReadOnlyList<IAppPart> features) => WithNothingBut([ExportOrItsStandIn(), .. features]);

    public static Device WithoutFeatures() => WithNothingBut([]);

    public static Device WithAnOfferedEntry() => WithNothingBut([PlantedSheet.OfNobody]);

    public static Device FirstStart(params string[] tutorialLines) => new(IndentedTree.Parse(string.Join('\n', tutorialLines)));

    public static Device FirstStartWith(string tutorialDocument) => new(Tutorial.From(new NoteText(tutorialDocument)));

    public string? Selected => AllNodes(this.screen.Nodes).SingleOrDefault(node => node.State == NodeState.Selected)?.Title.Text;

    public string? Focused => this.TitleOf(this.screen.KeyboardNode);

    public KeyboardTarget KeyboardTarget => this.screen.KeyboardTarget;

    public string TreeName => this.screen.TreeName.Text;

    public EventClock? LatestEventClock => this.screen.LatestEventClock;

    public string? TabStop => this.TitleOf(this.screen.TabStop);

    public Device Write(params string[] lines)
    {
        var level = 0;
        this.screen.AddHere();
        for (var index = 0; index < lines.Length; index++)
        {
            var wanted = OutlineText.DepthOf(lines[index]);
            for (; level < wanted; level++)
            {
                this.screen.Indent();
            }

            for (; level > wanted; level--)
            {
                this.screen.Outdent();
            }

            this.screen.Type(new TitleText(lines[index].Trim()));
            if (index < lines.Length - 1)
            {
                this.screen.Enter();
            }
        }

        this.screen.Done();
        return this;
    }

    public Device Tap(string title)
    {
        this.screen.Tap(AllNodes(this.screen.Nodes).Single(node => node.Title.Text == title).Key);
        return this;
    }

    public Device Leave(string title)
    {
        this.screen.Leave(AllNodes(this.screen.Nodes).Single(node => node.Title.Text == title).Key);
        return this;
    }

    public Device IndentAndLeaveTheOldField()
    {
        var oldField = AllNodes(this.screen.Nodes).Single(node => node.State == NodeState.Editing).Key;
        this.screen.Indent();
        this.screen.Leave(oldField);
        return this;
    }

    public Device Edit(string title)
    {
        this.Tap(title);
        this.screen.Open();
        return this;
    }

    public Device AddHere() => this.Do(this.screen.AddHere);

    public Device Type(string text)
    {
        this.screen.Type(new TitleText(text));
        return this;
    }

    public Device Done() => this.Do(this.screen.Done);

    public Device Enter() => this.Do(this.screen.Enter);

    public Device Cancel() => this.Do(this.screen.Cancel);

    public Device Backspace() => this.Do(this.screen.Backspace);

    public Device Down() => this.Do(this.screen.SelectBelow);

    public Device Up() => this.Do(this.screen.SelectAbove);

    public Device Left() => this.Do(this.screen.CollapseOrSelectParent);

    public Device Right() => this.Do(this.screen.ExpandOrSelectFirstChild);

    public Device Home() => this.Do(this.screen.SelectFirst);

    public Device End() => this.Do(this.screen.SelectLast);

    public Device Open() => this.Do(this.screen.Open);

    public Device PressEnter() => this.Do(this.screen.PressEnter);

    public Device ReleaseEnter() => this.Do(this.screen.ReleaseEnter);

    public Device TabFromTitleField() => this.Do(this.screen.TabFromTitleField);

    public Device ShiftTabFromTitleField() => this.Do(this.screen.ShiftTabFromTitleField);

    public Device Indent() => this.Do(this.screen.Indent);

    public Device Outdent() => this.Do(this.screen.Outdent);

    public Device MoveUp() => this.Do(this.screen.MoveUp);

    public Device MoveDown() => this.Do(this.screen.MoveDown);

    private string? TitleOf(NodeKey? node) => AllNodes(this.screen.Nodes).SingleOrDefault(candidate => candidate.Key == node)?.Title.Text;

    private static Device WithNothingBut(IReadOnlyList<IAppPart> features) => new(IndentedTree.Parse(""), AppPlace.Unknown, new FakeLogStore(), new FakePageReports(), features);

    private Device Do(Action action)
    {
        action();
        this.app.ThrowWhatAListenerThrew();
        return this;
    }

    private static IEnumerable<OutlineTextLine> Lines(IReadOnlyList<OutlineNode> nodes, int depth) =>
        nodes.SelectMany(node => Lines(node.Children, depth + 1).Prepend(new OutlineTextLine(depth, node.Title.Text, node.State == NodeState.Editing)));

    private static IEnumerable<OutlineNode> AllNodes(IReadOnlyList<OutlineNode> nodes) =>
        nodes.SelectMany(node => AllNodes(node.Children).Prepend(node));
}
