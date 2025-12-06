using Microsoft.Extensions.Logging;
using PApp.Models;
using PApp.Services;
using PApp.ViewModels;
using ZXing.Net.Maui.Controls;

namespace PApp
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .UseBarcodeReader();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddSingleton<QrState>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<StudentViewModel>();
            builder.Services.AddTransient<FacultyViewModel>();
            builder.Services.AddTransient<AdminViewModel>();
            builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
            {
                client.BaseAddress = new Uri("https://smp21.pythonanywhere.com/");
            });
            builder.Services.AddSingleton<LoginService>();
            builder.Services.AddSingleton<FacultyService>();
            builder.Services.AddSingleton<StudentService>();
            builder.Services.AddSingleton<AdminService>();
            builder.Services.AddSingleton<LocationService>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
