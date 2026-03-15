using System.Windows;
using KLite.Services;
using KLite.Views;

namespace KLite;

public partial class App : Application
{
    private HotkeyService? _hotkeyService;
    private TrayIconManager? _trayIconManager;
    private SettingsService? _settingsService;
    private OcrService? _ocrService;
    private bool _isCaptureInProgress;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _settingsService = new SettingsService();
        _ocrService = new OcrService();

        _hotkeyService = new HotkeyService();
        _hotkeyService.HotkeyPressed += OnHotkeyPressed;
        _hotkeyService.Register(
            _settingsService.Settings.HotkeyModifiers,
            _settingsService.Settings.HotkeyKey);

        _trayIconManager = new TrayIconManager(_settingsService, _hotkeyService, TriggerCapture);
    }

    private void TriggerCapture()
    {
        OnHotkeyPressed(this, EventArgs.Empty);
    }

    private async void OnHotkeyPressed(object? sender, EventArgs e)
    {
        if (_isCaptureInProgress) return;
        _isCaptureInProgress = true;

        try
        {
            // 1. Capture all screens
            var screenshot = ScreenCaptureService.CaptureAllScreens();
            if (screenshot == null) return;

            // 2. Show overlay and get selected region
            var overlay = new OverlayWindow(screenshot);
            overlay.ShowDialog();

            if (overlay.SelectedRegion is not { Width: > 5, Height: > 5 } region)
            {
                screenshot.Dispose();
                return;
            }

            // 3. Crop to selected region
            var cropped = ScreenCaptureService.CropBitmap(screenshot, region);
            screenshot.Dispose();

            // 4. Run OCR
            var rawText = await _ocrService!.RecognizeAsync(cropped);
            cropped.Dispose();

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
        }
        catch (Exception ex)
        {
            _trayIconManager?.ShowNotification("K-Lite Error", ex.Message,
                System.Windows.Forms.ToolTipIcon.Error);
        }
        finally
        {
            _isCaptureInProgress = false;
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _hotkeyService?.Dispose();
        _trayIconManager?.Dispose();
        base.OnExit(e);
    }
}
