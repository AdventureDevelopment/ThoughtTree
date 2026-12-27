using Contributions.App.General;

namespace Contributions.Shell.Features.Outline;

public static class TitleParts
{
    /// The title cut at its highlights; of two that overlap, the first one wins.
    public static IEnumerable<(string Text, bool Found)> Of(string title, IEnumerable<Decoration> looks)
    {
        var done = 0;
        foreach (var part in looks.OfType<Highlight>().OrderBy(part => part.Start))
        {
            if (part.Start < done || part.Start + part.Length > title.Length)
            {
                continue;
            }

            if (part.Start > done)
            {
                yield return (title[done..part.Start], false);
            }

            yield return (title.Substring(part.Start, part.Length), true);
            done = part.Start + part.Length;
        }

        if (done < title.Length)
        {
            yield return (title[done..], false);
        }
    }
}
