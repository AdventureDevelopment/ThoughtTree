namespace ThoughtTree.Client.Specs.Support;

public static class EditedIdeas
{
    private const string Ideas = nameof(Ideas);

    public static async Task<Phone> OpenAsync(BrowserFixture browser)
    {
        var phone = await Phone.OpenAsync(browser);
        await phone.WriteAsync(Ideas, "Reading");
        await phone.EditAsync(Ideas);
        await phone.PressAsync("End");
        await phone.TypeAsync(" and plans");
        return phone;
    }
}
