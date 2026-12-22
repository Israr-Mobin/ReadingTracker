using System.Diagnostics;
namespace ReadingTracker.Charts.StatisticsCharts;

public class ProgressBarDrawable : IDrawable
{
	public float Progress { get; set; }
	public Color TrackColor { get; set; } = Colors.LightGray; // Back(helps me cause i am getting confused with them)
	public Color FillColor { get; set; } = Colors.Green; // Front
	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		float strokeSize = 12;
		float size = Math.Min(dirtyRect.Width, dirtyRect.Height) - strokeSize;
		float x = (dirtyRect.Width - size) / 2f;
		float y = (dirtyRect.Height - size) / 2f;

		// Background circle 
		canvas.StrokeLineCap = LineCap.Round;
		canvas.StrokeSize = strokeSize;
		canvas.StrokeColor = TrackColor;
		
		canvas.DrawEllipse(x, y, size, size);

		// Empty ring is not drawn
		if (Progress <= 0) return;

		// Foreground arc (progress)
		canvas.StrokeColor = FillColor;
		
		// Porgres bar start, end angles
		float startAngle = 90f;
		float sweepAngle = (Progress / 100f) * 360f;
		float endAngle = startAngle - sweepAngle;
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
