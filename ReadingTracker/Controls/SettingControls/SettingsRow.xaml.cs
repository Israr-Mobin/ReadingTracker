
using ReadingTracker.Models.SettingsModels;

namespace ReadingTracker.Controls.SettingControls;

public partial class SettingsRow : ContentView
{
	public SettingsRow()
	{
		InitializeComponent();
	}

	// Bindable properties + normal property
	// Value Bindable property takes are - nameofProperty, typeofProperty, propertyBelongsTo, defaultValue
	public static readonly BindableProperty TitleProperty = BindableProperty.Create(nameof(Title), typeof(string), typeof(SettingsRow), string.Empty);
	public string Title
	{
		get => (string)GetValue(TitleProperty);
		set => SetValue(TitleProperty, value);
	}
	public static readonly BindableProperty DescriptionProperty = BindableProperty.Create(nameof(Description), typeof(string), typeof(SettingsRow), string.Empty);
	public string Description
	{
		get => (string)GetValue(DescriptionProperty);
		set => SetValue(DescriptionProperty, value);
	}
	public static readonly BindableProperty SelectionOptionsProperty = BindableProperty.Create(nameof(SelectionOptions), typeof(List<SettingOption>), typeof(SettingsRow), null); // Should be List<string> empty one but i dont know how i think this is fine
	public List<SettingOption>? SelectionOptions
	{
		get => (List<SettingOption>?)GetValue(SelectionOptionsProperty);
		set => SetValue(SelectionOptionsProperty, value);
	}
	public static readonly BindableProperty SelectedOptionProperty = BindableProperty.Create(nameof(SelectedOption), typeof(SettingOption), typeof(SettingsRow), null, defaultBindingMode:BindingMode.TwoWay); // Should be List<string> empty one but i dont know how i think this is fine
	public SettingOption? SelectedOption
	{
		get => (SettingOption?)GetValue(SelectedOptionProperty);
		set => SetValue(SelectedOptionProperty, value);
	}
}