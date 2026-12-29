using System.Collections;
using System.Globalization;
using System.Resources;

namespace ThoughtTree.Client.Specs.Support;

public sealed record TextsFile(string Name, string Language, IReadOnlyDictionary<string, string> Texts)
{
    private const string Ending = ".resources";

    private static readonly IReadOnlyList<CultureInfo> Languages = [CultureInfo.InvariantCulture, CultureInfo.GetCultureInfo("de")];

    public static IReadOnlyList<TextsFile> OfTheApp()
    {
        var app = typeof(Features).Assembly;
        return
        [
            .. from name in app.GetManifestResourceNames().Where(name => name.EndsWith(Ending, StringComparison.Ordinal)).Select(name => name[..^Ending.Length])
               from language in Languages
               select new TextsFile(name, language.Name, TextsIn(new ResourceManager(name, app).GetResourceSet(language, createIfNotExists: true, tryParents: false)!)),
        ];
    }

    private static Dictionary<string, string> TextsIn(ResourceSet texts) =>
        texts.Cast<DictionaryEntry>().ToDictionary(text => (string)text.Key, text => (string)text.Value!, StringComparer.Ordinal);
}
