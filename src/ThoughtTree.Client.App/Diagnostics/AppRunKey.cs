namespace ThoughtTree.Client.App.Diagnostics;

internal readonly record struct AppRunKey(int Number, string Random)
{
    private const int RandomSigns = 8;

    public static AppRunKey After(int lastNumber, IIdGenerator ids) => new(lastNumber + 1, ids.NewId().ToString("N")[..RandomSigns]);
}
