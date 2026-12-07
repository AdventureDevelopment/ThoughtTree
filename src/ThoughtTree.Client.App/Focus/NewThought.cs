using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record NewThought(int Depth, TitleText Title, NoteText Note);
