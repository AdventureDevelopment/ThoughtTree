using LambdaTale;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-089")]
public sealed class PrintingAnImportSpecs
{
    [Scenario]
    public void The_chosen_file_the_sheet_and_the_message_print_no_words_of_the_user()
    {
        var device = new Device();
        IReadOnlyList<string?> printed = [];

        "Given the sheet of a file with headings, notes and left out properties, in another encoding"
            .x(async () => await device.Write("secret-target").ChooseFileAsync("secret-target", "secret-file.md", Device.InWindows1252("---\nsecret-kind: x\n---\nsecret-lead\u00FC\n# secret-title\nsecret-note\n# secret-other\n")));

        "When the sheet, the file and the message are printed"
            .x(async () =>
            {
                var offer = device.ImportOffer;
                var file = ChosenFile.Of(new ChosenFileName("secret-file.md"), "secret"u8.ToArray());
                printed =
                [
                    device.OpenImportSheet.ToString(), offer.ToString(), offer.Plan.ToString(), offer.Plan.LeftOut[0].ToString(), offer.Encoding.ToString(), file.ToString(),
                    ChosenFile.NotHandedOver(new ChosenFileName("secret-file.md")).ToString(), ChosenFile.TooLarge(new ChosenFileName("secret-file.md"), new ByteCount(1)).ToString(),
                    new DividedText(LongText.Note, new TitleText("secret"), new ItemCount(2)).ToString(), new ListedBranch(new TitleText("secret"), new ItemCount(2)).ToString(),
                ];
                await device.ImportAsync();
                printed = [.. printed, device.Message!.ToString()];
            });

        "Then they name kinds and counts only"
            .x(() => printed.ShouldAllBe(text => text != null && !text.Contains("secret")));
    }
}
