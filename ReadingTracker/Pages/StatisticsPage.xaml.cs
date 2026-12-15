using ReadingTracker.ViewModels;

namespace ReadingTracker.Pages;

public partial class StatisticsPage : ContentPage
{
	// VARIABLES
	// ViewModel
	private StatisticsViewModel ViewModel; 
	public StatisticsPage()
	{
		InitializeComponent();
		// Connecting MVVM
		ViewModel = new StatisticsViewModel();
		BindingContext = ViewModel;
	}
}