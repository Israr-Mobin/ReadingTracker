using Microsoft.Extensions.Logging;
using ReadingTracker.Pages;
using ReadingTracker.Services.APIServices;
using ReadingTracker.Services.LibraryServices;
using ReadingTracker.Services.SettingService;
using ReadingTracker.ViewModels;
using ReadingTracker.ViewModels.LibraryViewModels;
using ReadingTracker.ViewModels.SettingsViewModels;
using System.Net;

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
			// API Services // HttpClient just one for all
			builder.Services.AddSingleton( _ =>
			{
				var client = new HttpClient();
				client.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0 (mydailytasker.app@gmail.com)"); // Regestered app so proivde 3 reqeuests per second
				return client;
			});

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

			// Picker follows the windows/yourmachine chosen theme so this overrides it and follow theme from AppTheme
			// Docs -> https://learn.microsoft.com/en-us/dotnet/maui/user-interface/handlers/customize?view=net-maui-10.0
			// Have to read them honestly remeber zero syntax
#if WINDOWS
Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("PickerTheme", (handler, view) =>
{
	var combo = handler.PlatformView;

	void ApplyTheme() => combo.RequestedTheme =
		Microsoft.Maui.Controls.Application.Current?.RequestedTheme == AppTheme.Dark
			? Microsoft.UI.Xaml.ElementTheme.Dark
			: Microsoft.UI.Xaml.ElementTheme.Light;

	combo.Loaded += (s, e) => ApplyTheme();
	combo.DropDownOpened += (s, e) => ApplyTheme();
});
#endif

			return builder.Build();
		}
	}
}
