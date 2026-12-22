using ReadingTracker.Models.LibraryModels;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Diagnostics;

namespace ReadingTracker.ViewModels.LibraryViewModels;

public class LibraryBookViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Notification interface instance
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	// Book itself
	private readonly LibraryBook _book;
	public LibraryBook Book => _book;
	// Properties that need to be set through the front when user changes something
	// Readonly, see throughs
	public string Title => _book.Title;
	public List<string> Authors => _book.Authors; // We need first element ill need it for AuthorAZ 
	public string AuthorAndYear => _book.AuthorAndYear;
	public string CoverImageUrl => _book.CoverImageUrl;
	public int PageCount
	{
		get => _book.PageCount;
		set
		{
			if (value < 0 || value == _book.PageCount) return;
			_book.PageCount = value;
			OnPropertyChanged(nameof(PageCount));
			OnPropertyChanged(nameof(PageProgress));
			OnPropertyChanged(nameof(ProgressBarProgress));
		}
	}
	// Changes happens through UI
	public int CurrentPage
	{
		get => _book.CurrentPage;
		set
		{
			if (value < 0 || value > PageCount || value == _book.CurrentPage) return;
			_book.CurrentPage = value;
			_book.Status = _book.StatusFromPage();
			NotifyReadingChanged();
		}
	}
	public string Status
	{
		get => _book.Status;
		set
		{
			// Changes now user can assign as well
			if (value == null || value == _book.Status) return;
			_book.Status = value;
			if (value == "Completed" && PageCount > 0) _book.CurrentPage = PageCount;
			NotifyReadingChanged();
		}
	}
	// Computed, when CurrentPage or Rating change
	public Style? StatusBadgeStyle
	{
		get
		{
			switch (Status)
			{
				case "Completed":
					return GetStyle("BadgeCompleted");
				case "Currently Reading":
					return GetStyle("BadgeReading");
				default:
					return GetStyle("BadgeWant");
			}
		}
	}
	public Style? StatusBadgeTextStyle
	{
		get
		{
			switch (Status)
			{
				case "Completed":
					return GetStyle("BadgeCompletedText");
				case "Currently Reading":
					return GetStyle("BadgeReadingText");
				default:
					return GetStyle("BadgeWantText");
			}
		}
	}
	public string PageProgress => _book.PageProgress;
	public double ProgressBarProgress => _book.ProgressBarProgress;
	public string RatingStars => _book.RatingStars;
	public int? Rating
	{
		get => _book.Rating;
		set
		{
			_book.Rating = value;
			OnPropertyChanged(nameof(Rating));
			OnPropertyChanged(nameof(RatingStars));
			OnPropertyChanged(nameof(RatingStarsTappable));
		}
	}
	// Class for stars that are tappable and store its own star icon and value
	public Dictionary<int, string> RatingStarsTappable
	{
		get
		{
			return Enumerable.Range(1, 5)
					.ToDictionary(
					i => i,									// Key e.g 1-5
					i => i <= (Rating ?? 0) ? "★" : "☆"); // Value e.g ★ or ☆ depend on Rating
		}
	}
	public string Review
	{
		get => _book.Review;
		set
		{
			_book.Review = value;
			OnPropertyChanged(nameof(Review));
		}
	}
	// DateAdded & DateCompleted mainly used in SordOrder
	public DateTime DateAdded => _book.DateAdded;
	public DateTime? DateCompleted => _book.DateCompleted;
	// Command
	// Rating stars command when someone rates taps on star this command runs to set Rating property
	public Command SetRatingCommand { get; }
	// Constructor
	public LibraryBookViewModel(LibraryBook book)
	{
		_book = book;
		SetRatingCommand = new Command<int>(SetRating);
	}

	// METHODS
	// Property changed interface method that hsould be called when something changes
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
	// StatusBadge style finder look into Style.xaml inside resources
	private static Style? GetStyle(string key)
	{
		return Application.Current?.Resources.TryGetValue(key, out var value) == true
				? value as Style
				: null;
	}
	// Command methods
	private void SetRating(int stars)
	{
		Rating = Rating == stars ? null : stars;
	}
	private void NotifyReadingChanged()
	{
		// ?? means if it _book.DateCompleted is not null other wise DateTIme.Now
		_book.DateCompleted = _book.Status == "Completed" ? _book.DateCompleted ?? DateTime.Now : null;
		OnPropertyChanged(nameof(CurrentPage));
		OnPropertyChanged(nameof(Status));
		OnPropertyChanged(nameof(StatusBadgeStyle));
		OnPropertyChanged(nameof(StatusBadgeTextStyle));
		OnPropertyChanged(nameof(PageProgress));
		OnPropertyChanged(nameof(ProgressBarProgress));
	}
}
