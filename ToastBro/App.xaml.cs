using System.IO;
using System.Threading;
using System.Windows;
using Microsoft.Win32;
using WpfApp = System.Windows.Application;

namespace ToastBro;

public partial class App : WpfApp
{
    private System.Windows.Forms.NotifyIcon? _trayIcon;
    private HotkeyHelper? _hotkey;
    private EventWaitHandle? _triggerEvent;
    private bool _toastVisible;

    public string[] CachedImages { get; private set; } = [];
    public string[] CachedSounds { get; private set; } = [];

    private const string TriggerEventName = "ToastBro_Trigger";

    public AppSettings Settings { get; private set; } = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // If --toast arg is passed, signal the running instance and quit immediately.
        if (e.Args.Length > 0 && e.Args[0] == "--toast")
        {
            if (EventWaitHandle.TryOpenExisting(TriggerEventName, out var handle))
            {
                handle.Set();
                handle.Dispose();
            }
            Shutdown();
            return;
        }

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        Settings = AppSettings.Load();
        SyncStartupRegistry();
        InitTray();
        RegisterHotkey();
        StartTriggerListener();
        PrewarmAssets();
    }

    // ── Tray ─────────────────────────────────────────────────────────────

    private void InitTray()
    {
        _trayIcon = new System.Windows.Forms.NotifyIcon
        {
            Icon   = LoadTrayIcon(),
            Text   = "ToastBro  —  Ctrl+Shift+T",
            Visible = true
        };

        var menu = new System.Windows.Forms.ContextMenuStrip();
        menu.Items.Add("TOASTY!",   null, (_, _) => ShowToast());
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
        menu.Items.Add("Settings",  null, (_, _) => ShowSettings());
        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
        menu.Items.Add("Exit",      null, (_, _) => ExitApp());

        _trayIcon.ContextMenuStrip = menu;
        _trayIcon.DoubleClick += (_, _) => ShowToast();
    }

    private System.Drawing.Icon LoadTrayIcon()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "ToastBro.png");
        try
        {
            if (File.Exists(path))
            {
                using var bmp     = new System.Drawing.Bitmap(path);
                using var resized = new System.Drawing.Bitmap(bmp, 32, 32);
                var hIcon = resized.GetHicon();
                return (System.Drawing.Icon)System.Drawing.Icon.FromHandle(hIcon).Clone();
            }
        }
        catch { }
        return System.Drawing.SystemIcons.Application;
    }

    // ── Hotkey ───────────────────────────────────────────────────────────

    private void RegisterHotkey()
    {
        _hotkey = new HotkeyHelper(ShowToast);
        bool ok = _hotkey.Register(HotkeyHelper.MOD_CONTROL | HotkeyHelper.MOD_SHIFT, HotkeyHelper.VK_T);
        if (!ok && _trayIcon != null)
            _trayIcon.Text = "ToastBro  (Ctrl+Shift+T unavailable — already in use)";
    }

    // ── Asset pre-warm ───────────────────────────────────────────────────

    private void PrewarmAssets()
    {
        var dir = AppContext.BaseDirectory;
        CachedImages = Directory.GetFiles(dir, "ToastBro*.png");
        CachedSounds = Directory.GetFiles(dir, "ToastedBruh*.mp3");

        // Open and immediately close a MediaPlayer so the media pipeline
        // is initialized before the first popup trigger.
        if (CachedSounds.Length > 0)
        {
            var prewarm = new System.Windows.Media.MediaPlayer();
            prewarm.Open(new Uri(CachedSounds[0], UriKind.Absolute));
            prewarm.MediaOpened += (_, _) => prewarm.Close();
        }
    }

    // ── Trigger listener (for --toast arg / Stream Deck) ─────────────────

    private void StartTriggerListener()
    {
        _triggerEvent = new EventWaitHandle(false, EventResetMode.AutoReset, TriggerEventName);
        Task.Run(() =>
        {
            while (true)
            {
                _triggerEvent.WaitOne();
                ShowToast();
            }
        });
    }

    // ── Toast ────────────────────────────────────────────────────────────

    public void ShowToast()
    {
        Dispatcher.BeginInvoke(() =>
        {
            if (_toastVisible) return;
            _toastVisible = true;
            var win = new MainWindow(Settings);
            win.Closed += (_, _) => _toastVisible = false;
            win.Show();
        });
    }

    // ── Settings ─────────────────────────────────────────────────────────

    public void ShowSettings()
    {
        Dispatcher.BeginInvoke(() =>
        {
            var win = new SettingsWindow(Settings);
            win.Closed += (_, _) => SyncStartupRegistry();
            win.ShowDialog();
        });
    }

    // ── Startup registry ─────────────────────────────────────────────────

    private void SyncStartupRegistry()
    {
        const string key  = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string name = "ToastBro";

        using var reg = Registry.CurrentUser.OpenSubKey(key, writable: true);
        if (reg == null) return;

        if (Settings.StartWithWindows)
        {
            var exePath = Environment.ProcessPath
                ?? System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName;
            if (exePath != null)
                reg.SetValue(name, $"\"{exePath}\"");
        }
        else
        {
            reg.DeleteValue(name, throwOnMissingValue: false);
        }
    }

    // ── Exit ─────────────────────────────────────────────────────────────

    private void ExitApp()
    {
        _hotkey?.Dispose();
        _triggerEvent?.Dispose();
        if (_trayIcon != null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _hotkey?.Dispose();
        _triggerEvent?.Dispose();
        if (_trayIcon != null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        base.OnExit(e);
    }
}
