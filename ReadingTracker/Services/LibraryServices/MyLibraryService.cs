using ReadingTracker.Models.APIModels;
using ReadingTracker.Models.LibraryModels;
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
	public ObservableCollection<LibraryBook> Books { get; } = new();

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
			Books.Add(book);
	}

	// Adding book
	public async Task<bool> AddAsync(Book book)
	{
		await LoadAsync();

		if (Books.Any(b => b.Key == book.Key))
			return false;

		Books.Add(new LibraryBook
		{
			Key = book.Key,
			Title = book.Title,
			Authors = book.Authors,
			FirstPublishYear = book.FirstPublishYear,
			CoverId = book.CoverId,
			PageCount = book.PagesCount ?? 0,
			Status = ReadingStatus.WantToRead
		});

		await SaveAsync();
		return true;
	}

	public async Task SaveAsync()
	{
		string json = JsonSerializer.Serialize(Books.ToList());
		await File.WriteAllTextAsync(_path, json);
	}
}
