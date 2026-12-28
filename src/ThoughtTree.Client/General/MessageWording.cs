using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.General;

public sealed class MessageWording
{
    private readonly Func<ScreenMessage, FeatureText> text;

    private MessageWording(Type message, Func<ScreenMessage, FeatureText> text)
    {
        this.Message = message;
        this.text = text;
    }

    public Type Message { get; }

    public static MessageWording For<TMessage>(Func<TMessage, FeatureText> text)
        where TMessage : ScreenMessage => new(typeof(TMessage), message => text((TMessage)message));

    public FeatureText Of(ScreenMessage message) => this.text(message);
}
