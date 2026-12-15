namespace ReadingTracker;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("library", typeof(Pages.LibraryPage));
		Routing.RegisterRoute("search", typeof(Pages.SearchPage));
		Routing.RegisterRoute("statistics", typeof(Pages.StatisticsPage));
		Routing.RegisterRoute("settings", typeof(Pages.SettingsPage));
	}
}
