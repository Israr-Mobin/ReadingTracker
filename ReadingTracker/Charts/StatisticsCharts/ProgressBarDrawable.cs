
using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker.Charts.StatisticsCharts
{
	internal class ProgressBarDrawable : IDrawable
	{
		// Properties
		public int Progress { get; set; }
		public void Draw(ICanvas canvas, RectF dirtyRect)
		{
			canvas.StrokeColor = Colors.LightGray;
			canvas.StrokeSize = 4;
			RectF backCirlce = new RectF
			{
				X = 10,
				Y = 10,
				Width = 100,
				Height = 100
			};
			canvas.DrawEllipse(backCirlce);
			canvas.StrokeColor = Colors.LightGreen;
			canvas.StrokeLineCap = LineCap.Butt;
			canvas.DrawArc(10, 10, 100, 100, 90, 0, true, false);
		}
	}
}
