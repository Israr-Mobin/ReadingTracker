using ReadingTracker.Models.SettingsModels;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker.Services.SettingService;
using System.Diagnostics;
namespace ReadingTracker.ViewModels.SettingsViewModels;

public class SettingsViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Notify change veraibles
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	public List<SettingsRowViewModel> SettingRows { get; }
	// Constructor
	public SettingsViewModel(AppSettingsService currentSettings)
	{
		// Each row is new SettingRowViewModel() underneth - easy syntax down one
		SettingRows = new()
		{
			// ! mean trust me compiler this is not null
			new("App Theme", "Choose your preferred appearance", 
				SettingOptions.Theme, currentSettings.Theme, newOption => currentSettings.Theme = (AppTheme)newOption.Value!),
			new("Book cover size", "Adjust the size of book covers",
				SettingOptions.CoverSize, currentSettings.CoverSize, newOption => currentSettings.CoverSize = (CoverSize)newOption.Value!),
			new("Library view", "Choose how books are displayed",
				SettingOptions.Layout, currentSettings.Layout, newOption => currentSettings.Layout = (LibraryLayout)newOption.Value!),
			new("Sort order", "Choose how books are organised",
				SettingOptions.Sort, currentSettings.Sort, newOption => currentSettings.Sort = (SortOrder)newOption.Value!),
			new("Annual reading goal", "Set your yearly book target",
				SettingOptions.Goal, currentSettings.AnnualGoal, newOption => currentSettings.AnnualGoal = (int)newOption.Value!)
		};
	}

	// METHODS
	// Notify change method
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
