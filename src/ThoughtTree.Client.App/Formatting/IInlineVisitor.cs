namespace ThoughtTree.Client.App.Formatting;

public interface IInlineVisitor<out TResult>
{
    public TResult Visit(InlineText.Plain plain);

    public TResult Visit(InlineText.Code code);

    public TResult Visit(InlineText.Strong strong);

    public TResult Visit(InlineText.Emphasis emphasis);

    public TResult Visit(InlineText.Strikethrough strikethrough);

    public TResult Visit(InlineText.Link link);

    public TResult Visit(InlineText.Picture picture);

    public TResult Visit(InlineText.LineBreak lineBreak);
}
