using System.Text.RegularExpressions;
using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Features.Tags;

/// A tag that exists is taken as it is written there.
public sealed record AddTags(ItemId Item, IReadOnlyList<string> Tags) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action)
    {
        var existing = TagMark.AllIn(tree);
        var has = tree.Find(this.Item)?.Tags ?? [];
        return
        [
            .. this.Tags.Select(tag => existing.FirstOrDefault(one => one.Equals(tag, StringComparison.OrdinalIgnoreCase)) ?? tag)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(tag => !has.Contains(tag))
                .Select(tag => new Tagged(action, this.Item, tag)),
        ];
    }
}

/// "@@name" anywhere in a title (D-14).
public sealed partial class TagMark : ITitleMark
{
    private (Tree Tree, IReadOnlyList<string> Tags) known = (Tree.Empty, []);

    public Takes Takes => Takes.OneWord;

    public static IReadOnlyList<string> AllIn(Tree tree) => [.. tree.Outline().SelectMany(row => row.Item.Tags).Distinct().Order(StringComparer.OrdinalIgnoreCase)];

    /// Only for a mark at the end: where the caret is, only the browser knows.
    public IReadOnlyList<Suggestion> Suggest(string title, LineBegan began, Tree tree)
    {
        if (Unfinished().Match(title) is not { Success: true } typed)
        {
            return [];
        }

        if (!ReferenceEquals(this.known.Tree, tree))
        {
            this.known = (tree, AllIn(tree));
        }

        return [.. this.known.Tags.Where(tag => tag.StartsWith(typed.Groups[1].Value, StringComparison.OrdinalIgnoreCase)).Select(tag => new Suggestion(tag, $"{title[..typed.Index]}@@{tag} "))];
    }

    public Taken? Take(string title, LineBegan began, ItemId item) => Mark().Matches(title) is { Count: > 0 } found
        ? new Taken(Mark().Replace(title, ""), new AddTags(item, [.. found.Select(one => one.Groups[1].Value)]))
        : null;

    [GeneratedRegex(@"\s*(?<!\\)@@(\S+)")]
    private static partial Regex Mark();

    [GeneratedRegex(@"(?<!\\)@@(\S*)$")]
    private static partial Regex Unfinished();
}
