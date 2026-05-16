using EventApp.Mobile.Pages;
using EventApp.Mobile.Services;
using Microsoft.Extensions.Logging;

namespace EventApp.Mobile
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
                });

            // HttpClient - API adresi (arkadaş bağlayınca güncellenecek)
            builder.Services.AddSingleton(sp => new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7001/")
            });

            // Services
            builder.Services.AddSingleton<IUserService, UserService>();
            builder.Services.AddSingleton<IEventService, EventService>();
            builder.Services.AddSingleton<ITicketService, TicketService>();

            // Pages
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<ChangePasswordPage>();
            builder.Services.AddTransient<MainMenuPage>();
            builder.Services.AddTransient<EventListPage>();
            builder.Services.AddTransient<EventCreatePage>();
            builder.Services.AddTransient<EventEditPage>();
            builder.Services.AddTransient<EventDetailPage>();
            builder.Services.AddTransient<TicketPurchasePage>();
            builder.Services.AddTransient<MyTicketsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}