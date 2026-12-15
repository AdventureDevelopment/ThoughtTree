namespace ThoughtTree.Client.App.Formatting;

public interface IBlockVisitor<out TResult>
{
    public TResult Visit(NoteBlock.Paragraph paragraph);

    public TResult Visit(NoteBlock.Heading heading);

    public TResult Visit(NoteBlock.BulletList list);

    public TResult Visit(NoteBlock.NumberedList list);

    public TResult Visit(NoteBlock.Quote quote);

    public TResult Visit(NoteBlock.Table table);

    public TResult Visit(NoteBlock.Divider divider);
}
