using Microsoft.Playwright;
using ThoughtTree.Client.Layout;

namespace ThoughtTree.Client.Specs.Support;

internal sealed class PhoneSheet
{
    private readonly Phone phone;
    private readonly string testId;

    public PhoneSheet(Phone phone, string testId)
    {
        this.phone = phone;
        this.testId = testId;
    }

    public ILocator Content => this.phone.Core.Page.GetByTestId(this.testId);

    public async Task OpenTheItemMenuOfAsync(string title)
    {
        await this.phone.SelectAsync(title);
        await this.phone.Focus.TapItemMenuAsync();
    }

    public ILocator Button(string name) => this.Content.GetByRole(AriaRole.Button, new() { Name = name, Exact = true });

    public async Task TapAsync(ILocator part) => await this.phone.Core.TapThenWaitForNextFrameAsync(part);

    public async Task TapCloseAsync() => await this.TapAsync(this.Button(Texts.OfSheet(this.phone.Core.Language, SheetTexts.Close)));

    public async Task ShouldHaveTheKeyboardAsync() => await Assertions.Expect(this.Content).ToBeFocusedAsync();

    public async Task ShouldHaveTheKeyboardOnCloseAsync() => await Assertions.Expect(this.Button(Texts.OfSheet(this.phone.Core.Language, SheetTexts.Close))).ToBeFocusedAsync();

    public async Task ShouldBeGoneAsync() => await Assertions.Expect(this.Content).ToHaveCountAsync(0);
}
