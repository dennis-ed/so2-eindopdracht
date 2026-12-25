using CommunityToolkit.Mvvm.Messaging;       // IMessenger
using Kerstlijst.Domain.Interfaces;
using Kerstlijst.Domain.Services;            // PersoonService & GeschenkService
using Kerstlijst.Persistence.Repositories;   // LiteDB repositories
using LiteDB;                                // LiteDatabase

using Microsoft.Extensions.Logging;

namespace Kerstlijst;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif
        
        // Pad naar DB
        string databasePath = Path.Combine(FileSystem.AppDataDirectory, "kerstlijst.db");
        
        // Database
        // Maakt DB in 1 keer wanneer het voor het eerst nodig is
        builder.Services.AddSingleton(_ => new LiteDatabase(databasePath));
        
        // Repositories: bewaren en ophalen
        // I..Repo gevraagd & LiteDb...Repo gekregen
        builder.Services.AddSingleton<IPersoonRepository, LiteDbPersoonRepository>();
        builder.Services.AddSingleton<IGeschenkRepository, LiteDbGeschenkRepository>();
        
        // Messenger
        builder.Services.AddSingleton<IMessenger, WeakReferenceMessenger>();
        
        // Services
        // Telkens nieuw object maken (services bewaren geen gegevens)
        builder.Services.AddTransient<IPersoonService, PersoonService>();
        builder.Services.AddTransient<IGeschenkService, GeschenkService>();
        
        return builder.Build();
    }
}