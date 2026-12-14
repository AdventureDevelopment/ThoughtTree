namespace ThoughtTree.Client.App.Formatting;

public sealed record InlineText
{
    private InlineText(InlineElement element)
    {
        this.Element = element;
    }

    public InlineElement Element { get; }

    public string Text { get; private init; } = "";

    public IReadOnlyList<InlineText> Parts { get; private init; } = [];

    public LinkTarget? Target { get; private init; }

    internal static InlineText LineBreak { get; } = new(InlineElement.LineBreak);

    internal static InlineText Plain(string text) => new(InlineElement.Text) { Text = text };

    internal static InlineText Code(string text) => new(InlineElement.Code) { Text = text };

    internal static InlineText Strong(IReadOnlyList<InlineText> parts) => new(InlineElement.Strong) { Parts = parts };

    internal static InlineText Emphasis(IReadOnlyList<InlineText> parts) => new(InlineElement.Emphasis) { Parts = parts };

    internal static InlineText Strikethrough(IReadOnlyList<InlineText> parts) => new(InlineElement.Strikethrough) { Parts = parts };

    internal static InlineText Link(IReadOnlyList<InlineText> parts, LinkTarget target) => new(InlineElement.Link) { Parts = parts, Target = target };

    internal static InlineText Picture(IReadOnlyList<InlineText> description, string address) => new(InlineElement.Picture) { Parts = description, Text = address };

    internal bool IsText() => this.Element switch
    {
        InlineElement.Text => true,
        InlineElement.Strong or InlineElement.Emphasis or InlineElement.Strikethrough or InlineElement.Code
            or InlineElement.Link or InlineElement.Picture or InlineElement.LineBreak => false,
    };
}
