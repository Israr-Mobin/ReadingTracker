using Android.App;
using Android.Content.Res;
using Android.Runtime;
using Android.Views;
using Microsoft.Maui.Handlers;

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
		
			return MauiProgram.CreateMauiApp();
		}

		private static void HideLine(Android.Views.View view) =>
			view.BackgroundTintList = ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
	}
}
