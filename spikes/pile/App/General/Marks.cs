using Contributions.Domain;

namespace Contributions.App.General;

/// Marks that take one word go first, the one that takes the rest goes last: so "@@name" also works after "##".
public enum Takes
{
    OneWord,
    TheRest,
}

/// How the line began the title stands in. A mark may mean something only in a new one (D-108).
public enum LineBegan
{
    AsANewOne,
    WithATitle,
}

/// The title as it reads when this one is chosen.
public sealed record Suggestion(string Name, string Title);

/// The title without the part that was taken out, and what becomes of that part.
public sealed record Taken(string Title, ITreeCommand Becomes);

/// The fourth contribution: what a mark in a title means. Whoever takes it hands over the text and does not know what the mark looks like.
public interface ITitleMark
{
    Takes Takes { get; }

    IReadOnlyList<Suggestion> Suggest(string title, LineBegan began, Tree tree);

    /// Asked once, when the user has finished the title. Null when its mark is not in it, or a backslash stands before it.
    Taken? Take(string title, LineBegan began, ItemId item);
}
