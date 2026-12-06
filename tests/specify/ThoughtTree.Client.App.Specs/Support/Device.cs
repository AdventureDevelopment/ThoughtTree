using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed class Device
{
    private const string LevelIndent = "  ";

    private readonly OutlineScreen screen;

    public Device()
        : this(new TutorialTree([]))
    {
    }

    private Device(TutorialTree tutorial)
    {
        this.screen = new OutlineScreen(new StoppedClock(), new CountingIds(), tutorial);
    }

    public string Outline => OutlineText.Of(Lines(this.screen.Nodes, 0));

    public static Device FirstStart(params string[] tutorialLines)
    {
        var index = 0;
        return new Device(new TutorialTree(ItemsAt(0, tutorialLines, ref index)));
    }

    public string? Selected => AllNodes(this.screen.Nodes).SingleOrDefault(node => node.State == NodeState.Selected)?.Title.Text;

    public string? Focused => this.TitleOf(this.screen.FocusedNode);

    public string TreeName => this.screen.TreeName.Text;

    public string? TabStop => this.TitleOf(this.screen.TabStop);

    public Device Write(params string[] lines)
    {
        var level = 0;
        this.screen.AddHere();
        for (var index = 0; index < lines.Length; index++)
        {
            var wanted = LevelOf(lines[index]);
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

    public Device Left() => this.Do(this.screen.SelectParent);

    public Device Right() => this.Do(this.screen.SelectFirstChild);

    public Device Home() => this.Do(this.screen.SelectFirst);

    public Device End() => this.Do(this.screen.SelectLast);

    public Device Open() => this.Do(this.screen.Open);

    public Device TabFromTitleField() => this.Do(this.screen.TabFromTitleField);

    public Device ShiftTabFromTitleField() => this.Do(this.screen.ShiftTabFromTitleField);

    public Device Indent() => this.Do(this.screen.Indent);

    public Device Outdent() => this.Do(this.screen.Outdent);

    public Device MoveUp() => this.Do(this.screen.MoveUp);

    public Device MoveDown() => this.Do(this.screen.MoveDown);

    private string? TitleOf(NodeKey? node) => AllNodes(this.screen.Nodes).SingleOrDefault(candidate => candidate.Key == node)?.Title.Text;

    private Device Do(Action action)
    {
        action();
        return this;
    }

    private static List<TutorialItem> ItemsAt(int level, string[] lines, ref int index)
    {
        var items = new List<TutorialItem>();
        while (index < lines.Length && LevelOf(lines[index]) == level)
        {
            var title = new TitleText(lines[index++].Trim());
            items.Add(new TutorialItem(title, ItemsAt(level + 1, lines, ref index)));
        }

        return items;
    }

    private static int LevelOf(string line) => (line.Length - line.TrimStart().Length) / LevelIndent.Length;

    private static IEnumerable<OutlineTextLine> Lines(IReadOnlyList<OutlineNode> nodes, int depth) =>
        nodes.SelectMany(node => Lines(node.Children, depth + 1).Prepend(new OutlineTextLine(depth, node.Title.Text, node.State == NodeState.Editing)));

    private static IEnumerable<OutlineNode> AllNodes(IReadOnlyList<OutlineNode> nodes) =>
        nodes.SelectMany(node => AllNodes(node.Children).Prepend(node));
}
