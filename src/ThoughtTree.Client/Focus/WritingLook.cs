using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Focus;

internal sealed record WritingLook(string NoteMark, string TitleMark, string? EditorHidden)
{
    public static WritingLook Of(Writing writing) => writing switch
    {
        Writing.Note => new(Aria.True, Aria.False, null),
        Writing.Title => new(Aria.False, Aria.True, Aria.True),
        Writing.Nothing => new(Aria.False, Aria.False, Aria.True),
    };
}
