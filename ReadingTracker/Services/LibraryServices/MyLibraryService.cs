using ReadingTracker.Models.APIModels;
using ReadingTracker.Models.LibraryModels;
using ReadingTracker.ViewModels.LibraryViewModels;
using System;

using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;

namespace ReadingTracker.Services.LibraryServices;

public class MyLibraryService
{
	// VARIABLES
	// Properties + Fields
	private readonly string _path = Path.Combine(FileSystem.Current.AppDataDirectory, "mylibrary.json");
	private Task? _loadTask;
	public ObservableCollection<LibraryBookViewModel> Books { get; } = new();
	private readonly HttpClient _httpClient;
	private readonly SemaphoreSlim _saveLock = new(1, 1);// This is a lock in case 2 saves write to library.json at the same time

	// Cosntructor need it for CoverCache since it takes the http
	public MyLibraryService(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	// METHODS
	// Single point of access to all Readload async
	public Task LoadAsync()
	{
		if (_loadTask == null)
			_loadTask = ReadBooksAsync();
		return _loadTask;
	}
	// Read books from json
	private async Task ReadBooksAsync()
	{
		if (!File.Exists(_path)) return;

		string json = await File.ReadAllTextAsync(_path);
		List<LibraryBook>? list = JsonSerializer.Deserialize<List<LibraryBook>>(json);

		if (list == null) return;

		foreach (LibraryBook book in list)
			AddWrapper(book);
	}

	// Adding book
	public async Task<bool> AddAsync(Book book)
	{
		await LoadAsync();

		if (Books.Any(vm => vm.Book.Key == book.Key))
			return false;

		LibraryBook libraryBook = new LibraryBook
		{
			Key = book.Key,
			Title = book.Title,
			Authors = book.Authors,
			FirstPublishYear = book.FirstPublishYear,
			CoverId = book.CoverId,
			PageCount = book.PagesCount ?? 0,
			DateAdded = DateTime.UtcNow,
			Status = "Want to Read" // Default status
		};

		AddWrapper(libraryBook);
		await SaveAsync();
		// Downloading the image in the background if i put async it send the statusmessage of added late which is risky
		// Cause i was able to switch to another book detail panel and then the message arrived 
		_ = CoverCache.SaveAsync(_httpClient, libraryBook.CoverId);
		return true;
	}
	
	// Wrap it in LibraryBookViewModel 
	public void AddWrapper(LibraryBook libraryBook)
	{
		LibraryBookViewModel libraryBookViewModel = new LibraryBookViewModel(libraryBook);
		Books.Add(libraryBookViewModel);
	}

	// Save to json file
	public async Task SaveAsync()
	{
		await LoadAsync(); // Its protective measures if save clicked before load heppend than empty json can be saved
		await _saveLock.WaitAsync();// wait for any save already running to finish
		try
		{
			string json = JsonSerializer.Serialize(Books.Select(lbvm => lbvm.Book).ToList());
			await File.WriteAllTextAsync(_path, json);
		}
		finally
		{
			_saveLock.Release();
		}
	}
}
