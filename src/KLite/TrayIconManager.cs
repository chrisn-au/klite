using System.Windows;
using System.Windows.Forms;
using KLite.Services;
using KLite.Views;

namespace KLite;

public class TrayIconManager : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly SettingsService _settingsService;
    private readonly HotkeyService _hotkeyService;
    private readonly Action _captureAction;

    public TrayIconManager(
        SettingsService settingsService,
        HotkeyService hotkeyService,
        Action captureAction)
    {
        _settingsService = settingsService;
        _hotkeyService = hotkeyService;
        _captureAction = captureAction;

        _notifyIcon = new NotifyIcon
        {
            Text = "K-Lite — Screen OCR",
            Visible = true,
            Icon = CreateDefaultIcon(),
            ContextMenuStrip = CreateContextMenu()
        };

        _notifyIcon.DoubleClick += (_, _) => OpenSettings();
    }

    private static System.Drawing.Icon CreateDefaultIcon()
    {
        // Programmatic 32x32 icon — blue square with white "K"
        using var bmp = new System.Drawing.Bitmap(32, 32);
        using var g = System.Drawing.Graphics.FromImage(bmp);
        g.Clear(System.Drawing.Color.FromArgb(0, 120, 212));
        using var font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold);
        using var brush = new System.Drawing.SolidBrush(System.Drawing.Color.White);
        g.DrawString("K", font, brush, 2, 1);
        return System.Drawing.Icon.FromHandle(bmp.GetHicon());
    }

    private ContextMenuStrip CreateContextMenu()
    {
        var menu = new ContextMenuStrip();

        var hotkeyText = SettingsWindow.FormatHotkey(
            _settingsService.Settings.HotkeyModifiers,
            _settingsService.Settings.HotkeyKey);

        menu.Items.Add($"Capture ({hotkeyText})", null, (_, _) => _captureAction());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Settings...", null, (_, _) => OpenSettings());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) =>
        {
            _notifyIcon.Visible = false;
            System.Windows.Application.Current.Shutdown();
        });

        return menu;
    }

    private void OpenSettings()
    {
        var window = new SettingsWindow(_settingsService, _hotkeyService);
        window.ShowDialog();

        // Refresh context menu to show updated hotkey text
        _notifyIcon.ContextMenuStrip?.Dispose();
        _notifyIcon.ContextMenuStrip = CreateContextMenu();
    }

    public void ShowNotification(string title, string message, ToolTipIcon icon)
    {
        _notifyIcon.ShowBalloonTip(2000, title, message, icon);
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }
}
