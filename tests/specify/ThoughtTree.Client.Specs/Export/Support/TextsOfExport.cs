using System.Globalization;
using System.Resources;
using ThoughtTree.Client.Export;

namespace ThoughtTree.Client.Specs.Support;

public static partial class Texts
{
    private static readonly ResourceManager Export = new(typeof(ExportTexts));

    public static string OfExport(CultureInfo language, string key, params object[] values) =>
        string.Format(language, Export.GetString(key, language) ?? throw new KeyNotFoundException(key), values);
}
