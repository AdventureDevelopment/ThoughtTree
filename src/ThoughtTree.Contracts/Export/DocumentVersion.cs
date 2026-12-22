using System.Globalization;

namespace ThoughtTree.Contracts.Export;

internal static class DocumentVersion
{
    public const string Current = "1";

    private const int Newest = 1;

    public static ReadDocument Read(string? version, Func<ReadDocument> readItems)
    {
        if (string.IsNullOrEmpty(version) || !version.All(char.IsAsciiDigit))
        {
            return new ReadDocument.NotOwn();
        }

        var isKnown = int.TryParse(version, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number <= Newest;
        return isKnown ? readItems() : new ReadDocument.NewerVersion();
    }
}
