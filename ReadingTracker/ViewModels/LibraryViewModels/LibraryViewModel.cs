using ReadingTracker.Models.SettingsModels;
using ReadingTracker.Services.LibraryServices;
using ReadingTracker.Services.SettingService;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReadingTracker.ViewModels.LibraryViewModels;

public class LibraryViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Notify change veraibles
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	private MyLibraryService _myLibraryService;
	private AppSettingsService _appSettingsService;
	public ObservableCollection<LibraryBookViewModel> Books => _myLibraryService.Books;
	private LibraryBookViewModel? _selectedBook;
	public LibraryBookViewModel? SelectedBook
	{
		get => _selectedBook;
		set
		{
			_selectedBook = value;
			OnPropertyChanged(nameof(SelectedBook));
			OnPropertyChanged(nameof(IsBookSelected));
		}
	}
	public bool IsBookSelected => SelectedBook != null;
	// Settings
	// Cover size 
	public double CoverWidth
	{
		get
		{
			switch (_appSettingsService.CoverSize)
			{
				case CoverSize.Small:
					return 80;
				case CoverSize.Large:
					return 150;
				default:
					return 110; // Medium
			}
		}
	}
	public double CoverHeight => CoverWidth * 1.5;
	// Library layout - settings
	public int Span => _appSettingsService.Layout == LibraryLayout.Grid ? 2 : 1;
	//public bool IsList => Span != 2;
	// Constructor
	public LibraryViewModel(MyLibraryService myLibraryService, AppSettingsService appSettingsService)
	{
		_myLibraryService = myLibraryService;
		_appSettingsService = appSettingsService;
	}
	// METHODS
	// Notify change method
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
	// Loading & Saving Books from json 
	public Task LoadAsync() => _myLibraryService.LoadAsync();
	public Task SaveAsync() => _myLibraryService.SaveAsync();
	// Loading settings preferences
	public void RefreshSettings()
	{
		// Refresh CoverWidth and Height
		OnPropertyChanged(nameof(CoverWidth));
		//OnPropertyChanged(nameof(CoverHeight));
		// Refresh Library layout
		//OnPropertyChanged(nameof(Span));
		//OnPropertyChanged(nameof(IsList));
	}
}
