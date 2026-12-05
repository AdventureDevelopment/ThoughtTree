using System.Globalization;
using System.Resources;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

/// <summary>The English texts of the client's resource files, so specs find controls by their accessible names (ADR-032).</summary>
public static class Texts
{
    private static readonly ResourceManager Outline = new(typeof(OutlineTexts));

    public static string Of(string key) =>
        Outline.GetString(key, CultureInfo.GetCultureInfo("en")) ?? throw new KeyNotFoundException(key);
}
