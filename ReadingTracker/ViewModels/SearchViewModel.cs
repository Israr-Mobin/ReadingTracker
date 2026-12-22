using ReadingTracker.Models.APIModels;
using ReadingTracker.Models.SettingsModels;
using ReadingTracker.Services.APIServices;
using ReadingTracker.Services.LibraryServices;
using ReadingTracker.Services.SettingService;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ReadingTracker.ViewModels;

public class SearchViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Notify change veraibles
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	// API service instance and libraryservice which holds the books as well
	private OpenLibraryService _openLibraryService;
	private MyLibraryService _myLibraryService;
	private AppSettingsService _appSettingsService;
	// Search text of api
	private DateTime _lastSearchText;
	private string _searchText = "";
	public string SearchText
	{
		get => _searchText;
		set
		{
			_searchText = value;
			if (value != null) _lastSearchText = DateTime.UtcNow;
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
	private DateTime _lastSelectedBookTime;
	private Book? _selectedBook;
	public Book? SelectedBook
	{
		get => _selectedBook;
		set
		{
			_selectedBook = value;
			if (value != null) _lastSelectedBookTime = DateTime.UtcNow;
			OnPropertyChanged(nameof(SelectedBook));
			OnPropertyChanged(nameof(IsBookSelected));
			StatusMessage = ""; // Clear message
		}
	}
	// Calculated property 
	public bool IsBookSelected => SelectedBook != null;
	// settings layout - computed properties
	public bool IsGrid => _appSettingsService.Layout == LibraryLayout.Grid;
	// On Andrioud its gonna be 2 spans each book so only 2 books per line while in pc/others its gonna 4 books in line
	public ItemsLayout BooksCurrentLayout => IsGrid
		? new GridItemsLayout(DeviceInfo.Idiom == DeviceIdiom.Phone ? 2 : 4, ItemsLayoutOrientation.Vertical)
		{ HorizontalItemSpacing = 8, VerticalItemSpacing = 8 }
		: new LinearItemsLayout(ItemsLayoutOrientation.Vertical)
		{ ItemSpacing = 8 };
	public string BooksCurrentTemplateString => IsGrid ? "SearchGridTemplate" : "SearchListTemplate";
	// Commands
	public Command SearchCommand { get; }
	public Command AddToLibraryCommand { get; }
	public Command ClearSelectedBookCommand { get; }

	// Constructor
	public SearchViewModel(OpenLibraryService openLibraryService, MyLibraryService myLibraryService, AppSettingsService appSettingsService)
	{
		// DI singleton for more info look at MauiPorgram.cs
		_openLibraryService = openLibraryService;
		_myLibraryService = myLibraryService;
		_appSettingsService = appSettingsService;
		// Search command - button or entyr completed ill implement it
		SearchCommand = new Command(async () => await SearchBooksAsync());
		// Adding a book to library
		AddToLibraryCommand = new Command(async () => await OnAddToLibrary());

		// Clearing Book command
		ClearSelectedBookCommand = new Command(() =>
		{
			if ((DateTime.UtcNow - _lastSelectedBookTime).TotalMilliseconds < 250) return; // Clicked a book dont run clearselection
			if ((DateTime.UtcNow - _lastSearchText).TotalMilliseconds < 250) return; // Search is clicked dont cancel
			SelectedBook = null;
		});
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
		if (string.IsNullOrWhiteSpace(SearchText))
		{
			ErrorMessage = "Please insert valid search text!";
			return;
		}
		try
		{
			IsBusy = true;
			ErrorMessage = "";

			BookSearchResponse? bookSearchResponse = await _openLibraryService.SearchBooksAsync(SearchText);
			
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
		Book? book = SelectedBook;// Remeber the book
		if (book == null) return;

		StatusMessage = "Downloading..."; 
		bool added = await _myLibraryService.AddAsync(book);

		// The user might switch books so message should only go to same book
		if (SelectedBook == book)
			StatusMessage = added ? "Added to library!" : "That book is already in your library.";
	}
}
