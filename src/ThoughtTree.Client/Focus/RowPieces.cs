using ThoughtTree.Client.App.Formatting;

namespace ThoughtTree.Client.Focus;

public sealed class RowPieces : IInlineVisitor<ComponentPiece>
{
    public static RowPieces Instance { get; } = new();

    public ComponentPiece Visit(InlineText.Plain plain) => InlinePieces.Instance.Visit(plain);

    public ComponentPiece Visit(InlineText.Code code) => InlinePieces.Instance.Visit(code);

    public ComponentPiece Visit(InlineText.Strong strong) => InlinePieces.Instance.Visit(strong);

    public ComponentPiece Visit(InlineText.Emphasis emphasis) => InlinePieces.Instance.Visit(emphasis);

    public ComponentPiece Visit(InlineText.Strikethrough strikethrough) => InlinePieces.Instance.Visit(strikethrough);

    public ComponentPiece Visit(InlineText.Link link) => ComponentPiece.Of<LinkTextPiece>(nameof(LinkTextPiece.Link), link);

    public ComponentPiece Visit(InlineText.Picture picture) => InlinePieces.Instance.Visit(picture);

    public ComponentPiece Visit(InlineText.LineBreak lineBreak) => InlinePieces.Instance.Visit(lineBreak);
}
