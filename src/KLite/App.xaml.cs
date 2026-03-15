using System.ComponentModel;
using System.Threading;
using System.Windows;
using KLite.Services;
using KLite.Views;
using Drawing = System.Drawing;

namespace KLite;

public partial class App : Application
{
    private HotkeyService? _hotkeyService;
    private TrayIconManager? _trayIconManager;
    private SettingsService? _settingsService;
    private OcrService? _ocrService;
    private bool _isCaptureInProgress;
    private Timer? _clipboardClearTimer;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _settingsService = new SettingsService();
        _ocrService = new OcrService();

        _hotkeyService = new HotkeyService();
        _hotkeyService.HotkeyPressed += OnHotkeyPressed;

        // Create tray first so we can show notifications about hotkey registration
        _trayIconManager = new TrayIconManager(_settingsService, _hotkeyService, TriggerCapture);

        var registered = _hotkeyService.Register(
            _settingsService.Settings.HotkeyModifiers,
            _settingsService.Settings.HotkeyKey);

        if (!registered)
        {
            var hotkeyText = SettingsWindow.FormatHotkey(
                _settingsService.Settings.HotkeyModifiers,
                _settingsService.Settings.HotkeyKey);
            _trayIconManager.ShowNotification("K-Lite",
                $"Could not register {hotkeyText} — another app may be using it. Right-click the tray icon → Settings to change it.",
                System.Windows.Forms.ToolTipIcon.Warning);
        }
    }

    private void TriggerCapture()
    {
        OnHotkeyPressed(this, EventArgs.Empty);
    }

    private async void OnHotkeyPressed(object? sender, EventArgs e)
    {
        if (_isCaptureInProgress) return;
        _isCaptureInProgress = true;

        Drawing.Bitmap? screenshot = null;
        Drawing.Bitmap? cropped = null;

        try
        {
            // 1. Capture all screens
            try
            {
                screenshot = ScreenCaptureService.CaptureAllScreens();
            }
            catch (Win32Exception)
            {
                _trayIconManager?.ShowNotification("K-Lite",
                    "Could not capture screen — secure desktop or locked screen.",
                    System.Windows.Forms.ToolTipIcon.Warning);
                return;
            }

            if (screenshot == null)
            {
                _trayIconManager?.ShowNotification("K-Lite",
                    "Screen capture returned empty.",
                    System.Windows.Forms.ToolTipIcon.Warning);
                return;
            }

            // 2. Show overlay and get selected region
            var overlay = new OverlayWindow(screenshot);
            overlay.ShowDialog();

            if (overlay.SelectedRegion is not { Width: > 5, Height: > 5 } region)
                return; // Cancelled or too small — finally block disposes screenshot

            // 3. Crop to selected region, then immediately release full screenshot
            cropped = ScreenCaptureService.CropBitmap(screenshot, region);
            screenshot.Dispose();
            screenshot = null;

            // 4. Run OCR
            var rawText = await _ocrService!.RecognizeAsync(cropped);
            cropped.Dispose();
            cropped = null;

            if (string.IsNullOrWhiteSpace(rawText))
            {
                _trayIconManager?.ShowNotification("K-Lite", "No text detected.",
                    System.Windows.Forms.ToolTipIcon.Warning);
                return;
            }

            // 5. Clean text
            var cleanedText = TextCleanupService.Clean(rawText, _settingsService!.Settings.KeepLineBreaks);

            // 6. Copy to clipboard
            Clipboard.SetText(cleanedText);

            // 7. Notify
            _trayIconManager?.ShowNotification("K-Lite", "Text copied to clipboard!",
                System.Windows.Forms.ToolTipIcon.Info);
            System.Media.SystemSounds.Asterisk.Play();

            // 8. Auto-clear clipboard after timeout (if configured)
            ScheduleClipboardClear(cleanedText);
        }
        catch (Exception ex)
        {
            _trayIconManager?.ShowNotification("K-Lite Error", ex.Message,
                System.Windows.Forms.ToolTipIcon.Error);
        }
        finally
        {
            // Guarantee bitmaps are freed even on unexpected exceptions
            screenshot?.Dispose();
            cropped?.Dispose();
            _isCaptureInProgress = false;
        }
    }

    private void ScheduleClipboardClear(string expectedText)
    {
        _clipboardClearTimer?.Dispose();

        var seconds = _settingsService!.Settings.ClipboardAutoClearSeconds;
        if (seconds <= 0) return;

        _clipboardClearTimer = new Timer(_ =>
        {
            Dispatcher.Invoke(() =>
            {
                try
                {
                    // Only clear if clipboard still holds our text
                    if (Clipboard.ContainsText() && Clipboard.GetText() == expectedText)
                        Clipboard.Clear();
                }
                catch
                {
                    // Clipboard may be locked by another process — ignore
                }
            });
        }, null, seconds * 1000, Timeout.Infinite);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _clipboardClearTimer?.Dispose();
        _hotkeyService?.Dispose();
        _trayIconManager?.Dispose();
        base.OnExit(e);
    }
}
