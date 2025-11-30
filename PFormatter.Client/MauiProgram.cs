using Microsoft.Extensions.Logging;
using PFormatter.App.Services;
using PFormatter.Client.Services;

namespace PFormatter.Client
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddScoped(sp =>
            new HttpClient
            {
                BaseAddress = new Uri("https://pformatter-apim.azure-api.net/api/")
            });
            builder.Services.AddScoped<AiService>();
            builder.Services.AddSingleton<NoteService>();
            builder.Services.AddSingleton<ToDoService>();

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
