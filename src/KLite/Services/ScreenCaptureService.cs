using System.Drawing;
using System.Windows.Forms;

namespace KLite.Services;

public static class ScreenCaptureService
{
    /// <summary>
    /// Captures the entire virtual screen (all monitors) into a single bitmap.
    /// Throws <see cref="System.ComponentModel.Win32Exception"/> on secure desktop / lock screen.
    /// </summary>
    public static Bitmap? CaptureAllScreens()
    {
        var virtualScreen = SystemInformation.VirtualScreen;
        if (virtualScreen.Width <= 0 || virtualScreen.Height <= 0)
            return null;

        var bitmap = new Bitmap(virtualScreen.Width, virtualScreen.Height);
        try
        {
            using var graphics = Graphics.FromImage(bitmap);
            graphics.CopyFromScreen(virtualScreen.Left, virtualScreen.Top, 0, 0, virtualScreen.Size);
            return bitmap;
        }
        catch
        {
            bitmap.Dispose();
            throw;
        }
    }

    public static Bitmap CropBitmap(Bitmap source, System.Windows.Rect region)
    {
        var rect = new Rectangle(
            (int)region.X,
            (int)region.Y,
            (int)region.Width,
            (int)region.Height);

        // Clamp to source bounds
        rect.Intersect(new Rectangle(0, 0, source.Width, source.Height));

        if (rect.Width <= 0 || rect.Height <= 0)
            return new Bitmap(1, 1);

        return source.Clone(rect, source.PixelFormat);
    }
}
