using System.Globalization;
using System.Text.RegularExpressions;
using ThoughtTree.Client.General;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial record WordedMessages(
    IReadOnlyList<Type> Kinds,
    IReadOnlyList<Type> OlderKinds,
    IReadOnlyList<ScreenMessage> Examples,
    IReadOnlyList<MessageWording> OlderWordings,
    IReadOnlyList<MessageTexts> Texts,
    IReadOnlyList<TextsFile> Files)
{
    private const string MessageKeys = "message.";

    private static readonly ItemCount One = new(1);

    private static readonly ItemCount Many = new(2);

    public static async Task<WordedMessages> OfTheAppAsync(params IReadOnlyList<Type> olderKinds)
    {
        await using var app = new ComposedApp(Features.All);
        return new(
            [.. typeof(ScreenMessage).Assembly.GetTypes().Where(type => type.IsAssignableTo(typeof(ScreenMessage)) && !type.IsAbstract)],
            olderKinds,
            [.. typeof(WordedMessages).Assembly.GetTypes().Where(BringsExamples).SelectMany(type => ((IBringMessageExamples)Activator.CreateInstance(type)!).Examples)],
            [.. app.Services.GetServices<MessageWording>()],
            [.. app.Services.GetServices<MessageTexts>()],
            TextsFile.OfTheApp());
    }

    public IReadOnlyList<string> Problems() =>
    [
        .. this.Kinds.Except(this.Examples.Select(example => example.GetType())).Select(kind => $"{kind.Name} has no example"),
        .. this.Kinds.Where(kind => !kind.IsAssignableTo(typeof(ResultMessage))).Except(this.OlderKinds).Select(kind => $"{kind.Name} takes the older way"),
        .. this.OlderKinds.Except(this.Kinds).Select(kind => $"{kind.Name} is no older message any more"),
        .. this.OlderKinds.Where(kind => this.OlderWordings.Count(wording => wording.Message == kind) != 1).Select(kind => $"{kind.Name} has not exactly one wording"),
        .. this.Results().Select(message => message.Name).Distinct().Where(id => this.Texts.Count(texts => texts.Id == id) != 1).Select(id => $"'{id}' is not in exactly one feature's texts"),
        .. this.Expected().SelectMany(this.ProblemsWith),
        .. this.Files.SelectMany(file => file.Texts.Keys.Where(key => key.StartsWith(MessageKeys, StringComparison.Ordinal)).Except(this.Expected().Where(text => text.File == file.Name).Select(text => text.Key)).Select(key => $"'{key}' belongs to no message{In(file)}")),
    ];

    private static bool BringsExamples(Type type) => type.IsAssignableTo(typeof(IBringMessageExamples)) && !type.IsAbstract;

    private static IEnumerable<string> KeysOf(ResultMessage message) =>
        message.Values.Any(value => value.Match(_ => true, _ => false))
            ? [MessageTexts.KeyOf(message.Name, One), MessageTexts.KeyOf(message.Name, Many)]
            : [MessageTexts.KeyOf(message.Name)];

    private static string In(TextsFile file) => file.Language.Length > 0 ? $" in {file.Language}" : "";

    private static bool AsksFor(string text, int values) => Placeholder().Matches(text).Select(match => int.Parse(match.Groups["value"].Value, CultureInfo.InvariantCulture)).ToHashSet().SetEquals(Enumerable.Range(0, values));

    private IEnumerable<ResultMessage> Results() => this.Examples.OfType<ResultMessage>();

    private HashSet<(string File, string Key, int Values)> Expected() =>
    [
        .. from message in this.Results()
           from texts in this.Texts.Where(texts => texts.Id == message.Name)
           from key in KeysOf(message)
           select (texts.Texts.FullName!, key, message.Values.Count),
    ];

    private IEnumerable<string> ProblemsWith((string File, string Key, int Values) expected) =>
        this.Files.Where(file => file.Name == expected.File).SelectMany(file => file.Texts.TryGetValue(expected.Key, out var text)
            ? AsksFor(text, expected.Values) ? Array.Empty<string>() : [$"'{expected.Key}' does not ask for the values of its message{In(file)}"]
            : [$"'{expected.Key}' has no text{In(file)}"]);

    [GeneratedRegex(@"\{(?<value>\d+)(:[^}]*)?\}")]
    private static partial Regex Placeholder();
}
