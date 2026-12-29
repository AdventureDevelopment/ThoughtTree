using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using ThoughtTree.Client;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Import;
using ThoughtTree.Client.Outline;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
Program.AddServices(builder);
var app = builder.Build();
_ = app.Services.GetRequiredService<OfferedLooks>();
await app.RunAsync().ConfigureAwait(false);

public partial class Program
{
    public static void AddServices(WebAssemblyHostBuilder builder)
    {
        builder.RootComponents.Add<Root>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");
        AddServices(builder.Services, builder.HostEnvironment.BaseAddress, Features.All);
    }

    public static void AddServices(IServiceCollection services, string baseAddress, IReadOnlyList<IAppPart> parts)
    {
        services.AddLocalization();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IIdGenerator, RandomIds>();
        services.AddSingleton(provider => new TreeStart(
            TutorialTexts.Tree(provider.GetRequiredService<IStringLocalizer<TutorialTexts>>()),
            OutlineTexts.InboxTitle(provider.GetRequiredService<IStringLocalizer<OutlineTexts>>())));
        services.AddSingleton(AppBuilds.Of(typeof(Program).Assembly, baseAddress));
        services.AddSingleton<ILogStore, LogStore>();
        services.AddSingleton<PageReports>();
        services.AddSingleton<IPageReports>(provider => provider.GetRequiredService<PageReports>());
        services.AddSingleton<IInputCause>(provider => provider.GetRequiredService<PageReports>());
        services.AddSingleton<IPagePictures>(provider => provider.GetRequiredService<PageReports>());
        services.AddSingleton<IClipboard, BrowserClipboard>();
        services.AddSingleton<ILoggerProvider>(provider => new ErrorLog(provider.GetRequiredService<PageLog>));
        services.AddSingleton<AppLog>();
        services.AddSingleton<PictureLog>();
        services.AddSingleton<ActionLog>();
        services.AddSingleton<FeatureLog>();
        services.AddSingleton<PageLog>();
        services.AddTransient<ILoggedScreen, LogOnScreen>();
        services.AddTransient<AppLogControls>();
        services.AddSingleton<TreeInMemory>();
        services.AddAppStore(parts);
        services.AddSingleton<OutlineScreen>();
        services.AddSingleton<OfferedLooks>();
        services.AddSingleton<MessageWordings>();
        foreach (var wording in OlderWordings.All)
        {
            services.AddSingleton(wording);
        }

        services.AddSingleton<BrowserPage>();
        services.AddSingleton<IBrowserPage>(provider => provider.GetRequiredService<BrowserPage>());
        services.AddSingleton<IBrowserHistory>(provider => provider.GetRequiredService<BrowserPage>());
        services.AddSingleton<IDragGestures, DragGestures>();
        services.AddSingleton<NoteEditor>();
        services.AddSingleton<INoteEditor>(provider => provider.GetRequiredService<NoteEditor>());
        services.AddSingleton<INoteEditorView>(provider => provider.GetRequiredService<NoteEditor>());
        services.AddSingleton<NoteFormatting>();
        services.AddSingleton<IPageVisibility, PageVisibilityEvents>();
        services.AddSingleton<PageKeyboard>();
        services.AddSingleton<IReadableFiles, ReadableFiles>();
        services.AddSingleton<IChosenFiles, ChosenFiles>();
        services.AddSingleton<ITextDecoding, TextDecoding>();
        services.AddSingleton<IImportTexts, ReportWords>();
        services.AddTransient<FileImport>();
        services.AddTransient<KeyboardFocus>();
    }
}
