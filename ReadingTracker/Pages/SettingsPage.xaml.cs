using ReadingTracker.ViewModels.SettingsViewModels;

namespace ReadingTracker.Pages;

public partial class SettingsPage : ContentPage
{
	// VARIABLES
	// Properties + Fields
	private SettingsViewModel _viewModel;
	public SettingsPage(SettingsViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}
}