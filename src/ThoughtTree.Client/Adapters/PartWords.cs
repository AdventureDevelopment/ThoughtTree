using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Adapters;

public static class PartWords
{
    private static readonly Dictionary<string, LogWord> Catalogue = TestIds.All().ToDictionary(testId => testId, LogWord.Of);

    public static LogWord Of(string testId) => Catalogue.GetValueOrDefault(testId, LogWord.Unknown);
}
