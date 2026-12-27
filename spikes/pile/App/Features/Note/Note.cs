using System.Text.RegularExpressions;
using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Features.Note;

/// To the end of the note, if there is one already (D-78).
public sealed record AddToNote(ItemId Item, string Text) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action) =>
        this.Text.Length == 0 ? [] : [new Noted(action, this.Item, tree.Find(this.Item)?.Note is { Length: > 0 } before ? $"{before}\n{this.Text}" : this.Text)];
}

/// "Title ## note" (D-11).
public sealed partial class NoteMark : ITitleMark
{
    public Takes Takes => Takes.TheRest;

    public IReadOnlyList<Suggestion> Suggest(string title, LineBegan began, Tree tree) => [];

    public Taken? Take(string title, LineBegan began, ItemId item) =>
        Mark().Match(title) is { Success: true } found ? new Taken(title[..found.Index].TrimEnd(), new AddToNote(item, title[(found.Index + found.Length)..].Trim())) : null;

    [GeneratedRegex(@"(?<!\\)##")]
    private static partial Regex Mark();
}

public sealed class NoteEntry : IEntry
{
    public string Name => "note";

    public void Register(Registry registry) => registry.Marks<NoteMark>();
}
