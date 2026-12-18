using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker.Models.SettingsModels;

// enums
public enum CoverSize { Small, Medium, Large };
public enum LibraryLayout { List, Grid };
public enum SortOrder { TitleAZ, AuthorAZ, RecentlyAdded, RecentlyCompleted, HighestRated }

// record - i.e small class
public record SettingOption(string Text, object? Value, string? Icon = null);
public static class SettingOptions
{
	// VARAIBLES
	// Properties + Fields
	// Theme options
	public static readonly List<SettingOption> Theme = new List<SettingOption> 
	{
		new("Light", AppTheme.Light, "theme_light.png"),
		new("Dark", AppTheme.Dark, "theme_dark.png"),
		new("System", AppTheme.Unspecified, "theme_system.png")
	};
	// Coversize options -  have same name as enum so path access is used
	public static readonly List<SettingOption> CoverSize = new List<SettingOption>
	{
		new("Small", SettingsModels.CoverSize.Small, "cover_small.png"),
		new("Medium", SettingsModels.CoverSize.Medium, "cover_medium.png"),
		new("Large", SettingsModels.CoverSize.Large, "cover_large.png")
	};
	// Library view options
	public static readonly List<SettingOption> Layout = new List<SettingOption>
	{
		new("List", LibraryLayout.List, "view_list.png"),
		new("Grid", LibraryLayout.Grid, "view_grid.png")
	};
	// Sort order options
	public static readonly List<SettingOption> Sort = new List<SettingOption>
	{
		new("Title (A-Z)", SortOrder.TitleAZ, "sort_title.png"),
		new("Author (A-Z)", SortOrder.AuthorAZ, "sort_author.png"),
		new("Recently added", SortOrder.RecentlyAdded, "sort_recentlyadded.png"),
		new("Recently completed", SortOrder.RecentlyCompleted, "sort_completed.png"),
		new("Highest rated", SortOrder.HighestRated, "sort_rating.png"),
	};
	// Reading goal options
	public static readonly List<SettingOption> Goal = 
		new[] { 4, 8, 12, 16, 20, 24 } // Make list 
		.Select(n => new SettingOption($"{n} books", n, "goal_annual.png")) // per item in list make a SettingOption with values specified
		.ToList(); // Wrap all of the SettingOptions into a list
}
