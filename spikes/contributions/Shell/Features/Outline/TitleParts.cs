using Contributions.App.Features.Outline;
using Contributions.App.General;

namespace Contributions.Shell.Features.Outline;

public static class TitleParts
{
    /// The title cut at its highlights; of two that overlap, the first one wins.
    public static IEnumerable<(string Text, bool Found)> Of(RowFace face)
    {
        var done = 0;
        foreach (var part in face.Decorations.OfType<Highlight>().OrderBy(part => part.Start))
        {
            if (part.Start < done || part.Start + part.Length > face.Title.Length)
            {
                continue;
            }

            if (part.Start > done)
            {
                yield return (face.Title[done..part.Start], false);
            }

            yield return (face.Title.Substring(part.Start, part.Length), true);
            done = part.Start + part.Length;
        }

        if (done < face.Title.Length)
        {
            yield return (face.Title[done..], false);
        }
    }
}
