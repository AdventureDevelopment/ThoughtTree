using Contributions.Domain;

namespace Contributions.App.Harness;

public enum SeedKind
{
    ForTheScripts,
    Thoughts,
}

public sealed record Seeds(SeedKind Kind);

/// The tree of the preview: the eight items that have relations, then themes, each with questions and what came to mind about them.
public static class ThoughtSeeds
{
    private const int QuestionsPerTheme = 6;
    private const int IdeasPerQuestion = 4;

    private static readonly ActionId Seeded = new("seed");

    private static readonly string[] Subjects =
        ["Silence", "Walking", "Memory", "The sea", "Old maps", "Colours", "Friendship", "Trains at night", "Handwriting", "Winter light", "Music without words", "Languages", "Gardens", "Small towns", "Dreams", "Bridges", "Smells", "Letters", "Games", "Clouds"];

    private static readonly string[] Questions =
        ["Why does it feel different alone", "What does it have in common with {0}", "When did I first notice it", "How would a child describe it", "What disappears without it", "Is it the opposite of {0}"];

    private static readonly string[] Ideas =
        ["Perhaps it is mostly about waiting", "It reminds me of {0}", "The best examples are quiet ones", "Somebody once said it cannot be taught"];

    public static IReadOnlyList<TreeEvent> Of(int count)
    {
        List<TreeEvent> seeds =
        [
            Seed("ideas", "Ideas", null, null),
            Seed("book", "A book about walking", "ideas", null),
            Seed("chapter", "It begins at a harbour", "book", null),
            Seed("garden", "The garden as a calendar", "ideas", "book"),
            Seed("travel", "Travel", null, "ideas"),
            Seed("rome", "Rome in the rain", "travel", null),
            Seed("lisbon", "The light of Lisbon", "travel", "rome"),
            Seed("notebook", "Notebook", null, "travel"),
        ];
        const int PerTheme = 1 + (QuestionsPerTheme * (1 + IdeasPerQuestion));
        string before = "notebook", theme = "", question = "";
        string? questionBefore = null, ideaBefore = null;
        for (var number = 0; seeds.Count < count; number++)
        {
            var (round, inTheme) = Math.DivRem(number, PerTheme);
            var id = $"thought-{number + 1}";
            var other = Subjects[(number + round + 7) % Subjects.Length].ToLowerInvariant();
            if (inTheme == 0)
            {
                var again = round / Subjects.Length;
                seeds.Add(Seed(id, again == 0 ? Subjects[round] : $"{Subjects[round % Subjects.Length]}, notebook {again + 1}", null, before));
                (before, theme, questionBefore) = (id, id, null);
                continue;
            }

            var (questionNumber, inQuestion) = Math.DivRem(inTheme - 1, 1 + IdeasPerQuestion);
            if (inQuestion == 0)
            {
                seeds.Add(Seed(id, string.Format(Questions[questionNumber], other) + "?", theme, questionBefore));
                (question, questionBefore, ideaBefore) = (id, id, null);
                continue;
            }

            seeds.Add(Seed(id, string.Format(Ideas[inQuestion - 1], other), question, ideaBefore));
            ideaBefore = id;
        }

        seeds.AddRange([new Tagged(Seeded, new("book"), "writing"), new Tagged(Seeded, new("lisbon"), "light")]);
        return seeds;
    }

    private static Created Seed(string item, string title, string? parent, string? after) =>
        new(Seeded, new(item), title, new Position(parent is null ? null : new ItemId(parent), after is null ? null : new ItemId(after)));
}
