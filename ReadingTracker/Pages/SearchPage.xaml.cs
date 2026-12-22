using ReadingTracker.Models.SettingsModels;
using ReadingTracker.Services.LibraryServices;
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
		var template = (DataTemplate)Application.Current?.Resources[_viewModel.BooksCurrentTemplateString];
		if (BooksCollection.ItemTemplate != template)
		{
			BooksCollection = BooksViewBuilder.Rebuild(BooksCollection, template, _viewModel.BooksCurrentLayout, "SearchResults");
		}
	}

	// Page layout size applying it through the static class 
	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		DetailsPanelLayout.Apply(DetailsPanel, width);
	}
	// Android back button functionality
	protected override bool OnBackButtonPressed()
	{
		if (_viewModel.IsBookSelected)
		{
			_viewModel.ClearSelectedBookCommand.Execute(null);
			return true;
		}
		return base.OnBackButtonPressed();
	}
}