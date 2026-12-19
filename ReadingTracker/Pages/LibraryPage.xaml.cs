using ReadingTracker.Models.SettingsModels;
using ReadingTracker.Services.LibraryServices;
using ReadingTracker.ViewModels.LibraryViewModels;

namespace ReadingTracker.Pages;

public partial class LibraryPage : ContentPage
{
	// VARIABLES
	// Properties + Fields
	private bool? _lastIsGrid; // Temprory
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
		if (_lastIsGrid != _viewModel.IsGrid)
		{
			_lastIsGrid = _viewModel.IsGrid;
			BooksCollection.ItemTemplate = (DataTemplate)Resources[_viewModel.BooksCurrentTemplateString];
			BooksCollection.ItemsLayout = _viewModel.BooksCurrentLayout;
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
}
