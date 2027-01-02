using ThoughtTree.Client.App.Framework.Contracts;

namespace ThoughtTree.Client.App.Export;

internal sealed record FormatChosen(FormatChoice Format) : IAppEvent;
