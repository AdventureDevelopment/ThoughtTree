using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client;

public static class CountedTexts
{
    public static string OneOrMany(this ItemCount items, string one, string many) => items.Value == 1 ? one : many;
}
