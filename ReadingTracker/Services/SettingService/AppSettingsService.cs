using ReadingTracker.Models.SettingsModels;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace ReadingTracker.Services.SettingService;

public class AppSettingsService
{
	/* Save and loads settings from preferences same as MyLibrarybookService who saves a json of books */
	// VARAIBLES
	// Properties +  Fields
	// App theme
	public AppTheme Theme
	{
		get => (AppTheme)Preferences.Default.Get(nameof(Theme), (int)AppTheme.Unspecified);
		set
		{
			Preferences.Default.Set(nameof(Theme), (int)value);
			Application.Current?.UserAppTheme = value; // Application can be not running which doesnt make sense but i have to mark it as nullable
		}
	}
	// Library layout
	public LibraryLayout Layout
	{
		get => (LibraryLayout)Preferences.Default.Get(nameof(Layout), (int)LibraryLayout.List);
		set => Preferences.Default.Set(nameof(Layout), (int)value);
	}
	// Cover size 
	public CoverSize CoverSize // Same name as the enum but context would make it clear to compiler so its fine
	{
		get => (CoverSize)Preferences.Default.Get(nameof(CoverSize), (int)CoverSize.Medium);
		set => Preferences.Default.Set(nameof(CoverSize), (int)value);
	}
	// Sort order
	public SortOrder Sort
	{
		get => (SortOrder)Preferences.Default.Get(nameof(Sort), (int)SortOrder.RecentlyAdded);
		set => Preferences.Default.Set(nameof(Sort), (int)value);
	}
	// Reading Goal
	public int AnnualGoal
	{
		get => Preferences.Default.Get(nameof(AnnualGoal), 12); // 12 is default books 1 per month
		set => Preferences.Default.Set(nameof(AnnualGoal), value);
	}
}
