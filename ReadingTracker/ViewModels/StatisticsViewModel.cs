using ReadingTracker.Charts.StatisticsCharts;
using ReadingTracker.Models.StatisticsModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace ReadingTracker.ViewModels
{

	internal class StatisticsViewModel : INotifyPropertyChanged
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
		// ProgressChart
		public ProgressBarDrawable ProgressBar;
		public int ProgressBarProgress
		{
			get => ProgressBar.Progress;
			set
			{
				ProgressBar.Progress = value;
			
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
				new BarChartItem{Month = "J", Value = 55, ColumnIndex = 0},
				new BarChartItem{Month = "F", Value = 55, ColumnIndex = 1},
				new BarChartItem{Month = "M", Value = 55, ColumnIndex = 2},
				new BarChartItem{Month = "A", Value = 55, ColumnIndex = 3},
				new BarChartItem{Month = "M", Value = 55, ColumnIndex = 4},
				new BarChartItem{Month = "J", Value = 55, ColumnIndex = 5},
				new BarChartItem{Month = "J", Value = 55, ColumnIndex = 6},
				new BarChartItem{Month = "A", Value = 55, ColumnIndex = 7},
				new BarChartItem{Month = "S", Value = 55, ColumnIndex = 8},
				new BarChartItem{Month = "O", Value = 55, ColumnIndex = 9},
				new BarChartItem{Month = "N", Value = 55, ColumnIndex = 10},
				new BarChartItem{Month = "D", Value = 55, ColumnIndex = 11},
			};
		}
	}
}
