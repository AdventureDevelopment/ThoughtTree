namespace ThoughtTree.Client.App.General;

internal interface ISheetDone : IUserAction
{
    public SheetName Sheet { get; }
}
