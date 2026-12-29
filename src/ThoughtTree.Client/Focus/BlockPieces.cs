using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.Focus;

public sealed class BlockPieces : IBlockVisitor<ComponentPiece>
{
    public static BlockPieces Instance { get; } = new();

    public ComponentPiece Visit(NoteBlock.Paragraph paragraph) => ComponentPiece.Of<ParagraphBlock>(nameof(ParagraphBlock.Paragraph), paragraph);

    public ComponentPiece Visit(NoteBlock.Heading heading) => ComponentPiece.Of<HeadingBlock>(nameof(HeadingBlock.Heading), heading);

    public ComponentPiece Visit(NoteBlock.BulletList list) => ComponentPiece.Of<BulletListBlock>(nameof(BulletListBlock.List), list);

    public ComponentPiece Visit(NoteBlock.NumberedList list) => ComponentPiece.Of<NumberedListBlock>(nameof(NumberedListBlock.List), list);

    public ComponentPiece Visit(NoteBlock.Quote quote) => ComponentPiece.Of<QuoteBlock>(nameof(QuoteBlock.Quote), quote);

    public ComponentPiece Visit(NoteBlock.Table table) => ComponentPiece.Of<TableBlock>(nameof(TableBlock.Table), table);

    public ComponentPiece Visit(NoteBlock.Divider divider) => ComponentPiece.Of<DividerBlock>(nameof(DividerBlock.Divider), divider);
}
