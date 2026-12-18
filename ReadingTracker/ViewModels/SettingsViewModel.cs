using ReadingTracker.Services.APIServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace ReadingTracker.ViewModels;

public class SettingsViewModel : INotifyPropertyChanged
{
	// VARIABLES
	// Notify change veraibles
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	// One time set by me(developer) - Title And Description for all properties
	// App theme
	public string ThemeTitle { get; } = "App Theme"; 
	public string ThemeDescription { get; } = "Choose your preferred appearance";
	private string _themeSelectedValue = "System"; // default
	public string ThemeSelectedValue
	{
		get => _themeSelectedValue;
		set
		{
			_themeSelectedValue = value;
			OnPropertyChanged(nameof(ThemeSelectedValue));
			OnPropertyChanged(nameof(ThemeIcon));
		}
	}
	public string ThemeIcon
	{
		get
		{
			switch (ThemeSelectedValue)
			{
				case "Light":
					return "theme_light.png";
				case "Dark":
					return "theme_dark.png";
				default:
					return "theme_system.png";
			}
		}
	}
	// Book cover size
	public string BookCoverTitle { get; } = "Book cover size";
	public string BookCoverDescription { get; } = "Adjust the size of book covers";
	private string _bookCoverSelectedValue = "Medium"; // default
	public string BookCoverSelectedValue
	{
		get => _bookCoverSelectedValue;
		set
		{
			_bookCoverSelectedValue = value;
			OnPropertyChanged(nameof(BookCoverSelectedValue));
			OnPropertyChanged(nameof(BookCoverIcon));
		}
	}
	public string BookCoverIcon
	{
		get
		{
			switch (BookCoverSelectedValue)
			{
				case "Small":
					return "cover_small.png";
				case "Large":
					return "cover_large.png";
				default:
					return "cover_medium.png";
			}
		}
	}
	// Library view
	public string LibraryViewTitle { get; } = "Library view";
	public string LibraryViewDescription { get; } = "Choose hwo books are displayed";
	private string _libraryViewSelectedValue = "Grid"; // default
	public string LibraryViewSelectedValue
	{
		get => _libraryViewSelectedValue;
		set
		{
			_libraryViewSelectedValue = value;
			OnPropertyChanged(nameof(LibraryViewSelectedValue));
			OnPropertyChanged(nameof(LibraryViewIcon));
		}
	}
	public string LibraryViewIcon
	{
		get
		{
			switch (LibraryViewSelectedValue)
			{
				case "List":
					return "view_list.png";
				default:
					return "view_grid.png";
			}
		}
	}
	// Sort order
	public string SortOrderTitle { get; } = "Sort order";
	public string SortOrderDescription { get; } = "Choose how books are organised";
	private string _sortOrderSelectedValue = "Recently added"; // default
	public string SortOrderSelectedValue
	{
		get => _sortOrderSelectedValue;
		set
		{
			_sortOrderSelectedValue = value;
			OnPropertyChanged(nameof(SortOrderSelectedValue));
			OnPropertyChanged(nameof(SortOrderIcon));
		}
	}
	public string SortOrderIcon
	{
		get
		{
			switch (SortOrderSelectedValue)
			{
				case "Title (A-Z)":
					return "sort_title.png";
				case "Author (A-Z)":
					return "sort_author.png";
				case "Highest rated":
					return "sort_rating.png";
				case "Recently completed":
					return "sort_completed.png";
				default:
					return "sort_recentlyadded.png";
			}
		}
	}

	// Annual Reading goal
	public string AnnualReadingGoalTitle { get; } = "Annual reading goal";
	public string AnnualReadingGoalDescription { get; } = "Set your yearly book target";
	private string _annualreadingGoalSelectedValue = "12 books"; // default
	public string AnnualReadingGoalSelectedValue
	{
		get => _annualreadingGoalSelectedValue;
		set
		{
			_annualreadingGoalSelectedValue = value;
			OnPropertyChanged(nameof(AnnualReadingGoalSelectedValue));
		}
	}
	public string AnnualReadingGoalIcon { get; } = "goal_annual.png"; // Only one type of icon

	// Constructor
	public SettingsViewModel()
	{
	}

	// METHODS
	// Notify change method
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
