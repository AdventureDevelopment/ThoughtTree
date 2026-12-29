using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed class InlinePieces : IInlineVisitor<ComponentPiece>
{
    private static readonly InlinePieces Followable = new(LinkLook.Followable);
    private static readonly InlinePieces TextOnly = new(LinkLook.TextOnly);

    private readonly LinkLook linkLook;

    private InlinePieces(LinkLook linkLook) => this.linkLook = linkLook;

    public static InlinePieces For(LinkLook linkLook) => linkLook switch
    {
        LinkLook.Followable => Followable,
        LinkLook.TextOnly => TextOnly,
    };

    public ComponentPiece Visit(InlineText.Plain plain) => ComponentPiece.Of<PlainPiece>(nameof(PlainPiece.Plain), plain);

    public ComponentPiece Visit(InlineText.Code code) => ComponentPiece.Of<CodePiece>(nameof(CodePiece.Code), code);

    public ComponentPiece Visit(InlineText.Strong strong) => ComponentPiece.Of<StrongPiece>(nameof(StrongPiece.Strong), strong);

    public ComponentPiece Visit(InlineText.Emphasis emphasis) => ComponentPiece.Of<EmphasisPiece>(nameof(EmphasisPiece.Emphasis), emphasis);

    public ComponentPiece Visit(InlineText.Strikethrough strikethrough) =>
        ComponentPiece.Of<StrikethroughPiece>(nameof(StrikethroughPiece.Strikethrough), strikethrough);

    public ComponentPiece Visit(InlineText.Link link) => this.linkLook switch
    {
        LinkLook.Followable => ComponentPiece.Of<LinkPiece>(nameof(LinkPiece.Link), link),
        LinkLook.TextOnly => ComponentPiece.Of<LinkTextPiece>(nameof(LinkTextPiece.Link), link),
    };

    public ComponentPiece Visit(InlineText.Picture picture) => ComponentPiece.Of<PicturePiece>(nameof(PicturePiece.Picture), picture);

    public ComponentPiece Visit(InlineText.LineBreak lineBreak) => ComponentPiece.Of<LineBreakPiece>(nameof(LineBreakPiece.LineBreak), lineBreak);
}
