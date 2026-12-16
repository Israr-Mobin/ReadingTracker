
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ReadingTracker.Models.LibraryModels;

[JsonConverter(typeof(JsonStringEnumConverter))] // Makes it saves as the constant text e.g Reading instead 0 or 1 (index)
public enum ReadingStatus { WantToRead, Reading, Completed }
public class LibraryBook
{
	// VARIABLES
	// Properties + Fields
	public string Key { get; set; } = "";
	public string Title { get; set; } = "";
	public List<string> Authors { get; set; } = new();
	public int? FirstPublishYear { get; set; }
	[JsonIgnore]
	public string AuthorAndYear
	{
		get
		{
			string authorText = Authors.Count > 0 ? string.Join(", ", Authors) : "Unknown author";
			string yearText = FirstPublishYear.HasValue ? $"first published {FirstPublishYear}" : "Publication year unknown";
			return $"{authorText} · {yearText}";
		}
	}
	public int? CoverId { get; set; }
	[JsonIgnore] // Computer property so saving to json this property will not be saved since its no need
	public string CoverImageUrl => CoverId.HasValue ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg" : "no_book_cover.jpg";
	public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead;
	[JsonIgnore] // Computed properties are ignored when saving since they depend on other properties
	public string StatusText
	{
		get
		{
			switch(Status)
			{
				case ReadingStatus.Reading:
					return "Currently Reading";
				case ReadingStatus.Completed:
					return "Completed";
				default:
					return "Want to Read";
			}
		}
	}
	public int PageCount { get; set; }
	public int CurrentPage { get; set; }
	[JsonIgnore]
	public string PageProgress => $"Page {CurrentPage} of {PageCount}";
	[JsonIgnore] // Computed property should be ignored when saving to json
	public double ProgressBarProgress => PageCount > 0 ? Math.Min(1.0, (double)CurrentPage / PageCount) : 0;
	public int? Rating { get; set; } // 1-5 each 
	[JsonIgnore]
	public string RatingStars
	{
		get
		{
			int rating = Math.Clamp(Rating ?? 0, 0, 5); // min=0, max=5, if null then 0
			return new string('★', rating) + new string('☆', 5 - rating);
		}
	}
	public string Review { get; set; } = "";
}