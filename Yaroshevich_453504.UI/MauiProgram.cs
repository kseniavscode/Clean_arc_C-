using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Yaroshevich.Application;
using Yaroshevich.Persistence;
using Yaroshevich.Persistence.Data;
using Yaroshevich_453504.UI.Pages;
using Yaroshevich_453504.UI.ViewModels;
using Yaroshevich.FileAccess;


namespace Yaroshevich_453504.UI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {

            string settingsStream = "Yaroshevich_453504.UI.appsettings.json";
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Font Awesome 7 Free-Regular-400.otf", "FontAwesomeRegular");
                    fonts.AddFont("Font Awesome 7 Free-Solid-900.otf", "FontAwesomeSolid");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            var a = Assembly.GetExecutingAssembly();
            using var stream = a.GetManifestResourceStream(settingsStream);
            builder.Configuration.AddJsonStream(stream);

            var connStr = builder.Configuration.GetConnectionString("SqliteConnection");
            string dataDirectory = FileSystem.Current.AppDataDirectory + "/";

            connStr = String.Format(connStr, dataDirectory);

            var options = new DbContextOptionsBuilder<AppDbContext>()
                   .UseSqlite(connStr)
                   .Options;

            

            builder.Services.AddPersistence(options).AddApplication().RegisterPages().RegisterViewModel().AddFileAccess();
            DbInitializer.Initialize(builder.Services.BuildServiceProvider()).Wait();


            return builder.Build();
        }
    }
}
