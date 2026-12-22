using Android.App;
using Android.Content.Res;
using Android.Runtime;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace ReadingTracker
{
	[Application]
	public class MainApplication : MauiApplication
	{
		public MainApplication(IntPtr handle, JniHandleOwnership ownership)
			: base(handle, ownership)
		{
		}

		protected override MauiApp CreateMauiApp()
		{ 
			// Remove the native underline since these already sit inside a Border
			EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) => HideLine(handler.PlatformView));
			EditorHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) => HideLine(handler.PlatformView));
			PickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) => HideLine(handler.PlatformView));

			// Use BackgroundColor for the bar's track, not a block behind it
			ProgressBarHandler.Mapper.AppendToMapping(nameof(IView.Background), (handler, view) =>
			{
				if (view.Background is SolidPaint paint && paint.Color is not null)
				{
					handler.PlatformView.Background = null;
					handler.PlatformView.ProgressBackgroundTintList =
						ColorStateList.ValueOf(paint.Color.ToPlatform());
				}
			});

			return MauiProgram.CreateMauiApp();
		}

		private static void HideLine(Android.Views.View view) =>
			view.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
	}
}
