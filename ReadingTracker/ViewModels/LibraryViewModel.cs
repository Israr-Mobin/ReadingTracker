
using ReadingTracker.Models.LibraryModels;
using ReadingTracker.Services.LibraryServices;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ReadingTracker.ViewModels;

public class LibraryViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Notify change veraibles
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	private MyLibraryService _myLibraryService;
	public ObservableCollection<LibraryBook> Books => _myLibraryService.Books;
	private LibraryBook? _selectedBook;
	public LibraryBook? SelectedBook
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
}
