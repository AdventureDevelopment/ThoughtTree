using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.General;

public sealed class MessageWordings
{
    private readonly Dictionary<MessageName, MessageTexts> texts;
    private readonly Dictionary<Type, MessageWording> olderWordings;

    public MessageWordings(IEnumerable<MessageTexts> texts, IEnumerable<MessageWording> olderWordings)
    {
        this.texts = texts.ToDictionary(text => text.Id);
        this.olderWordings = olderWordings.ToDictionary(wording => wording.Message);
    }

    public FeatureText Of(ScreenMessage message) =>
        this.olderWordings.TryGetValue(message.GetType(), out var wording) ? wording.Of(message) : this.texts[message.Name].Of((ResultMessage)message);
}
