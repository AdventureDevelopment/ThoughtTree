using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Import;

public static class CountedTexts
{
    public static string OneOrMany(this ItemCount items, string one, string many) => items.Value == 1 ? one : many;
}
