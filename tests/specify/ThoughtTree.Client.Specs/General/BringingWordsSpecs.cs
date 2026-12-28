using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.General;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class BringingWordsSpecs
{
    [Scenario]
    public void Every_kind_of_message_has_exactly_one_wording()
    {
        IReadOnlyList<MessageWording> wordings = [];

        "When the app is put together"
            .x(async () =>
            {
                await using var app = new ComposedApp(Features.All);
                wordings = [.. app.Services.GetServices<MessageWording>()];
            });

        "Then each kind of message has one wording"
            .x(() => KindsWithoutExactlyOneOf(wordings).ShouldBeEmpty());
    }

    [Scenario]
    public void A_kind_of_message_without_words_or_with_two_is_found()
    {
        IReadOnlyList<MessageWording> wordings = [];
        IReadOnlyList<Type> found = [];

        "Given the older wordings, the one after a move left out and the one after copying the log there twice"
            .x(() => wordings = [.. OlderWordings.All.Where(wording => wording.Message != typeof(MoveMessage)), MessageWording.For<LogCopiedMessage>(_ => default!)]);

        "When the kinds are compared with them"
            .x(() => found = KindsWithoutExactlyOneOf(wordings));

        "Then both kinds are found"
            .x(() => found.Where(kind => kind.Namespace == typeof(MoveMessage).Namespace).ShouldBe([typeof(MoveMessage), typeof(LogCopiedMessage)], ignoreOrder: true));
    }

    private static IReadOnlyList<Type> KindsWithoutExactlyOneOf(IReadOnlyList<MessageWording> wordings) =>
        [.. typeof(ScreenMessage).Assembly.GetTypes().Where(type => type.IsAssignableTo(typeof(ScreenMessage)) && !type.IsAbstract).Where(kind => wordings.Count(wording => wording.Message == kind) != 1)];
}
