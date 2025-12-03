using MauiApp1.Services;
using Microsoft.Extensions.Logging;

namespace MauiApp1
{
    public static class MauiProgram
    {
        public static MauiApp Current { get; private set;}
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

#if DEBUG
    		builder.Logging.AddDebug();

            // Defina o caminho do banco de dados
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "books.db3");

            // Registre o caminho do banco de dados como um serviço
            builder.Services.AddSingleton(dbPath);

            builder.Services.AddSingleton<BookService>();
            Current = builder.Build();
#endif

            return builder.Build();
        }
    }
}
