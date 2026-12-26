using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Features.Import;

/// Calculates the next part of the pretend import. A title the tree already has gets a "(2)", so the part depends on the tree.
public static class ImportPreparation
{
    public static readonly SheetId Sheet = new("import");

    public static IReadOnlyList<Created> NextPart(Preparing step, Tree.Tree tree, IIds ids)
    {
        var taken = tree.AllTitles.ToHashSet();
        return Enumerable.Range(step.Prepared.Count + 1, Math.Min(Ports.ImportPart, step.Count - step.Prepared.Count))
            .Select(number => $"Imported {number}")
            .Select(title => new Created(step.Run, ids.NextItem(), taken.Contains(title) ? $"{title} (2)" : title, null))
            .ToList();
    }
}
