using System.Windows;
using System.Windows.Input;
using KLite.Services;

namespace KLite.Views;

public partial class SettingsWindow : Window
{
    private readonly SettingsService _settingsService;
    private readonly HotkeyService _hotkeyService;
    private int _pendingModifiers;
    private int _pendingKey;

    public SettingsWindow(SettingsService settingsService, HotkeyService hotkeyService)
    {
        InitializeComponent();
        _settingsService = settingsService;
        _hotkeyService = hotkeyService;

        _pendingModifiers = settingsService.Settings.HotkeyModifiers;
        _pendingKey = settingsService.Settings.HotkeyKey;

        HotkeyTextBox.Text = FormatHotkey(_pendingModifiers, _pendingKey);
        KeepLineBreaksCheckBox.IsChecked = settingsService.Settings.KeepLineBreaks;
        LaunchOnStartupCheckBox.IsChecked = settingsService.Settings.LaunchOnStartup;

        // Clipboard auto-clear
        var clearSeconds = settingsService.Settings.ClipboardAutoClearSeconds;
        AutoClearCheckBox.IsChecked = clearSeconds > 0;
        AutoClearSecondsTextBox.Text = clearSeconds > 0 ? clearSeconds.ToString() : "30";
        AutoClearSecondsTextBox.IsEnabled = clearSeconds > 0;
    }

    private void HotkeyTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        e.Handled = true;

        var key = e.Key == Key.System ? e.SystemKey : e.Key;

        // Ignore bare modifier presses — wait for a real key
        if (key is Key.LeftCtrl or Key.RightCtrl
            or Key.LeftAlt or Key.RightAlt
            or Key.LeftShift or Key.RightShift
            or Key.LWin or Key.RWin)
            return;

        int modifiers = 0;
        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) modifiers |= 0x0002;
        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) modifiers |= 0x0004;
        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)) modifiers |= 0x0001;
        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Windows)) modifiers |= 0x0008;

        // Require at least one modifier to avoid stealing normal keys
        if (modifiers == 0) return;

        _pendingModifiers = modifiers;
        _pendingKey = KeyInterop.VirtualKeyFromKey(key);
        HotkeyTextBox.Text = FormatHotkey(_pendingModifiers, _pendingKey);
    }

    private void HotkeyTextBox_GotFocus(object sender, RoutedEventArgs e)
    {
        HotkeyHint.Visibility = Visibility.Visible;
    }

    private void HotkeyTextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        HotkeyHint.Visibility = Visibility.Collapsed;
    }

    private void AutoClearCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        AutoClearSecondsTextBox.IsEnabled = AutoClearCheckBox.IsChecked == true;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        _settingsService.Settings.HotkeyModifiers = _pendingModifiers;
        _settingsService.Settings.HotkeyKey = _pendingKey;
        _settingsService.Settings.KeepLineBreaks = KeepLineBreaksCheckBox.IsChecked == true;

        // Parse clipboard auto-clear
        if (AutoClearCheckBox.IsChecked == true
            && int.TryParse(AutoClearSecondsTextBox.Text, out var seconds)
            && seconds > 0)
        {
            _settingsService.Settings.ClipboardAutoClearSeconds = seconds;
        }
        else
        {
            _settingsService.Settings.ClipboardAutoClearSeconds = 0;
        }

        var startupChanged =
            _settingsService.Settings.LaunchOnStartup != (LaunchOnStartupCheckBox.IsChecked == true);
        if (startupChanged)
            _settingsService.SetLaunchOnStartup(LaunchOnStartupCheckBox.IsChecked == true);

        _settingsService.Save();

        var registered = _hotkeyService.Register(_pendingModifiers, _pendingKey);
        if (!registered)
        {
            System.Windows.MessageBox.Show(
                $"Could not register {FormatHotkey(_pendingModifiers, _pendingKey)}. Another app may be using it.",
                "K-Lite", MessageBoxButton.OK, MessageBoxImage.Warning);
            return; // Keep window open so user can pick a different hotkey
        }

        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    public static string FormatHotkey(int modifiers, int key)
    {
        var parts = new List<string>();
        if ((modifiers & 0x0002) != 0) parts.Add("Ctrl");
        if ((modifiers & 0x0004) != 0) parts.Add("Shift");
        if ((modifiers & 0x0001) != 0) parts.Add("Alt");
        if ((modifiers & 0x0008) != 0) parts.Add("Win");

        var wpfKey = KeyInterop.KeyFromVirtualKey(key);
        parts.Add(wpfKey.ToString());

        return string.Join(" + ", parts);
    }
}
