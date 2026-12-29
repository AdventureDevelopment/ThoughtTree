using ThoughtTree.Client.General;

namespace ThoughtTree.Client.Specs.Support;

public sealed record WordedMessages(IReadOnlyList<Type> Kinds, IReadOnlyList<Type> OlderKinds, IReadOnlyList<ScreenMessage> Examples, IReadOnlyList<MessageWording> OlderWordings)
{
    public static async Task<WordedMessages> OfTheAppAsync(params IReadOnlyList<Type> olderKinds)
    {
        await using var app = new ComposedApp(Features.All);
        return new(
            [.. typeof(ScreenMessage).Assembly.GetTypes().Where(type => type.IsAssignableTo(typeof(ScreenMessage)) && !type.IsAbstract)],
            olderKinds,
            [.. typeof(WordedMessages).Assembly.GetTypes().Where(BringsExamples).SelectMany(type => ((IBringMessageExamples)Activator.CreateInstance(type)!).Examples)],
            [.. app.Services.GetServices<MessageWording>()]);
    }

    public IReadOnlyList<string> Problems() =>
    [
        .. this.Kinds.Except(this.Examples.Select(example => example.GetType())).Select(kind => $"{kind.Name} has no example"),
        .. this.Kinds.Except(this.OlderKinds).Select(kind => $"{kind.Name} takes the older way"),
        .. this.OlderKinds.Except(this.Kinds).Select(kind => $"{kind.Name} is no older message any more"),
        .. this.OlderKinds.Where(kind => this.OlderWordings.Count(wording => wording.Message == kind) != 1).Select(kind => $"{kind.Name} has not exactly one wording"),
    ];

    private static bool BringsExamples(Type type) => type.IsAssignableTo(typeof(IBringMessageExamples)) && !type.IsAbstract;
}
