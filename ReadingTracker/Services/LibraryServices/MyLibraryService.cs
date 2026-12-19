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
	private bool _isLoaded;
	public ObservableCollection<LibraryBookViewModel> Books { get; } = new();

	// METHODS
	// Load from json
	public async Task LoadAsync()
	{
		if (_isLoaded) return;
		_isLoaded = true;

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
			DateAdded = DateTime.UtcNow
		};

		AddWrapper(libraryBook);
		await SaveAsync();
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
		string json = JsonSerializer.Serialize(Books.Select(lbvm => lbvm.Book).ToList());
		await File.WriteAllTextAsync(_path, json);
	}
}
