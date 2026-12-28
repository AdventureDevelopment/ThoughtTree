using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.CommandLog;

internal static class CommandLines
{
    public static LogLine Of(CommandName command) => LogLine.Of(command.Text);
}
