using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage.Streams;
using BitmapDecoder = Windows.Graphics.Imaging.BitmapDecoder;

namespace KLite.Services;

public class OcrService
{
    private readonly OcrEngine? _engine;

    public OcrService()
    {
        _engine = OcrEngine.TryCreateFromUserProfileLanguages();
    }

    public async Task<string> RecognizeAsync(Bitmap bitmap)
    {
        if (_engine == null)
            throw new InvalidOperationException(
                "OCR engine could not be initialized. Ensure a language pack is installed in Windows Settings.");

        using var stream = new InMemoryRandomAccessStream();

        // Convert System.Drawing.Bitmap → PNG → IRandomAccessStream
        using var memoryStream = new MemoryStream();
        bitmap.Save(memoryStream, ImageFormat.Png);
        memoryStream.Position = 0;

        var writer = stream.AsStreamForWrite();
        await memoryStream.CopyToAsync(writer);
        await writer.FlushAsync();
        stream.Seek(0);

        // Decode to SoftwareBitmap
        var decoder = await BitmapDecoder.CreateAsync(stream);
        var softwareBitmap = await decoder.GetSoftwareBitmapAsync(
            BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);

        // Run OCR
        var result = await _engine.RecognizeAsync(softwareBitmap);
        return result.Text;
    }
}
