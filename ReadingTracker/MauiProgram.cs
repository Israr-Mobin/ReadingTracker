using Microsoft.Extensions.Logging;
using ReadingTracker.Pages;
using ReadingTracker.Services.APIServices;
using ReadingTracker.Services.LibraryServices;
using ReadingTracker.Services.SettingService;
using ReadingTracker.ViewModels;
using ReadingTracker.ViewModels.LibraryViewModels;
using ReadingTracker.ViewModels.SettingsViewModels;

namespace ReadingTracker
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
			// DI (Dependency injection)
			// API Services
			builder.Services.AddSingleton<HttpClient>(); // HttpClient just one for all
			builder.Services.AddSingleton<OpenLibraryService>(); // Reading API library
			// Services
			builder.Services.AddSingleton<MyLibraryService>(); // MyLibrary where i have my books both search and library can interact with 
			builder.Services.AddSingleton<AppSettingsService>();

			// ViewModel
			builder.Services.AddTransient<LibraryViewModel>();
			builder.Services.AddTransient<SearchViewModel>();
			builder.Services.AddTransient<SettingsViewModel>();
			builder.Services.AddTransient<StatisticsViewModel>();

			// Pages
			builder.Services.AddTransient<LibraryPage>();
			builder.Services.AddTransient<SearchPage>();
			builder.Services.AddTransient<SettingsPage>();
			builder.Services.AddTransient<StatisticsPage>();

			return builder.Build();
		}
	}
}
