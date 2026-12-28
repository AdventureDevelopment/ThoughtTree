namespace ThoughtTree.Client.App.General;

internal interface ISheetWanted : IUserAction
{
    public SheetName Sheet { get; }
}
