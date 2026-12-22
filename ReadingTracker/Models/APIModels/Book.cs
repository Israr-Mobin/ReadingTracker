using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ReadingTracker.Models.APIModels;
public class Book
{
	// VARIABLES
	// Properties + Fields
	[JsonPropertyName("key")]
	public string Key { get; set; } = "";
	[JsonPropertyName("title")]
	public string Title { get; set; } = "";
	[JsonPropertyName("author_name")]
	public List<string> Authors { get; set; } = new();
	public string AuthorsStringVersion => Authors.Count > 0 ? string.Join(", ", Authors) : "Unknown author";
	[JsonPropertyName("first_publish_year")]
	public int? FirstPublishYear { get; set; }
	[JsonPropertyName("cover_i")]
	public int? CoverId { get; set; }
	[JsonPropertyName("edition_count")]
	public int? EditionCount { get; set; }
	[JsonPropertyName("number_of_pages_median")]
	public int? PagesCount { get; set; }
	public string CoverImageUrl => CoverId.HasValue ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg" : "no_book_cover.jpg";	
}
