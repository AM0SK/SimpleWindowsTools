using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SimpleWindowsTools.Core;
using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;
using Vortice.WIC;

namespace SimpleWindowsTools.UI;

/// <summary>
/// Color emoji for the settings window. WPF draws color fonts as monochrome outlines, so the emoji is
/// drawn by Direct2D (DrawText with EnableColorFont, Segoe UI Emoji) into a WIC bitmap and shown as an
/// image. Cached per text / size / DPI. Null if Direct2D fails — callers fall back to plain text.
/// </summary>
public static class EmojiImage
{
    private static readonly Dictionary<(string, double, double), BitmapSource?> Cache = new();
    private static ID2D1Factory? _d2d;
    private static IDWriteFactory? _dwrite;
    private static IWICImagingFactory? _wic;
    private static bool _broken;

    /// <param name="text">Emoji (or any text) to draw.</param>
    /// <param name="size">Square side in DIPs; the glyph fills most of it.</param>
    /// <param name="pixelsPerDip">Monitor scale, so the bitmap is sharp (1.0 = 96 DPI).</param>
    public static BitmapSource? Render(string text, double size, double pixelsPerDip)
    {
        if (_broken || string.IsNullOrEmpty(text)) return null;
        var key = (text, size, pixelsPerDip);
        if (Cache.TryGetValue(key, out var cached)) return cached;
        BitmapSource? result = null;
        try
        {
            result = Draw(text, size, pixelsPerDip);
        }
        catch (Exception ex)
        {
            _broken = true; // don't retry on every row
            Log.Error("Color emoji rendering failed, showing plain text", ex);
        }
        Cache[key] = result;
        return result;
    }

    private static BitmapSource Draw(string text, double size, double pixelsPerDip)
    {
        _d2d ??= D2D1.D2D1CreateFactory<ID2D1Factory>(Vortice.Direct2D1.FactoryType.SingleThreaded);
        _dwrite ??= DWrite.DWriteCreateFactory<IDWriteFactory>(Vortice.DirectWrite.FactoryType.Shared);
        _wic ??= new IWICImagingFactory();

        int px = Math.Max(1, (int)Math.Ceiling(size * pixelsPerDip));
        using var bitmap = _wic.CreateBitmap((uint)px, (uint)px, Vortice.WIC.PixelFormat.Format32bppPBGRA, BitmapCreateCacheOption.CacheOnLoad);
        var props = new RenderTargetProperties(new Vortice.DCommon.PixelFormat(Vortice.DXGI.Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied));
        using var target = _d2d.CreateWicBitmapRenderTarget(bitmap, props);
        // Segoe UI Emoji's line box is ~1.33 em, so an em of ~0.8 of the square keeps the glyph inside it.
        using var format = _dwrite.CreateTextFormat("Segoe UI Emoji", FontWeight.Normal, Vortice.DirectWrite.FontStyle.Normal, FontStretch.Normal, px * 0.8f);
        format.TextAlignment = TextAlignment.Center;
        format.ParagraphAlignment = ParagraphAlignment.Center;
        format.WordWrapping = WordWrapping.NoWrap;
        using var brush = target.CreateSolidColorBrush(new Color4(1f, 1f, 1f, 1f)); // for monochrome parts
        target.TextAntialiasMode = Vortice.Direct2D1.TextAntialiasMode.Grayscale; // ClearType needs an opaque target
        target.BeginDraw();
        target.Clear(new Color4(0f, 0f, 0f, 0f));
        target.DrawText(text, format, new Rect(-px, 0, px * 3, px), brush, DrawTextOptions.EnableColorFont | DrawTextOptions.Clip);
        target.EndDraw();

        int stride = px * 4;
        var pixels = new byte[stride * px];
        bitmap.CopyPixels((uint)stride, pixels);
        var source = BitmapSource.Create(px, px, 96 * pixelsPerDip, 96 * pixelsPerDip, PixelFormats.Pbgra32, null, pixels, stride);
        source.Freeze();
        return source;
    }
}
