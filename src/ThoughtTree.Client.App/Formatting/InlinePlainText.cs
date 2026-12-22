namespace ThoughtTree.Client.App.Formatting;

internal sealed class InlinePlainText : IInlineVisitor<string>
{
    private const string Space = " ";

    private static readonly InlinePlainText Instance = new();

    public static string Of(IReadOnlyList<InlineText> parts) => string.Concat(parts.Select(part => part.Accept(Instance)));

    public string Visit(InlineText.Plain plain) => plain.Text;

    public string Visit(InlineText.Code code) => code.Text;

    public string Visit(InlineText.Strong strong) => Of(strong.Parts);

    public string Visit(InlineText.Emphasis emphasis) => Of(emphasis.Parts);

    public string Visit(InlineText.Strikethrough strikethrough) => Of(strikethrough.Parts);

    public string Visit(InlineText.Link link) => Of(link.Parts);

    public string Visit(InlineText.Picture picture) => Of(picture.Description);

    public string Visit(InlineText.LineBreak lineBreak) => Space;
}
