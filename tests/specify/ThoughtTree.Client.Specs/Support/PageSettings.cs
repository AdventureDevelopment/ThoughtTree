using System.Globalization;

namespace ThoughtTree.Client.Specs.Support;

internal sealed record PageSettings(IReadOnlyDictionary<string, string> RootStyles, IReadOnlyDictionary<string, string> RootTokens)
{
    private const string RootTextSize = "fontSize";

    public static PageSettings Default { get; } = new(new Dictionary<string, string>(), new Dictionary<string, string>());

    public static PageSettings WithRootTextSize(int percent) =>
        Default with { RootStyles = new Dictionary<string, string> { [RootTextSize] = $"{percent}%" } };

    public static PageSettings WithMessageTime(TimeSpan time) =>
        Default with { RootTokens = new Dictionary<string, string> { [Tokens.MessageTime] = string.Create(CultureInfo.InvariantCulture, $"{time.TotalSeconds}s") } };
}
