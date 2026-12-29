using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.History;

internal sealed record OtherThingsAreOpen(IReadOnlyList<OpenThing> Open) : IAppEvent;
