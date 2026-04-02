using System.Windows;
using WpfOpenFileDialog = Microsoft.Win32.OpenFileDialog;

namespace ToastBro;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;

    public SettingsWindow(AppSettings settings)
    {
        _settings = settings;
        InitializeComponent();
        LoadSettings();
    }

    private void LoadSettings()
    {
        DurationSlider.Value       = _settings.PopupDurationMs;
        DurationLabel.Text         = FormatDuration(_settings.PopupDurationMs);
        SizeSlider.Value           = _settings.PopupWidth;
        SizeLabel.Text             = FormatSize(_settings.PopupWidth);
        MarginSlider.Value         = _settings.ImageMargin;
        MarginLabel.Text           = $"{_settings.ImageMargin}px";
        VerticalOffsetSlider.Value  = _settings.ImageVerticalOffset;
        VerticalOffsetLabel.Text   = $"{_settings.ImageVerticalOffset}px";
        EdgeMarginSlider.Value     = _settings.EdgeMargin;
        EdgeMarginLabel.Text       = $"{_settings.EdgeMargin}px";
        ImagePathBox.Text          = _settings.CustomImagePath ?? "";
        CornerBox.SelectedIndex    = (int)_settings.Corner;
        ScreenShakeCheck.IsChecked = _settings.ScreenShake;
        StartupCheck.IsChecked     = _settings.StartWithWindows;
    }

    private void DurationSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (DurationLabel != null)
            DurationLabel.Text = FormatDuration((int)e.NewValue);
    }

    private void SizeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (SizeLabel != null)
            SizeLabel.Text = FormatSize((int)e.NewValue);
    }

    private void MarginSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (MarginLabel != null)
            MarginLabel.Text = $"{(int)e.NewValue}px";
    }

    private void VerticalOffsetSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (VerticalOffsetLabel != null)
            VerticalOffsetLabel.Text = $"{(int)e.NewValue}px";
    }

    private void EdgeMarginSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (EdgeMarginLabel != null)
            EdgeMarginLabel.Text = $"{(int)e.NewValue}px";
    }

    private void BrowseImage_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new WpfOpenFileDialog
        {
            Title  = "Pick an image",
            Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*"
        };
        if (dlg.ShowDialog() == true)
            ImagePathBox.Text = dlg.FileName;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _settings.PopupDurationMs  = (int)DurationSlider.Value;
        _settings.PopupWidth       = (int)SizeSlider.Value;
        _settings.ImageMargin      = (int)MarginSlider.Value;
        _settings.ImageVerticalOffset = (int)VerticalOffsetSlider.Value;
        _settings.EdgeMargin       = (int)EdgeMarginSlider.Value;
        _settings.CustomImagePath  = string.IsNullOrWhiteSpace(ImagePathBox.Text) ? null : ImagePathBox.Text.Trim();
        _settings.Corner           = (ScreenCorner)CornerBox.SelectedIndex;
        _settings.ScreenShake      = ScreenShakeCheck.IsChecked == true;
        _settings.StartWithWindows = StartupCheck.IsChecked == true;
        _settings.Save();
        Close();
    }

    private static string FormatDuration(int ms) =>
        ms >= 1000 ? $"{ms / 1000.0:F1}s" : $"{ms}ms";

    private static string FormatSize(int width) =>
        $"{width}×{(int)(width * 1.2)}";
}
