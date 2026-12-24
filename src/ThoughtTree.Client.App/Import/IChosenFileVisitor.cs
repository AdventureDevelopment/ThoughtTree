namespace ThoughtTree.Client.App.Import;

public interface IChosenFileVisitor<out TResult>
{
    public TResult VisitHanded(ChosenFileName name, ReadOnlyMemory<byte> content);

    public TResult VisitClosed();

    public TResult VisitTooLarge(ChosenFileName name, ByteCount size);

    public TResult VisitNotHandedOver(ChosenFileName name);
}
