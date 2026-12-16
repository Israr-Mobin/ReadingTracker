using System.Diagnostics;
namespace ReadingTracker.Charts.StatisticsCharts;

public class ProgressBarDrawable : IDrawable
{
	public float Progress { get; set; }
	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		float strokeSize = 12;
		float size = Math.Min(dirtyRect.Width, dirtyRect.Height) - strokeSize;
		float x = (dirtyRect.Width - size) / 2f;
		float y = (dirtyRect.Height - size) / 2f;

		// Background circle 
		canvas.StrokeLineCap = LineCap.Round;
		canvas.StrokeSize = strokeSize;
		canvas.StrokeColor = Colors.LightGray;
		
		canvas.DrawEllipse(x, y, size, size);

		// Foreground arc (progress)
		canvas.StrokeColor = Colors.Green;
		
		// Porgres bar start, end angles
		float startAngle = 90f;
		float sweepAngle = (Progress / 100f) * 360f;
		float endAngle = startAngle - sweepAngle;
		Debug.WriteLine($"startAngle {startAngle}");
		Debug.WriteLine($"sweepAngle {sweepAngle}");
		Debug.WriteLine($"endAngle {endAngle}");
		if (Progress >= 100f)
		{
			canvas.DrawEllipse(x, y, size, size);
		}
		else
		{
			canvas.DrawArc(
				x, y, size, size,
				startAngle, endAngle,
				true, false
			);
		}
	}
}
