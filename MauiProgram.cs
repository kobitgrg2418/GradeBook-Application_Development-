using GradeBook.Components.Layout;
using GradeBook.Services;
using GradeBook.Services.InMemory;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;

namespace GradeBook;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"));

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddMudServices(config =>
            config.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.BottomRight);

        // Singletons, because the sample data lives inside these services for now.
        builder.Services.AddSingleton<ILookupService, InMemoryLookupService>();
        builder.Services.AddSingleton<IStudentService, InMemoryStudentService>();
        builder.Services.AddSingleton<ISubjectService, InMemorySubjectService>();
        builder.Services.AddSingleton<IAuthService, InMemoryAuthService>();
        builder.Services.AddSingleton<ThemeState>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
