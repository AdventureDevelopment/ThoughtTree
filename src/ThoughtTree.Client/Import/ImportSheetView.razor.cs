using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.Import;

public sealed partial class ImportSheetView
{
    [Parameter]
    [EditorRequired]
    public ImportSheet Sheet { get; set; } = default!;

    [Parameter]
    [EditorRequired]
    public EventCallback<ImportSheet> OnChange { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback<TextEncoding> OnReadAgain { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnClose { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnImport { get; set; }

    [Parameter]
    [EditorRequired]
    public EventCallback OnChooseAnother { get; set; }

    [Inject]
    private IStringLocalizer<ImportTexts> Texts { get; set; } = default!;

    private ImportSheetWords Words => new(this.Sheet, this.Texts);

    private ImportOffer? Offer => this.Sheet.Match<ImportOffer?>(offer => offer, (offer, _) => offer, _ => null);

    private HeadingQuestion? Question => this.Sheet.Match<HeadingQuestion?>(_ => null, (_, question) => question, _ => null);

    private EncodingGuess? Guess => this.Offer?.Encoding.Match<EncodingGuess?>(() => null, _ => null, guess => guess);

    private bool AsksAboutHeadings => this.Question is not null;

    private bool ShowsPreview => !this.AsksAboutHeadings && this.Words.Preview.Length > 0;

    private bool OffersOtherEncodings => this.Guess?.List is ChoiceList.Folded;

    private bool ListsEncodings => this.Guess?.List is ChoiceList.Unfolded;

    private IReadOnlyList<EncodingChoice> EncodingChoices => this.Guess?.Choices ?? [];

    private bool IsRefused => this.Offer is null;

    private string AriaDisabled => this.Sheet.MayImport() ? Aria.False : Aria.True;

    private static string NameKeyOf(HeadingChoice choice) => choice switch
    {
        HeadingChoice.TurnIntoItems => ImportTexts.TurnIntoThoughts,
        HeadingChoice.KeepAsOneNote => ImportTexts.KeepAsOneNote,
    };

    private bool IsChosen(HeadingChoice choice) => choice == this.Question?.Chosen;

    private bool IsChosen(TextEncoding encoding) => encoding == this.Guess?.Chosen;

    private Task Choose(HeadingChoice choice) => this.OnChange.InvokeAsync(this.Sheet.Choose(choice));

    private Task UnfoldEncodings() => this.OnChange.InvokeAsync(this.Sheet.UnfoldEncodings());
}
