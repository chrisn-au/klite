namespace KLite.Models;

public class AppSettings
{
    /// <summary>Win32 hotkey modifier flags (MOD_CONTROL=0x2, MOD_SHIFT=0x4, MOD_ALT=0x1, MOD_WIN=0x8).</summary>
    public int HotkeyModifiers { get; set; } = 0x0006; // Ctrl + Shift

    /// <summary>Win32 virtual key code.</summary>
    public int HotkeyKey { get; set; } = 0x43; // 'C'

    public bool KeepLineBreaks { get; set; } = true;

    public bool LaunchOnStartup { get; set; }

    /// <summary>Seconds after which the clipboard is auto-cleared. 0 = disabled.</summary>
    public int ClipboardAutoClearSeconds { get; set; }
}
