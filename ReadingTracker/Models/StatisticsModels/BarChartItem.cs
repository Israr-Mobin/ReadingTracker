using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker.Models.StatisticsModels;

public class BarChartItem
{
	// Properties
	public string Month { get; set; } = "";
	public double Value { get; set; }
	public int ColumnIndex { get; set; }
}
