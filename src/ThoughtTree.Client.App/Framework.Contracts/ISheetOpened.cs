namespace ThoughtTree.Client.App.Framework.Contracts;

public interface ISheetOpened : IAppEvent
{
    public SheetName Sheet { get; }
}
