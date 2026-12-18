using ReadingTracker.Models.LibraryModels;
using ReadingTracker.Services.LibraryServices;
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
	// Constructor
	public LibraryViewModel(MyLibraryService myLibraryService)
	{
		_myLibraryService = myLibraryService;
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
}
