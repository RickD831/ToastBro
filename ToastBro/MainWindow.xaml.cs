using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using WpfApplication = System.Windows.Application;

namespace ToastBro;

public partial class MainWindow : Window
{
    private readonly AppSettings _settings;
    private MediaPlayer? _player;

    public MainWindow(AppSettings settings)
    {
        _settings = settings;
        InitializeComponent();
        Width  = settings.PopupWidth;
        Height = settings.PopupWidth * 1.2;
        DanImage.Margin = new Thickness(settings.ImageMargin);
        DanImage.RenderTransform = new TranslateTransform(0, settings.ImageVerticalOffset);
        DanImage.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        LoadRandomAssets();
        PositionWindow();
        PlaySound();
        await AnimateIn();
        if (_settings.ScreenShake) await DoScreenShake();
        await Task.Delay(_settings.PopupDurationMs);
        await AnimateOut();
        Close();
    }

    // ── Assets ───────────────────────────────────────────────────────────

    private void LoadRandomAssets()
    {
        string? imagePath = null;
        if (!string.IsNullOrWhiteSpace(_settings.CustomImagePath) && File.Exists(_settings.CustomImagePath))
        {
            imagePath = _settings.CustomImagePath;
        }
        else
        {
            var images = ((App)WpfApplication.Current).CachedImages;
            if (images.Length > 0)
                imagePath = images[Random.Shared.Next(images.Length)];
        }

        if (imagePath != null)
            DanImage.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
    }

    // ── Position ─────────────────────────────────────────────────────────

    private void PositionWindow()
    {
        var area   = SystemParameters.WorkArea;
        double e = _settings.EdgeMargin;
        double s = 16; // side gap

        (Left, Top) = _settings.Corner switch
        {
            ScreenCorner.BottomLeft  => (area.Left  + s,         area.Bottom - Height - e),
            ScreenCorner.TopRight    => (area.Right  - Width - s, area.Top    + e),
            ScreenCorner.TopLeft     => (area.Left   + s,         area.Top    + e),
            _                        => (area.Right  - Width - s, area.Bottom - Height - e),
        };
    }

    // ── Audio ────────────────────────────────────────────────────────────

    private void PlaySound()
    {
        try
        {
            var files = ((App)WpfApplication.Current).CachedSounds;
            if (files.Length == 0) return;

            var pick = files[Random.Shared.Next(files.Length)];
            _player  = new MediaPlayer();
            _player.Open(new Uri(pick, UriKind.Absolute));
            _player.Play();
        }
        catch { }
    }

    // ── Animations ───────────────────────────────────────────────────────

    private Task AnimateIn()
    {
        var tcs = new TaskCompletionSource();
        var sb  = new Storyboard();

        sb.Children.Add(Anim(PopupRoot, UIElement.OpacityProperty, 0, 1, 170));
        sb.Children.Add(Anim(SlideFx,  TranslateTransform.XProperty, 140, 0, 260,
            new CubicEase { EasingMode = EasingMode.EaseOut }));
        sb.Children.Add(Anim(ScaleFx,  ScaleTransform.ScaleXProperty, 0.85, 1.0, 260,
            new BackEase { Amplitude = 0.35, EasingMode = EasingMode.EaseOut }));
        sb.Children.Add(Anim(ScaleFx,  ScaleTransform.ScaleYProperty, 0.85, 1.0, 260,
            new BackEase { Amplitude = 0.35, EasingMode = EasingMode.EaseOut }));

        sb.Completed += (_, _) => tcs.TrySetResult();
        sb.Begin();
        return tcs.Task;
    }

    private Task AnimateOut()
    {
        var tcs = new TaskCompletionSource();
        var sb  = new Storyboard();

        sb.Children.Add(Anim(PopupRoot, UIElement.OpacityProperty, 1, 0, 220));
        sb.Children.Add(Anim(SlideFx,  TranslateTransform.XProperty, 0, 60, 220,
            new QuadraticEase { EasingMode = EasingMode.EaseIn }));

        sb.Completed += (_, _) => tcs.TrySetResult();
        sb.Begin();
        return tcs.Task;
    }

    private async Task DoScreenShake()
    {
        double origin = Left;
        double[] offsets = [10, -10, 8, -8, 5, -5, 3, -3, 1, -1, 0];
        foreach (var off in offsets)
        {
            Left = origin + off;
            await Task.Delay(28);
        }
        Left = origin;
    }

    private static DoubleAnimation Anim(
        DependencyObject target, DependencyProperty prop,
        double from, double to, int ms, IEasingFunction? ease = null)
    {
        var a = new DoubleAnimation
        {
            From           = from,
            To             = to,
            Duration       = TimeSpan.FromMilliseconds(ms),
            EasingFunction = ease
        };
        Storyboard.SetTarget(a, target);
        Storyboard.SetTargetProperty(a, new PropertyPath(prop));
        return a;
    }

    // ── Cleanup ──────────────────────────────────────────────────────────

    protected override void OnClosed(EventArgs e)
    {
        _player?.Close();
        base.OnClosed(e);
    }
}
