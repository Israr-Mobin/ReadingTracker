
using ReadingTracker.Models.APIModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ReadingTracker.Services.APIServices;

public class OpenLibraryService
{
	// VARIABLES
	// Properties + Fields
	private readonly HttpClient _httpClient;

	// Constructor
	public OpenLibraryService(HttpClient httpClient)
	{
		/* DI (Dependency injection) check MauiProgram.cs */
		_httpClient = httpClient;
	}

	// METHODS
	// Read response 
	public async Task<BookSearchResponse> SearchBooksAsync(string title)
	{
		/* url string has certain fields that i ill be having in my Book object 
		 limit is applied as well, default is 20 */
		string url = $"https://openlibrary.org/search.json" +
			$"?title={Uri.EscapeDataString(title)}" +
			"&fields=key,title,author_name,first_publish_year,cover_i,edition_count,number_of_pages_median" +
			"&limit=20"; // Limit is applied i didnt wanted to but according to brief we have to i think

		// One saved file for each search term
		string name = Uri.EscapeDataString(title.Trim());
		string path = Path.Combine(FileSystem.AppDataDirectory, "cached_searches", $"search_{name}.json");

		// Reuse results less then a week
		if (File.Exists(path) && DateTime.Now - File.GetLastWriteTime(path) < TimeSpan.FromDays(7))
			return JsonSerializer.Deserialize<BookSearchResponse>(await File.ReadAllTextAsync(path));

		try
		{
			HttpResponseMessage response = await _httpClient.GetAsync(url);
			string json = await response.Content.ReadAsStringAsync();
			BookSearchResponse? bookSearchResponse = JsonSerializer.Deserialize<BookSearchResponse>(json);
			Directory.CreateDirectory(Path.Combine(FileSystem.AppDataDirectory, "cached_searches")); // Makes it if doesnt exit otherwise just do nothing
			await File.WriteAllTextAsync(path, json); // Saving it json
			return bookSearchResponse;
		}
		catch(Exception e) when (File.Exists(path))// file not found error is raised at start event if it doesnt exist so thie when will save it
		{
			// If reading online failes then we read from save if exists
			return JsonSerializer.Deserialize<BookSearchResponse>(await File.ReadAllTextAsync(path));
		}
	}
}
