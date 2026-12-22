using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker.Services.LibraryServices;

// Tested on adnroid the detail panel that drags after i click on a book in search
// and library page takes the whole page so i will add a button that can take you out
// of the detail panel by calling the clear book command and also in android 
// or other phones the detail gonna take the whole page 

public static class DetailsPanelLayout
{
	public static void Apply(Border panel, double pageWidth)
	{
		if (pageWidth <= 0) return; // if page hasnt been created

		bool narrowScreen = pageWidth < 700;// 700 seems enough page boundry 

		Grid.SetColumn(panel, narrowScreen ? 0 : 1); // in windows we need right side while in android it takes the whole so 0
		Grid.SetColumnSpan(panel, narrowScreen ? 2 : 1);
		panel.WidthRequest = narrowScreen ? -1 : 300;// Panel will take all -1 or 300 which is windows if screen is more or equal to 700
	}

}
