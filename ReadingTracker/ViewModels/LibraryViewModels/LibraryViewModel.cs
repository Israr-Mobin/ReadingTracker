
using ReadingTracker.Models.SettingsModels;
using ReadingTracker.Services.LibraryServices;
using ReadingTracker.Services.SettingService;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Diagnostics;

namespace ReadingTracker.ViewModels.LibraryViewModels;

public class LibraryViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Notify change veraibles
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	// Services, books saving and setting saving they are singleton so single instance is shared across app
	private readonly MyLibraryService _myLibraryService;
	private readonly AppSettingsService _appSettingsService;
	// Main Books that is stored and wriiten to json
	public ObservableCollection<LibraryBookViewModel> Books => _myLibraryService.Books;
	// Displayed selection
	private ObservableCollection<LibraryBookViewModel> _displayedBooks = [];
	public ObservableCollection<LibraryBookViewModel> DisplayedBooks
	{
		get => _displayedBooks;
		private set
		{
			_displayedBooks = value;
			OnPropertyChanged(nameof(DisplayedBooks));
		}
	}
	// Loading the books will call the Applyview each time a new book loads so like 50 books will be 50 times so ill add this guard
	// Check out the Loadasync method its applied there and the collectionchanged event of books
	private bool _isLoading;
	private bool _hasLoaded;
	// Selected book the current book
	private DateTime _lastSelectedBookTime; // Protective measure for seelction on boy apply without this time check the book would get unselected on selection
	private LibraryBookViewModel? _selectedBook;
	public LibraryBookViewModel? SelectedBook
	{
		get => _selectedBook;
		set
		{
			_selectedBook = value;
			if (value != null) _lastSelectedBookTime = DateTime.UtcNow; // if we have not selected a valid book 	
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
			return _appSettingsService.CoverSize switch
			{
				CoverSize.Small => 80,
				CoverSize.Large => 160,
				_ => 120,// Medium
			};
		}
	}
	public double CoverHeight => CoverWidth * 1.5;
	// Library layout - computed properties
	public bool IsGrid => _appSettingsService.Layout == LibraryLayout.Grid;
	public ItemsLayout BooksCurrentLayout => IsGrid 
		? new GridItemsLayout(DeviceInfo.Idiom == DeviceIdiom.Phone ? 2 : 4, ItemsLayoutOrientation.Vertical) 
			{ HorizontalItemSpacing = 4, VerticalItemSpacing = 4}
		: new LinearItemsLayout(ItemsLayoutOrientation.Vertical) 
			{ ItemSpacing = 4};
	public string BooksCurrentTemplateString => IsGrid ? "GridTemplate" : "ListTemplate";
	// Sort order
	private SortOrder _currentSort;
	public SortOrder CurrentSort
	{
		get => _currentSort;
		set
		{
			if (_currentSort == value) return;
			_currentSort = value;
			OnPropertyChanged(nameof(CurrentSort));
			ApplyView();
		}
	}
	// Search for library page
	private string _searchText = string.Empty;
	public string SearchText
	{
		get => _searchText;
		set
		{
			_searchText = value;
			OnPropertyChanged(nameof(SearchText));
			ApplyView();
		}
	}
	// Currently selected status
	private string _selectedStatus = "All"; // Default
	public string SelectedStatus
	{
		get => _selectedStatus;
		set
		{
			if (_selectedStatus == value) return; // Protection otherwise this gonna and applyview is kinda heavy
			_selectedStatus = value;
			OnPropertyChanged(nameof(SelectedStatus));
			ApplyView();
		}
	}

	// Commands 
	// Clearing selected book when someone tap other than the book card which will collapse the detail book view
	public Command ClearSelectedBookCommand { get; }
	// Status command
	public Command StatusFilterCommand { get; }
	// Constructor
	public LibraryViewModel(MyLibraryService myLibraryService, AppSettingsService appSettingsService)
	{
		// Services
		_myLibraryService = myLibraryService;
		_appSettingsService = appSettingsService;

		// Clear selection doesnt work if we have press on book the 250 milliseconds make sure we dont close a clikced book
		ClearSelectedBookCommand = new Command(() =>
		{
			if ((DateTime.UtcNow - _lastSelectedBookTime).TotalMilliseconds < 250) return;
			SelectedBook = null;
		});

		// Current sort
		CurrentSort = _appSettingsService.Sort; // Initial choice from settings preferences
												// Call ApplySortToView when the Books List changes

		// When we change the collection we should call the sorts + search + status check
		Books.CollectionChanged += (s, e) => { if (!_isLoading) ApplyView(); }; // wont be called when i am loading the books

		// Clicking on status tag run this 
		StatusFilterCommand = new Command<string>((status) => SelectedStatus = status);
	}
	// METHODS
	// Notify change method
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
	// Loading & Saving Books from json 
	public async Task LoadAsync()
	{
		if (_hasLoaded) return; // apply view wont happen through load

		_isLoading = true;
		try { await _myLibraryService.LoadAsync(); }
		finally { _isLoading = false; } // THis is the only way i found to make this work otherwise the isLoading gonna happen stright
		
		ApplyView();
		_hasLoaded = true;
	}
	public Task SaveAsync() => _myLibraryService.SaveAsync();
	// Loading settings preferences
	public void RefreshSettings()
	{
		// Refresh CoverWidth and Height
		OnPropertyChanged(nameof(CoverWidth));
		OnPropertyChanged(nameof(CoverHeight));

		// Refresh sort if gets changed in settings page
		CurrentSort = _appSettingsService.Sort;
	}
	// Apply view - library search, status labels, sort all of it is done with this 
	public void ApplyView()
	{
		var cmp = StringComparer.CurrentCultureIgnoreCase;
		string text = SearchText.Trim();
		bool searching = SearchText.Length > 0;

		// Make a copy of Books 
		IEnumerable<LibraryBookViewModel> query = Books;

		// Select the ones that match the selected status tag
		if (SelectedStatus != "All")
			query = query.Where(book => book.Status == SelectedStatus);

		// Get Search score if user is searching
		if (searching)
			query = query.Where(book => GetSearchScore(book, text) > 0);

		// sort according to the selected sort option
		query = CurrentSort switch // new type of compact switch
		{
			SortOrder.TitleAZ => query.OrderBy(book => book.Title, cmp),
			SortOrder.AuthorAZ => query.OrderBy(book => book.Authors.FirstOrDefault(), cmp),
			SortOrder.RecentlyCompleted => query.OrderByDescending(book => book.DateCompleted),
			SortOrder.HighestRated => query.OrderByDescending(book => book.Rating),
			_ => query.OrderByDescending(book => book.DateAdded) // Default 
		};

		// Order them according to the search score that we can get it
		if (searching)
			query = query.OrderBy(book => GetSearchScore(book, text));

		// Asign it Displayed Books
		DisplayedBooks = new ObservableCollection<LibraryBookViewModel>(query);
	}
	private static int GetSearchScore(LibraryBookViewModel book, string searchText)
	{
		var cmp = StringComparison.CurrentCultureIgnoreCase;
		if (book.Title.StartsWith(searchText, cmp)) return 1;
		else if (book.Authors.Any(author => author.StartsWith(searchText, cmp))) return 2;
		else if (book.Title.Contains(searchText, cmp)) return 3;
		else if (book.Authors.Any(author => author.Contains(searchText, cmp))) return 4;
		else return 0;
	}
}
