using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker.Models.StatisticsModels;

public class BarChartItem
{
	// Properties
	public string Month { get; set; } = "";
	public double Value { get; set; } // Number of books
	public double BarHeight { get; set; } // Height in pixels for each bar
	public int ColumnIndex { get; set; }
}
