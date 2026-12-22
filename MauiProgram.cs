using LibraryApp.Data;
using LibraryApp.ViewModels;
using LibraryApp.Views;
using Microsoft.Extensions.Logging;
using LibraryApp.Services;

namespace LibraryApp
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            string databasePath = Path.Combine(FileSystem.AppDataDirectory, "library.db3");
            builder.Services.AddSingleton<ILibraryRepository>(_ => new SqliteLibraryRepository(databasePath));
            builder.Services.AddSingleton<BooksViewModel>();
            builder.Services.AddSingleton<BooksPage>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<MembersViewModel>();
            builder.Services.AddSingleton<MembersPage>();

            builder.Services.AddTransient<ChooseMemberViewModel>();
            builder.Services.AddTransient<ChooseMemberPage>();

            return builder.Build();
        }
    }
}
