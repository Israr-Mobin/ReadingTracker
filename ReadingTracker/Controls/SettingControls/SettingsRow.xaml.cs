namespace ReadingTracker.Controls.SettingControls;

public partial class SettingsRow : ContentView
{
	public SettingsRow()
	{
		InitializeComponent();
	}

	// Bindable properties + normal property
	// Value Bindable property takes are - nameofProperty, typeofProperty, interfaceItBelongsTo, defaultValue
	public static readonly BindableProperty IconProperty = BindableProperty.Create(nameof(Icon), typeof(string), typeof(SettingsRow), string.Empty);
	public string Icon
	{
		get => (string)GetValue(IconProperty);
		set => SetValue(IconProperty, value);
	}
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
	public static readonly BindableProperty SelectedValueProperty = BindableProperty.Create(nameof(SelectedValue), typeof(string), typeof(SettingsRow), string.Empty);
	public string SelectedValue
	{
		get => (string)GetValue(SelectedValueProperty);
		set => SetValue(SelectedValueProperty, value);
	}
}