using ReadingTracker.Services.LibraryServices;
using ReadingTracker.ViewModels;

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
}
