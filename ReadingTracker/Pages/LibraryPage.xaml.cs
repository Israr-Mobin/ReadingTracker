using ReadingTracker.Models.SettingsModels;
using ReadingTracker.Services.LibraryServices;
using ReadingTracker.ViewModels.LibraryViewModels;

namespace ReadingTracker.Pages;

public partial class LibraryPage : ContentPage
{
	// VARIABLES
	// Properties + Fields
	// ViewModel
	private LibraryViewModel _viewModel;
	public LibraryPage(LibraryViewModel viewModel)
	{
		InitializeComponent();
		// ViewModel Initlization + context binding
		_viewModel = viewModel;
		BindingContext = _viewModel;
		// If the sort is changed in the library page the event gonna run this event handler which assigns selected value to CurrentSort
		SortPicker.SelectedIndexChanged += (s, e) =>
		{
			if (SortPicker.SelectedItem is SettingOption option && option.Value is SortOrder order)
				_viewModel.CurrentSort = order;
		};
	}
	// METHODS
	// Loading Books when page appears
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		_viewModel.RefreshSettings();
		// Layout change through settings heppens or not we call to update regardless
		var template = (DataTemplate)Application.Current?.Resources[_viewModel.BooksCurrentTemplateString];
		if (BooksCollection.ItemTemplate != template) // Only loads if the user changes it
		{
			BooksCollection = BooksViewBuilder.Rebuild(BooksCollection, template, _viewModel.BooksCurrentLayout, "DisplayedBooks");
		}
		
		// Initial picker value 
		SortPicker.SelectedItem = SettingOptions.Sort.FirstOrDefault(option => Equals(option.Value, _viewModel.CurrentSort)); 
		await _viewModel.LoadAsync(); // Load books
	}
	protected override async void OnDisappearing()
	{
		base.OnDisappearing();
		await _viewModel.SaveAsync();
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
