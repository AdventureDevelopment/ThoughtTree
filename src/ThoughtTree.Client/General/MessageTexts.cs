using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.General;

public sealed class MessageTexts
{
    private const string One = "one";

    private const string Many = "many";

    private MessageTexts(MessageName id, Type texts)
    {
        this.Id = id;
        this.Texts = texts;
    }

    public MessageName Id { get; }

    public Type Texts { get; }

    public static MessageTexts In<TTexts>(MessageName id) => new(id, typeof(TTexts));

    public static string KeyOf(MessageName id) => $"message.{id}";

    public static string KeyOf(MessageName id, ItemCount count) => $"{KeyOf(id)}.{count.OneOrMany(One, Many)}";

    public FeatureText Of(ResultMessage message)
    {
        var counts = message.Values.SelectMany(value => value.Match<IReadOnlyList<ItemCount>>(count => [count], _ => []));
        var key = counts.Select(count => KeyOf(this.Id, count)).FirstOrDefault(KeyOf(this.Id));
        return new(this.Texts, key, [.. message.Values.Select(value => value.Match<object>(count => count.Value, words => words.Text))]);
    }
}
