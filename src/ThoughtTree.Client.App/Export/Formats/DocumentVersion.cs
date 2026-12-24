using System.Globalization;

namespace ThoughtTree.Client.App.Export.Formats;

internal static class DocumentVersion
{
    public const string Current = "1";

    private const int Newest = 1;

    public static IEnumerable<ReadDocument?> Reading(string? version, Func<IEnumerable<ReadDocument?>> readOwn, Func<IEnumerable<ReadDocument?>> readOther)
    {
        if (string.IsNullOrEmpty(version) || !version.All(char.IsAsciiDigit))
        {
            return readOther();
        }

        var isKnown = int.TryParse(version, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number <= Newest;
        return isKnown ? readOwn() : [new ReadDocument.NewerVersion()];
    }
}
