namespace ReadingTracker.Models.APIModels;

using System.Text.Json.Serialization;
using Models.LibraryModels;

public class BookSearchResponse
{
	// VARIABLES
	[JsonPropertyName("numFound")]
	public int NumFound { get; set; }
	[JsonPropertyName("docs")]
	public List<Book> Books { get; set; } = new();
}
