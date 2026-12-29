using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed record FormatChosen(FormatChoice Format) : IUserAction;
