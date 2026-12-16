using ReadingTracker.Models.APIModels;
using ReadingTracker.Services.APIServices;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using ReadingTracker.Services.LibraryServices;

namespace ReadingTracker.ViewModels;

public class SearchViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Notify change veraibles
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	private OpenLibraryService _openLibraryService;
	private MyLibraryService _myLibraryService;
	private string _searchText = "";
	public string SearchText
	{
		get => _searchText;
		set
		{
			_searchText = value;
			OnPropertyChanged(nameof(SearchText));
		}
	}
	public ObservableCollection<Book> SearchResults { get; set; } = new();
	private bool _isBusy = false;
	public bool IsBusy
	{
		get => _isBusy;
		set
		{
			_isBusy = value;
			OnPropertyChanged(nameof(IsBusy));
		}
	}
	private string _errorMessage = "";
	public string ErrorMessage
	{
		get => _errorMessage;
		set
		{
			_errorMessage = value;
			OnPropertyChanged(nameof(ErrorMessage));
		}
	}
	private string _statusMessage = "";
	public string StatusMessage
	{
		get => _statusMessage;
		set
		{
			_statusMessage = value;
			OnPropertyChanged(nameof(StatusMessage));
		}
	}
	// Selected book detail panel
	private Book? _selectedBook;
	public Book? SelectedBook
	{
		get => _selectedBook;
		set
		{
			_selectedBook = value;
			OnPropertyChanged(nameof(SelectedBook));
			OnPropertyChanged(nameof(IsBookSelected));
		}
	}
	// Calculated property 
	public bool IsBookSelected => SelectedBook != null;

	// Commands
	public Command SearchCommand { get; }
	public Command AddToLibraryCommand { get; }

	// Constructor
	public SearchViewModel(OpenLibraryService openLibraryService, MyLibraryService myLibraryService)
	{
		// DI singleton for more info look at MauiPorgram.cs
		_openLibraryService = openLibraryService;
		_myLibraryService = myLibraryService;
		// Search command - button or entyr completed ill implement it
		SearchCommand = new Command(async () => await SearchBooksAsync());
		// Adding a book to library
		AddToLibraryCommand = new Command(async () => await OnAddToLibrary());
	}

	// METHODS
	// Notify change method
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
	// Search books method runned by searchcommand
	public async Task SearchBooksAsync()
	{
		Debug.WriteLine("SearchBooksAsync running");
		if (string.IsNullOrWhiteSpace(SearchText))
		{
			ErrorMessage = "Please insert valid search text!";
			return;
		}
		Debug.WriteLine("SearchBooksAsync after text");
		try
		{
			Debug.WriteLine("SearchBooksAsync inside try");
			IsBusy = true;
			ErrorMessage = "";

			BookSearchResponse bookSearchResponse = await _openLibraryService.SearchBooksAsync(SearchText);
			
			if (bookSearchResponse != null)
			{
				SearchResults.Clear();
				SelectedBook = null;
				foreach (Book book in bookSearchResponse.Books)
				{
					SearchResults.Add(book);
				}
			}
		}
		catch (Exception e)
		{
			ErrorMessage = e.Message;
		}
		finally
		{
			IsBusy = false;
		}
	}
	// Adding to my library
	public async Task OnAddToLibrary()
	{
		if (SelectedBook == null) return;

		bool added = await _myLibraryService.AddAsync(SelectedBook);
		StatusMessage = added ? "": "That book is already in your library.";
	}
}
