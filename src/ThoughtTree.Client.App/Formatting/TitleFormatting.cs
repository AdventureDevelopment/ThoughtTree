using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Formatting;

public static class TitleFormatting
{
    public static EditorChange Toggle(TitleText title, TitleCommand command, TextRange selection) => MarkerInsertion.For(MarkerOf(command), title.Text, selection);

    private static MarkerCommand MarkerOf(TitleCommand command) => command switch
    {
        TitleCommand.Bold => MarkerCommand.Bold,
        TitleCommand.Italic => MarkerCommand.Italic,
    };
}
