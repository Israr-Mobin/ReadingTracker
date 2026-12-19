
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
	// Services, books saving and setting saving they are singleton so single instance is shared across app
	private MyLibraryService _myLibraryService;
	private AppSettingsService _appSettingsService;
	// Main Books that is stored and wriiten to json
	public ObservableCollection<LibraryBookViewModel> Books => _myLibraryService.Books;
	// Displayed selection
	private List<LibraryBookViewModel> _displayedBooks = new();
	public List<LibraryBookViewModel> DisplayedBooks
	{
		get => _displayedBooks;
		private set
		{
			_displayedBooks = value;
			OnPropertyChanged(nameof(DisplayedBooks));
		}
	}
	// Selected book the current book
	private DateTime _lastSelectedBookTime; // Protective measure for seelction on boy apply without this time check the book would get unselected on selection
	private LibraryBookViewModel? _selectedBook;
	public LibraryBookViewModel? SelectedBook
	{
		get => _selectedBook;
		set
		{
			_selectedBook = value;
			if (value != null) _lastSelectedBookTime = DateTime.UtcNow; // if we have selected a valid book 	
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
	public bool IsGrid => _appSettingsService.Layout == LibraryLayout.Grid;
	public ItemsLayout BooksCurrentLayout => IsGrid ? new GridItemsLayout(2, ItemsLayoutOrientation.Vertical) : new LinearItemsLayout(ItemsLayoutOrientation.Vertical);
	public string BooksCurrentTemplateString => IsGrid ? "GridTemplate" : "ListTemplate";
	// Sort order
	private SortOrder _currentSort;
	public SortOrder CurrentSort
	{
		get => _currentSort;
		set
		{
			_currentSort = value;
			OnPropertyChanged(nameof(CurrentSort));
			ApplySortToView();
		}
	}
	// Commands 
	// Clearing selected book when someone tap other than the book card which will collapse the detail book view
	public Command ClearSelectedBookCommand { get; }
	// Constructor
	public LibraryViewModel(MyLibraryService myLibraryService, AppSettingsService appSettingsService)
	{
		_myLibraryService = myLibraryService;
		_appSettingsService = appSettingsService;
		ClearSelectedBookCommand = new Command(() =>
		{
			if ((DateTime.UtcNow - _lastSelectedBookTime).TotalMilliseconds < 250) return;
			SelectedBook = null;
		});
		CurrentSort = _appSettingsService.Sort; // Initial choice from settings preferences
		// Call ApplySortToView when the Books List changes
		Books.CollectionChanged += (s, e) => ApplySortToView();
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
		await _myLibraryService.LoadAsync();
		ApplySortToView();
	}
	public Task SaveAsync() => _myLibraryService.SaveAsync();
	// Loading settings preferences
	public void RefreshSettings()
	{
		// Refresh CoverWidth and Height
		OnPropertyChanged(nameof(CoverWidth));
		OnPropertyChanged(nameof(CoverHeight));
	}
	// Sort applying to the displayed books
	public void ApplySortToView()
	{
		IEnumerable<LibraryBookViewModel> query = Books; // query which is Books to sort Enumerable through research it is like parent of List and others 
		var cmp = StringComparer.CurrentCultureIgnoreCase; // Its a comparer, taking culture into account, its language aware and doesnt care a or A

		switch (CurrentSort)
		{
			case (SortOrder.TitleAZ):
				query = query.OrderBy(book => book.Title, cmp);
				break;
			case (SortOrder.AuthorAZ):
				query.OrderBy(book => book.Author, cmp);
				break;
			case (SortOrder.RecentlyAdded):
				query = query.OrderByDescending(book => book.DateAdded);
				break;
			case (SortOrder.RecentlyCompleted):
				query = query.OrderByDescending(book => book.DateCompleted);
				break;
			case (SortOrder.HighestRated):
				query = query.OrderByDescending(book => book.Rating);
				break;
			default:
				break;
		}

		DisplayedBooks = query.ToList();
	}
}
