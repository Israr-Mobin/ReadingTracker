using ReadingTracker.ViewModels;

namespace ReadingTracker.Pages;

public partial class StatisticsPage : ContentPage
{
	// VARIABLES
	// ViewModel
	private StatisticsViewModel _viewModel; 
	public StatisticsPage(StatisticsViewModel viewModel)
	{
		InitializeComponent();
		// Connecting MVVM
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	// Refreshing all the data when the page appears
	protected override void OnAppearing()
	{
		base.OnAppearing();
		_viewModel.Refresh();
		ProgressBarView.Invalidate(); // redraw the progress ring
	}
}