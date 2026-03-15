using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace KLite.Views;

public partial class OverlayWindow : Window
{
    private readonly Bitmap _screenshot;
    private System.Windows.Point _startPoint;
    private bool _isDragging;

    public Rect SelectedRegion { get; private set; }

    public OverlayWindow(Bitmap screenshot)
    {
        InitializeComponent();
        _screenshot = screenshot;

        // Cover the entire virtual screen (WPF DIPs)
        Left = SystemParameters.VirtualScreenLeft;
        Top = SystemParameters.VirtualScreenTop;
        Width = SystemParameters.VirtualScreenWidth;
        Height = SystemParameters.VirtualScreenHeight;

        // Set captured screenshot as background
        var hBitmap = screenshot.GetHbitmap();
        try
        {
            var source = Imaging.CreateBitmapSourceFromHBitmap(
                hBitmap, IntPtr.Zero, Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());
            ScreenshotImage.Source = source;
        }
        finally
        {
            DeleteObject(hBitmap);
        }

        // Size elements to fill the overlay
        ScreenshotImage.Width = Width;
        ScreenshotImage.Height = Height;
        DimOverlay.Width = Width;
        DimOverlay.Height = Height;

        // Center the instruction text
        Canvas.SetLeft(InstructionText, (Width - 420) / 2.0);
        Canvas.SetTop(InstructionText, 20);

        KeyDown += OnKeyDown;
        MouseLeftButtonDown += OnMouseDown;
        MouseMove += OnMouseMove;
        MouseLeftButtonUp += OnMouseUp;
    }

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            SelectedRegion = Rect.Empty;
            Close();
        }
    }

    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        _startPoint = e.GetPosition(OverlayCanvas);
        _isDragging = true;
        SelectionBorder.Visibility = Visibility.Visible;
        InstructionText.Visibility = Visibility.Collapsed;
        CaptureMouse();
    }

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging) return;

        var current = e.GetPosition(OverlayCanvas);
        var x = Math.Min(_startPoint.X, current.X);
        var y = Math.Min(_startPoint.Y, current.Y);
        var w = Math.Abs(current.X - _startPoint.X);
        var h = Math.Abs(current.Y - _startPoint.Y);

        Canvas.SetLeft(SelectionBorder, x);
        Canvas.SetTop(SelectionBorder, y);
        SelectionBorder.Width = w;
        SelectionBorder.Height = h;
    }

    private void OnMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDragging) return;
        _isDragging = false;
        ReleaseMouseCapture();

        var end = e.GetPosition(OverlayCanvas);
        var x = Math.Min(_startPoint.X, end.X);
        var y = Math.Min(_startPoint.Y, end.Y);
        var w = Math.Abs(end.X - _startPoint.X);
        var h = Math.Abs(end.Y - _startPoint.Y);

        // Convert WPF DIPs → physical pixels for bitmap cropping
        var scaleX = (double)_screenshot.Width / ActualWidth;
        var scaleY = (double)_screenshot.Height / ActualHeight;
        SelectedRegion = new Rect(x * scaleX, y * scaleY, w * scaleX, h * scaleY);

        // Brief flash to confirm capture
        SelectionBorder.BorderBrush = System.Windows.Media.Brushes.White;

        Close();
    }

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr hObject);
}
