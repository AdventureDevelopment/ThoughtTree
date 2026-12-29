using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal static class FileTitle
{
    public static string Of(ChosenFileName file, TitleText unnamed)
    {
        var visible = VisibleCharacters.In(Path.GetFileNameWithoutExtension(file.Text)).Take(Title.Longest.Characters);
        var title = VisibleCharacters.Joined(visible).Trim();
        return title.Length > 0 ? title : unnamed.Text;
    }
}
