using ReadingTracker.Services.LibraryServices;
using ReadingTracker.ViewModels.LibraryViewModels;

namespace ReadingTracker.Pages;

public partial class LibraryPage : ContentPage
{
	// VARIABLES
	// ViewModel
	private LibraryViewModel _viewModel;
	public LibraryPage(LibraryViewModel viewModel)
	{
		InitializeComponent();
		// ViewModel Initlization + context binding
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}
	// METHODS
	// Loading Books when page appears
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		_viewModel.RefreshSettings(); 
		await _viewModel.LoadAsync(); // Load books
	}
	protected override async void OnDisappearing()
	{
		base.OnDisappearing();
		await _viewModel.SaveAsync();
	}
}
