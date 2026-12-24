using System.Globalization;

namespace ThoughtTree.Client.App.Export.Formats;

internal static class DocumentVersion
{
    public const string Current = "1";

    private const int Newest = 1;

    public static bool IsNewer(string version) =>
        version.Length > 0
        && version.All(char.IsAsciiDigit)
        && !(int.TryParse(version, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number <= Newest);
}
