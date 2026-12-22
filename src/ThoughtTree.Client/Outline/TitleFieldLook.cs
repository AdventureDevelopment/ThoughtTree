namespace ThoughtTree.Client.Outline;

internal sealed record TitleFieldLook(string FieldClass, string InputClass, string? FieldTestId)
{
    public static TitleFieldLook Of(TitlePlace place) => place switch
    {
        TitlePlace.Row => new("growing-field title-field", "growing-input title-input", null),
        TitlePlace.Focus => new("growing-field focus-title-field", "growing-input focus-title-input", TestIds.FocusTitleField),
    };
}
