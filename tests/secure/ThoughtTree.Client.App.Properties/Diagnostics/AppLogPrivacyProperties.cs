using CsCheck;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Client.App.Properties.Diagnostics;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-051")]
public sealed class AppLogPrivacyProperties
{
    private const int Samples = 100;

    private const int WordsInARun = 7;

    private static readonly Gen<string[]> Words = Gen.Char['a', 'z'].Array[10].Select(letters => $"Q{new string(letters)}").ArrayUnique[WordsInARun];

    [Fact]
    public void D_205_Nothing_the_user_wrote_and_no_file_name_reaches_the_app_log() =>
        Words.SampleFixed(
            words =>
            {
                var (log, stored) = LogOfARunWithAsync(words).GetAwaiter().GetResult();

                log.ShouldContain("app.import.add.end outcome=done");
                log.ShouldContain("app.page.show-message kind=exported");
                foreach (var word in words)
                {
                    log.ShouldNotContain(word, Case.Insensitive);
                    stored.ShouldNotContain(word, Case.Insensitive);
                }
            },
            Samples);

    private static async Task<(string Log, string Stored)> LogOfARunWithAsync(string[] words)
    {
        var (title, child, note, renamed, captured) = (words[0], words[1], words[2], words[3], words[4]);
        var (fileName, imported) = (words[5], words[6]);
        var device = (await Device.InAPreviewAsync()).Write(title, $"  {child}");
        device.Focus(title).TypeInNote(note).Done().GoBack();
        device.Edit(child).Type(renamed).Done();
        device.Capture().Type(captured).Done().CloseCapture();
        device.TapOn("mark-arrow", phone => phone.TapArrowOf(title), row: 1);
        await device.ImportFileAsync(title, $"{fileName}.md", $"# {imported}\n\n{note}\n");
        await device.ChooseAsync(title, ChosenFile.TooLarge(new ChosenFileName($"{fileName}.opml"), new ByteCount(long.MaxValue)));
        device.CloseTheSheet();
        await device.ExportAsync(title);
        device.OpenAppLog().Wait(TimeSpan.FromSeconds(1));
        return (device.Log, device.StoredLog);
    }
}
