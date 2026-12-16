
using ReadingTracker.Models.APIModels;
using System;
using System.Collections.Generic;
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
			"&limit=20";

		HttpResponseMessage response = await _httpClient.GetAsync(url);
		string json = await response.Content.ReadAsStringAsync();
		BookSearchResponse? bookSearchResponse = JsonSerializer.Deserialize<BookSearchResponse>(json);

		return bookSearchResponse;
	}
}
