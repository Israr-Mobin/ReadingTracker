
using ReadingTracker.Charts.StatisticsCharts;
using ReadingTracker.Models.StatisticsModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ReadingTracker.Services.LibraryServices;
using ReadingTracker.Services.SettingService;


namespace ReadingTracker.ViewModels;


public class StatisticsViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Interface for notification
	public event PropertyChangedEventHandler? PropertyChanged;

	// Properties + Fields
	// Services library + settings
	private readonly MyLibraryService _myLibraryService;
	private readonly AppSettingsService _appSettingsService;

	// Bar chart properties
	public double MaxBarHeight { get; } = 100;
	public static string[] MonthLetters { get; } = ["J", "F", "M", "A", "M", "J", "J", "A", "S", "O", "N", "D"];

	// BarChart graph
	private ObservableCollection<BarChartItem> _barCharItems = [];
	public ObservableCollection<BarChartItem> BarChartItems
	{
		get => _barCharItems;
		set
		{
			_barCharItems = value;
			OnPropertyChanged(nameof(BarChartItems));
		}
	}
	// Progress Ring graph
	public ProgressBarDrawable ProgressBar { get; set; } = new();
	private float _progressBarProgress;
	public float ProgressBarProgress
	{
		get => _progressBarProgress;
		set
		{
			_progressBarProgress = value;
			ProgressBar.Progress = value;
			OnPropertyChanged(nameof(ProgressBarProgress)); // Not needed but still
		}
	}

	// View stats texts + Year variable
	public int Year => DateTime.Now.Year; // Computed
	private string _completedText;
	public string CompletedText
	{
		get => _completedText;
		set
		{
			_completedText = value;
			OnPropertyChanged(nameof(CompletedText));
		}
	}
	private string _goalText;
	public string GoalText
	{
		get => _goalText;
		set
		{
			_goalText = value;
			OnPropertyChanged(nameof(GoalText));
		}
	}
	private string _averageRatingText;
	public string AverageRatingText
	{
		get => _averageRatingText;
		set
		{
			_averageRatingText = value;
			OnPropertyChanged(nameof(AverageRatingText));
		}
	}
	private string _topAuthorText;
	public string TopAuthorText
	{
		get => _topAuthorText;
		set
		{
			_topAuthorText = value;
			OnPropertyChanged(nameof(TopAuthorText));
		}
	}
	// Commands

	// Constructor
	public StatisticsViewModel(MyLibraryService myLibraryService, AppSettingsService appSettingsService)
	{
		// Services intstantiations
		_myLibraryService = myLibraryService;
		_appSettingsService = appSettingsService;
	}

	// METHODS
	// Property change notification method
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
	// Stats page maker - texts + graphs are configure here
	public async Task RefreshAsync()
	{
		// Load data if the library page hasnt already
		await _myLibraryService.LoadAsync();

		// Books completed
		var completed = _myLibraryService.Books
			.Where(book => book.Status == "Completed" && book.DateCompleted!.Value.Year == Year) // Completed and cirrent year one
			.ToList();

		// Goal and porgress ring
		int goal = _appSettingsService.AnnualGoal;
		ProgressBarProgress = goal > 0 ? Math.Min(100f, completed.Count * 100f / goal) : 0f; // Count returns int so i multiply with float first
		CompletedText = $"{completed.Count} of {goal} {(goal == 1 ? "book" : "books")}"; // Inside condition didnt want to use another variable
		GoalText = completed.Count >= goal ? "Goal reached!" : $"{goal - completed.Count} to go (goal: {goal})";

		// Average rating only books that have more 0 rating
		var rated = completed.Where(book => book.Rating > 0).ToList();
		AverageRatingText = rated.Count == 0 ? "-" : rated.Average(book => (double)book.Rating).ToString("0.0"); // (!) cause rating will exist if not the - will be returns

		// Top author
		TopAuthorText = completed.Count == 0
						? "-" // If no book completed
						: completed.SelectMany(book => book.Authors) // Flat arrays of author names into one array of names
							.GroupBy(author => author, StringComparer.CurrentCultureIgnoreCase)// compare names and matching ones form a group key=name, value=how many times appear
							.OrderByDescending(group => group.Count()) // Order them by their their value which is times it appears
							.Select(group => group.Key) // Key means The name cause group is key value pair
							.FirstOrDefault()! // ! means it will have value
						;

		// Books completed per month
		var perMonth = completed.GroupBy(book => book.DateCompleted!.Value.Month) // Group them based on their month number (int)
						.ToDictionary(group => group.Key, group => group.Count()); // key is month number 1 - 12 while value is number of books completed has that month date
		int max = perMonth.Values.DefaultIfEmpty(0).Max(); // 2 things one if a value is empty its gonna be 0 another thing its returns the maximum in perMonth

		// Build bar chart
		BarChartItems = new ObservableCollection<BarChartItem>(
			Enumerable.Range(1, 12).Select(monthNumber => { // iterating 1 - 12 inclusive and the i is monthNumber like forloop but better(short)
				int count = perMonth.GetValueOrDefault(monthNumber);
				return new BarChartItem
				{
					Month = MonthLetters[monthNumber - 1],// Cause index start 0 but we are iterating 1 - 12
					Value = count,
					ColumnIndex = monthNumber - 1,
					BarHeight = max == 0 ? 0 : count / (double)max * MaxBarHeight // 2 / 10 * 100 = 20 pixels ehight go bar
				}; 
			})
		);

		// Applying colouring of progress bar graph if the theme was changed 
		ApplyProgressChartColours();
	}

	private void ApplyProgressChartColours()
	{
		bool light = Application.Current?.RequestedTheme == AppTheme.Light;
		var resources = Application.Current?.Resources;

		if (resources == null) return;

		if (resources.TryGetValue(light ? "ProgressbarFillLight" : "ProgressbarFillDark", out var fill))
			ProgressBar.FillColor = (Color)fill;
		if (resources.TryGetValue(light ? "ProgressbarTrackLight" : "ProgressbarTrackDark", out var track))
			ProgressBar.TrackColor = (Color)track;
	}
}
