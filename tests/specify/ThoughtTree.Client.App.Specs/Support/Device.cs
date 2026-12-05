using System.Text;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

/// <summary>A device with the outline screen, driven the way the user drives it; rows are named by their titles.</summary>
public sealed class Phone
{
    private const string LevelIndent = "  ";

    private readonly OutlineScreen screen;

    public Phone()
        : this(TutorialTree.Empty)
    {
    }

    private Phone(TutorialTree tutorial)
    {
        this.screen = new OutlineScreen(new StoppedClock(), new CountingIds(), tutorial);
    }

    /// <summary>The visible lines as an indented list; the line being edited ends in a caret "|".</summary>
    public string Outline
    {
        get
        {
            var lines = new StringBuilder();
            Print(this.screen.Rows, 0, lines);
            return lines.ToString().TrimEnd('\n');
        }
    }

    /// <summary>Starts the app for the first time with a tutorial of the given lines, nested by their leading pairs of spaces.</summary>
    public static Phone FirstStart(params string[] tutorialLines)
    {
        var index = 0;
        return new Phone(new TutorialTree(ItemsAt(0, tutorialLines, ref index)));
    }

    public string? Selected => AllRows(this.screen.Rows).SingleOrDefault(row => row.State == RowState.Selected)?.Title.Text;

    /// <summary>The title of the line that holds the keyboard focus, or that is typed in the focused field.</summary>
    public string? Focused => this.TitleOf(this.screen.FocusedRow);

    /// <summary>The title of the line the Tab key reaches in the outline.</summary>
    public string? TabStop => this.TitleOf(this.screen.TabStop);

    /// <summary>Types the lines at the end of the tree, nesting each by its leading pairs of spaces.</summary>
    public Phone Write(params string[] lines)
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

    public Phone Tap(string title)
    {
        this.screen.Tap(AllRows(this.screen.Rows).Single(row => row.Title.Text == title).Key);
        return this;
    }

    public Phone Leave(string title)
    {
        this.screen.Leave(AllRows(this.screen.Rows).Single(row => row.Title.Text == title).Key);
        return this;
    }

    /// <summary>Indents the edited line, then lets the field at the line's old place lose the focus, as the browser does when it replaces that field.</summary>
    public Phone IndentAndLeaveTheOldField()
    {
        var oldField = AllRows(this.screen.Rows).Single(row => row.State == RowState.Editing).Key;
        this.screen.Indent();
        this.screen.Leave(oldField);
        return this;
    }

    public Phone AddHere() => this.Do(this.screen.AddHere);

    public Phone Type(string text)
    {
        this.screen.Type(new TitleText(text));
        return this;
    }

    public Phone Done() => this.Do(this.screen.Done);

    public Phone Enter() => this.Do(this.screen.Enter);

    public Phone Cancel() => this.Do(this.screen.Cancel);

    public Phone Backspace() => this.Do(this.screen.Backspace);

    public Phone Down() => this.Do(this.screen.SelectBelow);

    public Phone Up() => this.Do(this.screen.SelectAbove);

    public Phone Left() => this.Do(this.screen.SelectParent);

    public Phone Right() => this.Do(this.screen.SelectFirstChild);

    public Phone Home() => this.Do(this.screen.SelectFirst);

    public Phone End() => this.Do(this.screen.SelectLast);

    public Phone Open() => this.Do(this.screen.Open);

    public Phone Indent() => this.Do(this.screen.Indent);

    public Phone Outdent() => this.Do(this.screen.Outdent);

    public Phone MoveUp() => this.Do(this.screen.MoveUp);

    public Phone MoveDown() => this.Do(this.screen.MoveDown);

    private string? TitleOf(RowKey? row) => AllRows(this.screen.Rows).SingleOrDefault(candidate => candidate.Key == row)?.Title.Text;

    private Phone Do(Action action)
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

    private static void Print(IReadOnlyList<OutlineRow> rows, int depth, StringBuilder lines)
    {
        foreach (var row in rows)
        {
            var title = row.State == RowState.Editing ? row.Title.Text + "|" : row.Title.IsEmpty() ? "(untitled)" : row.Title.Text;
            lines.Append(string.Concat(Enumerable.Repeat(LevelIndent, depth))).Append("- ").Append(title).Append('\n');
            Print(row.Children, depth + 1, lines);
        }
    }

    private static IEnumerable<OutlineRow> AllRows(IReadOnlyList<OutlineRow> rows) =>
        rows.SelectMany(row => AllRows(row.Children).Prepend(row));
}
