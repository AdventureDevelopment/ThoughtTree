using System.Text.RegularExpressions;
using Contributions.App.General;
using Contributions.Domain;

namespace Contributions.App.Features.Templates;

/// The pretend templates: a title around what was typed, and one child.
public sealed record Template(string Name, string Title, string Child)
{
    public static readonly IReadOnlyList<Template> All = [new("trip", "Trip to", "What stayed with me"), new("person", "Meet", "First words")];
}

public sealed record AddChild(ItemId Parent, ItemId Child, string Title) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action) => [new Created(action, this.Child, this.Title, tree.EndOf(this.Parent))];
}

/// "::name title" at the start of a new line (D-108).
public sealed partial class TemplateMark(INames names) : ITitleMark
{
    private readonly INames names = names;

    public Takes Takes => Takes.OneWord;

    public IReadOnlyList<Suggestion> Suggest(string title, LineBegan began, Tree tree) => began is LineBegan.AsANewOne && Unfinished().Match(title) is { Success: true } typed
        ? [.. Template.All.Where(one => one.Name.StartsWith(typed.Groups[1].Value, StringComparison.OrdinalIgnoreCase)).Select(one => new Suggestion(one.Name, $"::{one.Name} "))]
        : [];

    public Taken? Take(string title, LineBegan began, ItemId item) =>
        began is LineBegan.AsANewOne && Mark().Match(title) is { Success: true } found && Template.All.FirstOrDefault(one => one.Name.Equals(found.Groups[1].Value, StringComparison.OrdinalIgnoreCase)) is { } template
            ? new Taken($"{template.Title} {title[found.Length..].TrimStart()}", new AddChild(item, new ItemId(this.names.Next()), template.Child))
            : null;

    [GeneratedRegex(@"^\s*::(\S+)")]
    private static partial Regex Mark();

    [GeneratedRegex(@"^::(\S*)$")]
    private static partial Regex Unfinished();
}

public sealed class TemplatesEntry : IEntry
{
    public string Name => "templates";

    public void Register(Registry registry) => registry.Marks<TemplateMark>();
}
