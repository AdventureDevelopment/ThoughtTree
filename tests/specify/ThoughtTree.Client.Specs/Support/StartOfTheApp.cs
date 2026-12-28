using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Parts.Sheets;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed record StartOfTheApp(IReadOnlyList<string> Problems, IReadOnlyList<string> Offered)
{
    public static async Task<StartOfTheApp> WithAsync(IReadOnlyList<IAppPart> parts)
    {
        await using var app = new ComposedApp(parts);
        var missing = app.Missing();
        if (missing.Count > 0)
        {
            return new(missing, []);
        }

        await app.StartAsync();
        var commands = app.Services.GetRequiredService<IItemCommands>().Names;
        return new([.. commands.SelectMany(command => SheetsWithoutADrawing(app, command))], [.. commands.Select(command => command.Text)]);
    }

    private static List<string> SheetsWithoutADrawing(ComposedApp app, CommandName command)
    {
        var screen = app.Services.GetRequiredService<OutlineScreen>();
        screen.SelectFirst();
        OfferedInTheItemMenu.Choose(screen, command);
        var drawn = app.Services.GetServices<Filling>().Select(filling => filling.Place).ToHashSet();
        var sheets = app.Services.GetRequiredService<SheetsDisplay>().FromBottomToTop.ToList();
        sheets.ForEach(sheet => app.Give(new CloseSheet(sheet)));
        return [.. sheets.Where(sheet => !drawn.Contains(PlaceName.InTheSheet(sheet))).Select(sheet => $"nothing draws the sheet '{sheet}'")];
    }
}
