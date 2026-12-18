using ReadingTracker.Charts.StatisticsCharts;
using ReadingTracker.Models.StatisticsModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;


namespace ReadingTracker.ViewModels;


public class StatisticsViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Interface for notification
	public event PropertyChangedEventHandler? PropertyChanged;

	// Properties + Fields
	// BarChart
	private ObservableCollection<BarChartItem> _barCharItems = new();
	public ObservableCollection<BarChartItem> BarChartItems
	{
		get => _barCharItems;
		set
		{
			_barCharItems = value;
			OnPropertyChanged(nameof(BarChartItems));
		}
	}
	// ProgressBar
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
	// Commands

	// Constructor
	public StatisticsViewModel()
	{
		// BarChart
		BarChartItems = GetBarChartItems();
		// PieChart definition
		ProgressBar = new ProgressBarDrawable();
		ProgressBarProgress = (9f / 20f) * 100f;
		Debug.WriteLine($"Progress is viewmodel {ProgressBarProgress}");
		Debug.WriteLine($"Progress is viewmodel Stright {ProgressBar.Progress}");
	}

	// METHODS
	// Property change notification method
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
	// BarChart - Create 12 bars of month + bar
	public ObservableCollection<BarChartItem> GetBarChartItems()
	{
		return new ObservableCollection<BarChartItem>()
		{
			new BarChartItem{Month = "J", Value = 1, ColumnIndex = 0},
			new BarChartItem{Month = "F", Value = 2, ColumnIndex = 1},
			new BarChartItem{Month = "M", Value = 3, ColumnIndex = 2},
			new BarChartItem{Month = "A", Value = 4, ColumnIndex = 3},
			new BarChartItem{Month = "M", Value = 5, ColumnIndex = 4},
			new BarChartItem{Month = "J", Value = 11, ColumnIndex = 5},
			new BarChartItem{Month = "J", Value = 12, ColumnIndex = 6},
			new BarChartItem{Month = "A", Value = 13, ColumnIndex = 7},
			new BarChartItem{Month = "S", Value = 14, ColumnIndex = 8},
			new BarChartItem{Month = "O", Value = 15, ColumnIndex = 9},
			new BarChartItem{Month = "N", Value = 21, ColumnIndex = 10},
			new BarChartItem{Month = "D", Value = 22, ColumnIndex = 11},
		};
	}
}
