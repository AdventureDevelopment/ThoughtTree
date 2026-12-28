using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.General;

public sealed class MessageWordings
{
    private readonly Dictionary<Type, MessageWording> wordings;

    public MessageWordings(IEnumerable<MessageWording> wordings) => this.wordings = wordings.ToDictionary(wording => wording.Message);

    public FeatureText? Find(ScreenMessage message) => this.wordings.GetValueOrDefault(message.GetType())?.Of(message);
}
