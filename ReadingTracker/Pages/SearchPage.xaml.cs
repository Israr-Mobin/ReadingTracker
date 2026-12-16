using ReadingTracker.ViewModels;

namespace ReadingTracker.Pages;

public partial class SearchPage : ContentPage
{
	// VARIABLES
	// ViewModel
	private SearchViewModel _viewModel;
	public SearchPage(SearchViewModel viewModel)
	{
		InitializeComponent();
		// ViewModel Initialization + Binding context
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}
}