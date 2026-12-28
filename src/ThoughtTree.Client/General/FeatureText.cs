namespace ThoughtTree.Client.General;

public sealed record FeatureText(Type Texts, string Key, IReadOnlyList<object> Values)
{
    public static FeatureText Of<TTexts>(string key, params IReadOnlyList<object> values) => new(typeof(TTexts), key, values);
}
