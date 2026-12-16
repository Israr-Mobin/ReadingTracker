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

		// ProgressBarChart recreation lambda
		_viewModel.PropertyChanged += (s, e) =>
		{
			if (e.PropertyName == nameof(_viewModel.ProgressBarProgress))
			{
				ProgressBarView.Invalidate();
			}
		};
	}
}