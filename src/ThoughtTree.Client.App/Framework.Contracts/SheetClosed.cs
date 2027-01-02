namespace ThoughtTree.Client.App.Framework.Contracts;

public sealed record SheetClosed(SheetName Sheet) : IAppEvent;
