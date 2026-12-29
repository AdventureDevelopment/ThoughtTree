using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record TreeWritten(Tree Tree, WrittenEvents Events) : IAppEvent;
