# K-Lite — Instant Screen OCR

K-Lite is a tiny Windows app that lives in your system tray. Press a hotkey, drag a box around any text on screen, and it's instantly copied to your clipboard. That's it.

Works on anything — images, PDFs, menus, dialogs, websites, videos — if you can see text, K-Lite can grab it.

**No internet required. No account. No telemetry. Runs 100% locally using the OCR engine built into Windows 10/11.**

---

## What You Need Before Starting

1. **A Windows 10 or 11 computer** (this app does not run on Mac or Linux)
2. **.NET 8 SDK** — this is the free toolkit that lets you build and run the app

### How to Install the .NET 8 SDK

1. Go to https://dotnet.microsoft.com/download/dotnet/8.0
2. Under **SDK**, click the **Windows x64** installer (the `.exe` one, not the `.zip`)
3. Run the installer, click through the prompts — all the defaults are fine
4. To verify it worked, open a terminal and type:
   ```
   dotnet --version
   ```
   You should see something like `8.0.xxx`. If you get an error, restart your terminal and try again.

> **Which terminal?** Press `Win + R`, type `cmd`, press Enter. That's Command Prompt. You can also use PowerShell or Windows Terminal — they all work the same for this.

---

## How to Get the Code

### Option A: Download as ZIP (easiest)

1. On the GitHub page, click the green **Code** button
2. Click **Download ZIP**
3. Extract the ZIP to a folder you'll remember, like `C:\Projects\klite`

### Option B: Clone with Git

If you have Git installed:
```
git clone https://github.com/chrisn-au/klite.git
cd klite
```

---

## How to Build and Run

Open a terminal and navigate to the folder where you put the code:

```
cd C:\Projects\klite
```

(Replace the path with wherever your code actually is.)

### Build it

```
dotnet build
```

You should see `Build succeeded` at the end. If you see errors, make sure you installed the .NET 8 SDK (not just the Runtime).

### Run it

```
dotnet run --project src\KLite
```

That's it. K-Lite is now running. You'll see a small blue **K** icon appear in your system tray (bottom-right of your taskbar, near the clock).

> **Don't see the icon?** Click the little `^` arrow in the tray to show hidden icons. Windows often hides new tray icons there.

---

## How to Use It

### Capture Text

1. Press **Ctrl + Shift + C** (the default hotkey)
2. Your screen will freeze and dim slightly — this is the selection overlay
3. Click and drag a rectangle around the text you want
4. Release the mouse — the text is now on your clipboard
5. Press **Ctrl + V** anywhere to paste it

### Cancel a Capture

Press **Esc** at any time while the overlay is showing.

### Access Settings

Right-click the blue **K** icon in the system tray. You'll see:

- **Capture** — starts a capture (same as the hotkey)
- **Settings** — opens the settings window
- **Exit** — closes K-Lite

### Settings You Can Change

| Setting | What It Does |
|---|---|
| **Capture Hotkey** | Click the box, then press your preferred key combination (e.g. `Ctrl + Shift + Q`). Must include at least one modifier key (Ctrl, Shift, Alt, or Win). |
| **Keep line breaks** | When checked, captured text preserves paragraph breaks. When unchecked, everything becomes one continuous line — useful for copying from multi-column layouts. |
| **Auto-clear clipboard** | When checked, the clipboard is automatically wiped after the specified number of seconds. Prevents sensitive text (passwords, private info) from lingering. Default: off. |
| **Launch on Windows startup** | When checked, K-Lite will start automatically when you log in. |

---

## How to Create a Standalone .exe

If you want to share K-Lite with someone (or just run it without needing the terminal), you can publish it as a single file:

```
dotnet publish src\KLite -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

This creates a single `.exe` file at:

```
src\KLite\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\KLite.exe
```

That file can be copied anywhere and run directly — no .NET SDK needed on the target machine.

---

## Project Structure

```
klite/
├── KLite.sln                         — Solution file (open this in Visual Studio)
└── src/KLite/
    ├── KLite.csproj                   — Project configuration
    ├── app.manifest                   — DPI awareness settings
    ├── App.xaml / App.xaml.cs         — App entry point, wires everything together
    ├── TrayIconManager.cs             — System tray icon and context menu
    ├── Models/
    │   └── AppSettings.cs             — Settings data (hotkey, preferences)
    ├── Services/
    │   ├── HotkeyService.cs           — Registers the global hotkey with Windows
    │   ├── ScreenCaptureService.cs    — Takes a screenshot of all monitors
    │   ├── OcrService.cs              — Converts screenshot pixels into text
    │   ├── TextCleanupService.cs      — Cleans up OCR output (whitespace, etc.)
    │   └── SettingsService.cs         — Loads/saves settings to a JSON file
    └── Views/
        ├── OverlayWindow.xaml/.cs     — The selection overlay (crosshair + drag box)
        └── SettingsWindow.xaml/.cs     — The settings dialog
```

---

## Troubleshooting

**"No text detected" after every capture**
The Windows OCR engine needs at least one language pack installed. Go to **Windows Settings → Time & Language → Language & Region** and make sure you have a language installed (English is usually there by default).

**The hotkey doesn't work**
Another app might be using the same key combination. K-Lite will show a notification at startup if this happens. Open K-Lite settings and change the hotkey to something else.

**The overlay appears but text comes out garbled**
OCR works best on clear, high-contrast text. Very small text, stylized fonts, or text on busy backgrounds may not convert cleanly. Try capturing a larger area or zooming in first.

**Build fails with "TargetFramework" errors**
Make sure you installed the **.NET 8 SDK**, not just the .NET Runtime. The SDK is the one that includes the `dotnet build` command.

---

## Technical Notes

- **Zero third-party dependencies** — only uses what ships with .NET 8 and Windows
- **OCR engine**: `Windows.Media.Ocr` — built into Windows 10/11, supports 25+ languages, runs offline
- **Screen capture**: `Graphics.CopyFromScreen` — captures all monitors
- **Settings stored at**: `%APPDATA%\KLite\settings.json`
- **Startup registry key**: `HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run\KLite`
- **DPI aware**: Uses PerMonitorV2 for correct behavior on mixed-DPI multi-monitor setups

---

## License

MIT — do whatever you want with it.
