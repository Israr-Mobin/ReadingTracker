using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker.Models.StatisticsModels;

internal class BarChartItem
{
	// Properties
	public string Month { get; set; } = "";
	public double Value { get; set; }
	public int ColumnIndex { get; set; }
}
