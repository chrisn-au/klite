using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace KLite.Services;

public class HotkeyService : IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private const int HOTKEY_ID = 9000;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private HwndSource? _hwndSource;
    private bool _isRegistered;

    public event EventHandler? HotkeyPressed;

    public int CurrentModifiers { get; private set; }
    public int CurrentKey { get; private set; }

    public HotkeyService()
    {
        // Create a hidden message-only window to receive WM_HOTKEY
        var parameters = new HwndSourceParameters("KLiteHotkeyWindow")
        {
            Width = 0,
            Height = 0,
            WindowStyle = 0
        };
        _hwndSource = new HwndSource(parameters);
        _hwndSource.AddHook(WndProc);
    }

    public bool Register(int modifiers, int key)
    {
        Unregister();
        CurrentModifiers = modifiers;
        CurrentKey = key;
        _isRegistered = RegisterHotKey(_hwndSource!.Handle, HOTKEY_ID, (uint)modifiers, (uint)key);
        return _isRegistered;
    }

    public void Unregister()
    {
        if (_isRegistered && _hwndSource != null)
        {
            UnregisterHotKey(_hwndSource.Handle, HOTKEY_ID);
            _isRegistered = false;
        }
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
        {
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
            handled = true;
        }

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        Unregister();
        _hwndSource?.Dispose();
        _hwndSource = null;
    }
}
