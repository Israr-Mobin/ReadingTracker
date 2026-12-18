using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker.Models.SettingsModels;
namespace ReadingTracker.ViewModels.SettingsViewModels;

public class SettingsRowViewModel : INotifyPropertyChanged
{
	// VARAIBLES
	// Notify interface propertyChanged property
	public event PropertyChangedEventHandler? PropertyChanged;
	// Properties + Fields
	public string Title { get; }
	public string Description { get; }
	public List<SettingOption> Options { get; }
	private SettingOption? _selectedOption;
	public SettingOption? SelectedOption
	{
		get => _selectedOption;
		set
		{
			if (value == null) return;
			_selectedOption = value;
			OnPropertyChanged(nameof(SelectedOption));
			_onChanged(value);
		}
	}

	// Cosntructor
	public SettingsRowViewModel(string title, string description,
		List<SettingOption> options, object? currentValue, Action<SettingOption> onChanged)
	{
		Title = title;
		Description = description;
		Options = options;
		_onChanged = onChanged;
		SelectedOption = options.First(option => Equals(option.Value, currentValue)); // Returns first options that matches the current setting value in App
	}
	// METHODS
	// Notify interface method
	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
	// Action which is method runs to update CurrentSetting of the app
	private readonly Action<SettingOption> _onChanged;
}
