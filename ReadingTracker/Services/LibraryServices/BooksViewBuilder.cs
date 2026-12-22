using Microsoft.Maui.Controls.Internals;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker.Services.LibraryServices;

// Problem tested it but the template changing douesnt get done correctly in windows in phone its ok
// in windows if i change to grid from list the library and search page 
// both ends up with one book spans acros while i wanted 4 books because thats how the grid should look
// so this method will doe the thing instead of redrawig the tempalte 
// it will createa a new collection each time it might put a bit of extra work but its needed

public static class BooksViewBuilder
{
	// 1 Old front collectionview, 2 template, layout, name of back observablecollection or whatever in my case its observable collection
	public static CollectionView Rebuild(CollectionView old, DataTemplate template, ItemsLayout layout, string itemPath)
	{
		// Create fresh one
		var newCollection = new CollectionView
		{
			ItemTemplate = template,
			ItemsLayout = layout,
			SelectionMode = SelectionMode.Single
		};

		// providing source for the collectionview which is itempath(observablecollection) also setting the current selected book binding as well
		newCollection.SetBinding(ItemsView.ItemsSourceProperty, itemPath);
		newCollection.SetBinding(SelectableItemsView.SelectedItemProperty, "SelectedBook", BindingMode.TwoWay);
		
		// Setting the row that old grid was
		Grid.SetRow(newCollection, Grid.GetRow(old));

		// get parent grid
		var parentGrid = (Grid)old.Parent;
		parentGrid.Children[parentGrid.Children.IndexOf(old)] = newCollection; // Find the index and replace this
		return newCollection;
	}
}
