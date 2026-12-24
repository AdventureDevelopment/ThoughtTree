using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.App.Specs.Support;

internal static class ImportSheetText
{
    public static string Of(ImportSheet sheet) => $"{sheet.File.Text} into {sheet.Target.Text}: " + sheet.Match(
        OfferText,
        (offer, question) => $"{question.Headings.Value} headings, {question.Chosen} ({question.Turned.Imported.Value} or {question.Kept.Imported.Value}); {OfferText(offer)}",
        refusal => refusal.Match(reason => $"{reason}", (size, _) => $"TooLarge {size.InMegabytes().Value} MB", _ => "TooManyItems"));

    private static string OfferText(ImportOffer offer) =>
        $"{offer.Plan.InFile.Value} items, {offer.Plan.WithNote.Value} with a note, {offer.Plan.Imported.Value} imported, {Place(offer)}";

    private static string Place(ImportOffer offer) => offer.Position switch
    {
        ImportPosition.First => $"first in {offer.Into.Text}",
        ImportPosition.LastInCollapsed => $"last in collapsed {offer.Into.Text}",
        _ => $"last in {offer.Into.Text} above",
    };
}
