using ReadingTracker.Models.SettingsModels;
using ReadingTracker.ViewModels;

namespace ReadingTracker.Pages;

public partial class SearchPage : ContentPage
{
	// VARIABLES
	// ViewModel
	private readonly SearchViewModel _viewModel;
	public SearchPage(SearchViewModel viewModel)
	{
		InitializeComponent();
		// ViewModel Initialization + Binding context
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	// Loading Books when page appears
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		// Layout change through settings heppens or not we call to update regardless
		BooksCollection.ItemTemplate = (DataTemplate)Application.Current?.Resources[_viewModel.BooksCurrentTemplateString];
		BooksCollection.ItemsLayout = _viewModel.BooksCurrentLayout;
	}
}