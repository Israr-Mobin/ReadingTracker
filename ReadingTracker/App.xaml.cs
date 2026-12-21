using Microsoft.Extensions.DependencyInjection;
using ReadingTracker.Services.SettingService;

namespace ReadingTracker
{
	public partial class App : Application
	{
		public App(AppSettingsService appSettingsService)
		{
			InitializeComponent();
			UserAppTheme = appSettingsService.Theme; // Apply initial saved theme
		}

		protected override Window CreateWindow(IActivationState? activationState)
		{
			return new Window(new AppShell());
		}
	}
}