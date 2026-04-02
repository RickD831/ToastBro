using System.Windows.Interop;

namespace ToastBro;

public sealed class HotkeyHelper : IDisposable
{
    private const int WM_HOTKEY = 0x0312;

    public const uint MOD_CONTROL = 0x0002;
    public const uint MOD_SHIFT   = 0x0004;
    public const uint VK_T        = 0x54;

    private HwndSource? _source;
    private readonly int _id;
    private readonly Action _callback;

    public HotkeyHelper(Action callback)
    {
        _callback = callback;
        _id = GetHashCode();
    }

    public bool Register(uint modifiers, uint vk)
    {
        var param = new HwndSourceParameters("ToastyHotkeyWindow")
        {
            Width = 1,
            Height = 1,
            WindowStyle = unchecked((int)0x80000000), // WS_POPUP
            PositionX = -32000,
            PositionY = -32000
        };
        _source = new HwndSource(param);
        _source.AddHook(WndProc);
        return NativeMethods.RegisterHotKey(_source.Handle, _id, modifiers, vk);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY && wParam.ToInt32() == _id)
        {
            _callback();
            handled = true;
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_source != null)
        {
            NativeMethods.UnregisterHotKey(_source.Handle, _id);
            _source.Dispose();
            _source = null;
        }
    }
}
