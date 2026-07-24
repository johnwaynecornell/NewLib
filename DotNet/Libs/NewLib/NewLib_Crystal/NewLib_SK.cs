using NewLib;
using SkiaSharp;

namespace NewLib_Skia;

public class NewLib_SK
{
    public static SKColor SKColorFromHex(string hex)
    {
        hex = hex.Replace("#", "");
        byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
        byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
        byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
        return new SKColor(r, g, b);
    }

    public static SKColorF SKColorFFromHex(string hex)
    {
        hex = hex.Replace("#", "");
        float r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        float g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        float b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        return new SKColorF(r, g, b);
    }
    
    public static SKColor SKColorFrom(rgba_b pix) => new SKColor(pix.r, pix.g, pix.b, pix.a);
    public static SKColor SKColorFrom(rgba_s pix) => new SKColor((byte)(pix.r / 257), (byte)(pix.g / 257), (byte)(pix.b / 257), (byte)(pix.a / 257));
    public static SKColor SKColorFrom(rgba_f pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));
    public static SKColor SKColorFrom(rgba_d pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));

    public static SKColor SKColorFrom(bgra_b pix) => new SKColor(pix.r, pix.g, pix.b, pix.a);
    public static SKColor SKColorFrom(bgra_s pix) => new SKColor((byte)(pix.r / 257), (byte)(pix.g / 257), (byte)(pix.b / 257), (byte)(pix.a / 257));
    public static SKColor SKColorFrom(bgra_f pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));
    public static SKColor SKColorFrom(bgra_d pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));

    public static SKColor SKColorFrom(argb_b pix) => new SKColor(pix.r, pix.g, pix.b, pix.a);
    public static SKColor SKColorFrom(argb_s pix) => new SKColor((byte)(pix.r / 257), (byte)(pix.g / 257), (byte)(pix.b / 257), (byte)(pix.a / 257));
    public static SKColor SKColorFrom(argb_f pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));
    public static SKColor SKColorFrom(argb_d pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));

    public static SKColor SKColorFrom(abgr_b pix) => new SKColor(pix.r, pix.g, pix.b, pix.a);
    public static SKColor SKColorFrom(abgr_s pix) => new SKColor((byte)(pix.r / 257), (byte)(pix.g / 257), (byte)(pix.b / 257), (byte)(pix.a / 257));
    public static SKColor SKColorFrom(abgr_f pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));
    public static SKColor SKColorFrom(abgr_d pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));

    public static SKColor SKColorFrom(rgb_b pix) => new SKColor(pix.r, pix.g, pix.b, 255);
    public static SKColor SKColorFrom(rgb_s pix) => new SKColor((byte)(pix.r / 257), (byte)(pix.g / 257), (byte)(pix.b / 257), 255);
    public static SKColor SKColorFrom(rgb_f pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), 255);
    public static SKColor SKColorFrom(rgb_d pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), 255);

    public static SKColor SKColorFrom(bgr_b pix) => new SKColor(pix.r, pix.g, pix.b, 255);
    public static SKColor SKColorFrom(bgr_s pix) => new SKColor((byte)(pix.r / 257), (byte)(pix.g / 257), (byte)(pix.b / 257), 255);
    public static SKColor SKColorFrom(bgr_f pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), 255);
    public static SKColor SKColorFrom(bgr_d pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), 255);

    public static SKColor SKColorFrom(lum_b pix) => new SKColor(pix.v, pix.v, pix.v, 255);
    public static SKColor SKColorFrom(lum_s pix) => new SKColor((byte)(pix.v / 257), (byte)(pix.v / 257), (byte)(pix.v / 257), 255);
    public static SKColor SKColorFrom(lum_f pix) => new SKColor((byte)(pix.v * 255), (byte)(pix.v * 255), (byte)(pix.v * 255), 255);
    public static SKColor SKColorFrom(lum_d pix) => new SKColor((byte)(pix.v * 255), (byte)(pix.v * 255), (byte)(pix.v * 255), 255);

    public static SKColor SKColorFrom(rgbla_b pix) => new SKColor(pix.r, pix.g, pix.b, pix.a);
    public static SKColor SKColorFrom(rgbla_s pix) => new SKColor((byte)(pix.r / 257), (byte)(pix.g / 257), (byte)(pix.b / 257), (byte)(pix.a / 257));
    public static SKColor SKColorFrom(rgbla_f pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));
    public static SKColor SKColorFrom(rgbla_d pix) => new SKColor((byte)(pix.r * 255), (byte)(pix.g * 255), (byte)(pix.b * 255), (byte)(pix.a * 255));

    public static SKColor SKColorFrom(hsv pix)
    {
        rgba_d d = (rgba_d)pix;
        return new SKColor((byte)(d.r * 255), (byte)(d.g * 255), (byte)(d.b * 255), (byte)(d.a * 255));
    }

    public static SKColorF SKColorFFrom(rgba_b pix) => new SKColorF(pix.r / 255f, pix.g / 255f, pix.b / 255f, pix.a / 255f);
    public static SKColorF SKColorFFrom(rgba_s pix) => new SKColorF(pix.r / 65535f, pix.g / 65535f, pix.b / 65535f, pix.a / 65535f);
    public static SKColorF SKColorFFrom(rgba_f pix) => new SKColorF(pix.r, pix.g, pix.b, pix.a);
    public static SKColorF SKColorFFrom(rgba_d pix) => new SKColorF((float)pix.r, (float)pix.g, (float)pix.b, (float)pix.a);

    public static SKColorF SKColorFFrom(bgra_b pix) => new SKColorF(pix.r / 255f, pix.g / 255f, pix.b / 255f, pix.a / 255f);
    public static SKColorF SKColorFFrom(bgra_s pix) => new SKColorF(pix.r / 65535f, pix.g / 65535f, pix.b / 65535f, pix.a / 65535f);
    public static SKColorF SKColorFFrom(bgra_f pix) => new SKColorF(pix.r, pix.g, pix.b, pix.a);
    public static SKColorF SKColorFFrom(bgra_d pix) => new SKColorF((float)pix.r, (float)pix.g, (float)pix.b, (float)pix.a);

    public static SKColorF SKColorFFrom(argb_b pix) => new SKColorF(pix.r / 255f, pix.g / 255f, pix.b / 255f, pix.a / 255f);
    public static SKColorF SKColorFFrom(argb_s pix) => new SKColorF(pix.r / 65535f, pix.g / 65535f, pix.b / 65535f, pix.a / 65535f);
    public static SKColorF SKColorFFrom(argb_f pix) => new SKColorF(pix.r, pix.g, pix.b, pix.a);
    public static SKColorF SKColorFFrom(argb_d pix) => new SKColorF((float)pix.r, (float)pix.g, (float)pix.b, (float)pix.a);

    public static SKColorF SKColorFFrom(abgr_b pix) => new SKColorF(pix.r / 255f, pix.g / 255f, pix.b / 255f, pix.a / 255f);
    public static SKColorF SKColorFFrom(abgr_s pix) => new SKColorF(pix.r / 65535f, pix.g / 65535f, pix.b / 65535f, pix.a / 65535f);
    public static SKColorF SKColorFFrom(abgr_f pix) => new SKColorF(pix.r, pix.g, pix.b, pix.a);
    public static SKColorF SKColorFFrom(abgr_d pix) => new SKColorF((float)pix.r, (float)pix.g, (float)pix.b, (float)pix.a);

    public static SKColorF SKColorFFrom(rgb_b pix) => new SKColorF(pix.r / 255f, pix.g / 255f, pix.b / 255f, 1.0f);
    public static SKColorF SKColorFFrom(rgb_s pix) => new SKColorF(pix.r / 65535f, pix.g / 65535f, pix.b / 65535f, 1.0f);
    public static SKColorF SKColorFFrom(rgb_f pix) => new SKColorF(pix.r, pix.g, pix.b, 1.0f);
    public static SKColorF SKColorFFrom(rgb_d pix) => new SKColorF((float)pix.r, (float)pix.g, (float)pix.b, 1.0f);

    public static SKColorF SKColorFFrom(bgr_b pix) => new SKColorF(pix.r / 255f, pix.g / 255f, pix.b / 255f, 1.0f);
    public static SKColorF SKColorFFrom(bgr_s pix) => new SKColorF(pix.r / 65535f, pix.g / 65535f, pix.b / 65535f, 1.0f);
    public static SKColorF SKColorFFrom(bgr_f pix) => new SKColorF(pix.r, pix.g, pix.b, 1.0f);
    public static SKColorF SKColorFFrom(bgr_d pix) => new SKColorF((float)pix.r, (float)pix.g, (float)pix.b, 1.0f);

    public static SKColorF SKColorFFrom(lum_b pix) => new SKColorF(pix.v / 255f, pix.v / 255f, pix.v / 255f, 1.0f);
    public static SKColorF SKColorFFrom(lum_s pix) => new SKColorF(pix.v / 65535f, pix.v / 65535f, pix.v / 65535f, 1.0f);
    public static SKColorF SKColorFFrom(lum_f pix) => new SKColorF(pix.v, pix.v, pix.v, 1.0f);
    public static SKColorF SKColorFFrom(lum_d pix) => new SKColorF((float)pix.v, (float)pix.v, (float)pix.v, 1.0f);

    public static SKColorF SKColorFFrom(rgbla_b pix) => new SKColorF(pix.r / 255f, pix.g / 255f, pix.b / 255f, pix.a / 255f);
    public static SKColorF SKColorFFrom(rgbla_s pix) => new SKColorF(pix.r / 65535f, pix.g / 65535f, pix.b / 65535f, pix.a / 65535f);
    public static SKColorF SKColorFFrom(rgbla_f pix) => new SKColorF(pix.r, pix.g, pix.b, pix.a);
    public static SKColorF SKColorFFrom(rgbla_d pix) => new SKColorF((float)pix.r, (float)pix.g, (float)pix.b, (float)pix.a);

    public static SKColorF SKColorFFrom(hsv pix)
    {
        rgba_d d = (rgba_d)pix;
        return new SKColorF((float)d.r, (float)d.g, (float)d.b, (float)d.a);
    }

    public static void SKColorTo(SKColor color, out rgba_b pix) => pix = new rgba_b(color.Red, color.Green, color.Blue, color.Alpha);
    public static void SKColorTo(SKColor color, out rgba_s pix) => pix = new rgba_s((ushort)(color.Red * 257), (ushort)(color.Green * 257), (ushort)(color.Blue * 257), (ushort)(color.Alpha * 257));
    public static void SKColorTo(SKColor color, out rgba_f pix) => pix = new rgba_f(color.Red / 255f, color.Green / 255f, color.Blue / 255f, color.Alpha / 255f);
    public static void SKColorTo(SKColor color, out rgba_d pix) => pix = new rgba_d(color.Red / 255.0, color.Green / 255.0, color.Blue / 255.0, color.Alpha / 255.0);

    public static void SKColorTo(SKColor color, out bgra_b pix) => pix = new bgra_b(color.Red, color.Green, color.Blue, color.Alpha);
    public static void SKColorTo(SKColor color, out bgra_s pix) => pix = new bgra_s((ushort)(color.Red * 257), (ushort)(color.Green * 257), (ushort)(color.Blue * 257), (ushort)(color.Alpha * 257));
    public static void SKColorTo(SKColor color, out bgra_f pix) => pix = new bgra_f(color.Red / 255f, color.Green / 255f, color.Blue / 255f, color.Alpha / 255f);
    public static void SKColorTo(SKColor color, out bgra_d pix) => pix = new bgra_d(color.Red / 255.0, color.Green / 255.0, color.Blue / 255.0, color.Alpha / 255.0);

    public static void SKColorTo(SKColor color, out argb_b pix) => pix = new argb_b(color.Red, color.Green, color.Blue, color.Alpha);
    public static void SKColorTo(SKColor color, out argb_s pix) => pix = new argb_s((ushort)(color.Red * 257), (ushort)(color.Green * 257), (ushort)(color.Blue * 257), (ushort)(color.Alpha * 257));
    public static void SKColorTo(SKColor color, out argb_f pix) => pix = new argb_f(color.Red / 255f, color.Green / 255f, color.Blue / 255f, color.Alpha / 255f);
    public static void SKColorTo(SKColor color, out argb_d pix) => pix = new argb_d(color.Red / 255.0, color.Green / 255.0, color.Blue / 255.0, color.Alpha / 255.0);

    public static void SKColorTo(SKColor color, out abgr_b pix) => pix = new abgr_b(color.Red, color.Green, color.Blue, color.Alpha);
    public static void SKColorTo(SKColor color, out abgr_s pix) => pix = new abgr_s((ushort)(color.Red * 257), (ushort)(color.Green * 257), (ushort)(color.Blue * 257), (ushort)(color.Alpha * 257));
    public static void SKColorTo(SKColor color, out abgr_f pix) => pix = new abgr_f(color.Red / 255f, color.Green / 255f, color.Blue / 255f, color.Alpha / 255f);
    public static void SKColorTo(SKColor color, out abgr_d pix) => pix = new abgr_d(color.Red / 255.0, color.Green / 255.0, color.Blue / 255.0, color.Alpha / 255.0);

    public static void SKColorTo(SKColor color, out rgb_b pix) => pix = new rgb_b(color.Red, color.Green, color.Blue);
    public static void SKColorTo(SKColor color, out rgb_s pix) => pix = new rgb_s((ushort)(color.Red * 257), (ushort)(color.Green * 257), (ushort)(color.Blue * 257));
    public static void SKColorTo(SKColor color, out rgb_f pix) => pix = new rgb_f(color.Red / 255f, color.Green / 255f, color.Blue / 255f);
    public static void SKColorTo(SKColor color, out rgb_d pix) => pix = new rgb_d(color.Red / 255.0, color.Green / 255.0, color.Blue / 255.0);

    public static void SKColorTo(SKColor color, out bgr_b pix) => pix = new bgr_b(color.Red, color.Green, color.Blue);
    public static void SKColorTo(SKColor color, out bgr_s pix) => pix = new bgr_s((ushort)(color.Red * 257), (ushort)(color.Green * 257), (ushort)(color.Blue * 257));
    public static void SKColorTo(SKColor color, out bgr_f pix) => pix = new bgr_f(color.Red / 255f, color.Green / 255f, color.Blue / 255f);
    public static void SKColorTo(SKColor color, out bgr_d pix) => pix = new bgr_d(color.Red / 255.0, color.Green / 255.0, color.Blue / 255.0);

    public static void SKColorTo(SKColor color, out lum_b pix) => pix = new lum_b((byte)(0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue));
    public static void SKColorTo(SKColor color, out lum_s pix) { byte l = (byte)(0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue); pix = new lum_s(l * 257); }
    public static void SKColorTo(SKColor color, out lum_f pix) => pix = new lum_f((0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue) / 255f);
    public static void SKColorTo(SKColor color, out lum_d pix) => pix = new lum_d((0.299 * color.Red + 0.587 * color.Green + 0.114 * color.Blue) / 255.0);

    public static void SKColorTo(SKColor color, out rgbla_b pix) { byte l = (byte)(0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue); pix = new rgbla_b(color.Red, color.Green, color.Blue, l, color.Alpha); }
    public static void SKColorTo(SKColor color, out rgbla_s pix) { int l = (int)(0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue) * 257; pix = new rgbla_s(color.Red * 257, color.Green * 257, color.Blue * 257, l, color.Alpha * 257); }
    public static void SKColorTo(SKColor color, out rgbla_f pix) { float l = (0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue) / 255f; pix = new rgbla_f(color.Red / 255f, color.Green / 255f, color.Blue / 255f, l, color.Alpha / 255f); }
    public static void SKColorTo(SKColor color, out rgbla_d pix) { double l = (0.299 * color.Red + 0.587 * color.Green + 0.114 * color.Blue) / 255.0; pix = new rgbla_d(color.Red / 255.0, color.Green / 255.0, color.Blue / 255.0, l, color.Alpha / 255.0); }

    public static void SKColorTo(SKColor color, out hsv pix)
    {
        rgba_d d = new rgba_d(color.Red / 255.0, color.Green / 255.0, color.Blue / 255.0, color.Alpha / 255.0);
        pix = (hsv)d;
    }

    public static void SKColorFTo(SKColorF color, out rgba_b pix) => pix = new rgba_b((byte)(color.Red * 255f), (byte)(color.Green * 255f), (byte)(color.Blue * 255f), (byte)(color.Alpha * 255f));
    public static void SKColorFTo(SKColorF color, out rgba_s pix) => pix = new rgba_s((ushort)(color.Red * 65535f), (ushort)(color.Green * 65535f), (ushort)(color.Blue * 65535f), (ushort)(color.Alpha * 65535f));
    public static void SKColorFTo(SKColorF color, out rgba_f pix) => pix = new rgba_f(color.Red, color.Green, color.Blue, color.Alpha);
    public static void SKColorFTo(SKColorF color, out rgba_d pix) => pix = new rgba_d(color.Red, color.Green, color.Blue, color.Alpha);

    public static void SKColorFTo(SKColorF color, out bgra_b pix) => pix = new bgra_b((byte)(color.Red * 255f), (byte)(color.Green * 255f), (byte)(color.Blue * 255f), (byte)(color.Alpha * 255f));
    public static void SKColorFTo(SKColorF color, out bgra_s pix) => pix = new bgra_s((ushort)(color.Red * 65535f), (ushort)(color.Green * 65535f), (ushort)(color.Blue * 65535f), (ushort)(color.Alpha * 65535f));
    public static void SKColorFTo(SKColorF color, out bgra_f pix) => pix = new bgra_f(color.Red, color.Green, color.Blue, color.Alpha);
    public static void SKColorFTo(SKColorF color, out bgra_d pix) => pix = new bgra_d(color.Red, color.Green, color.Blue, color.Alpha);

    public static void SKColorFTo(SKColorF color, out argb_b pix) => pix = new argb_b((byte)(color.Red * 255f), (byte)(color.Green * 255f), (byte)(color.Blue * 255f), (byte)(color.Alpha * 255f));
    public static void SKColorFTo(SKColorF color, out argb_s pix) => pix = new argb_s((ushort)(color.Red * 65535f), (ushort)(color.Green * 65535f), (ushort)(color.Blue * 65535f), (ushort)(color.Alpha * 65535f));
    public static void SKColorFTo(SKColorF color, out argb_f pix) => pix = new argb_f(color.Red, color.Green, color.Blue, color.Alpha);
    public static void SKColorFTo(SKColorF color, out argb_d pix) => pix = new argb_d(color.Red, color.Green, color.Blue, color.Alpha);

    public static void SKColorFTo(SKColorF color, out abgr_b pix) => pix = new abgr_b((byte)(color.Red * 255f), (byte)(color.Green * 255f), (byte)(color.Blue * 255f), (byte)(color.Alpha * 255f));
    public static void SKColorFTo(SKColorF color, out abgr_s pix) => pix = new abgr_s((ushort)(color.Red * 65535f), (ushort)(color.Green * 65535f), (ushort)(color.Blue * 65535f), (ushort)(color.Alpha * 65535f));
    public static void SKColorFTo(SKColorF color, out abgr_f pix) => pix = new abgr_f(color.Red, color.Green, color.Blue, color.Alpha);
    public static void SKColorFTo(SKColorF color, out abgr_d pix) => pix = new abgr_d(color.Red, color.Green, color.Blue, color.Alpha);

    public static void SKColorFTo(SKColorF color, out rgb_b pix) => pix = new rgb_b((byte)(color.Red * 255f), (byte)(color.Green * 255f), (byte)(color.Blue * 255f));
    public static void SKColorFTo(SKColorF color, out rgb_s pix) => pix = new rgb_s((ushort)(color.Red * 65535f), (ushort)(color.Green * 65535f), (ushort)(color.Blue * 65535f));
    public static void SKColorFTo(SKColorF color, out rgb_f pix) => pix = new rgb_f(color.Red, color.Green, color.Blue);
    public static void SKColorFTo(SKColorF color, out rgb_d pix) => pix = new rgb_d(color.Red, color.Green, color.Blue);

    public static void SKColorFTo(SKColorF color, out bgr_b pix) => pix = new bgr_b((byte)(color.Red * 255f), (byte)(color.Green * 255f), (byte)(color.Blue * 255f));
    public static void SKColorFTo(SKColorF color, out bgr_s pix) => pix = new bgr_s((ushort)(color.Red * 65535f), (ushort)(color.Green * 65535f), (ushort)(color.Blue * 65535f));
    public static void SKColorFTo(SKColorF color, out bgr_f pix) => pix = new bgr_f(color.Red, color.Green, color.Blue);
    public static void SKColorFTo(SKColorF color, out bgr_d pix) => pix = new bgr_d(color.Red, color.Green, color.Blue);

    public static void SKColorFTo(SKColorF color, out lum_b pix) => pix = new lum_b((byte)((0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue) * 255f));
    public static void SKColorFTo(SKColorF color, out lum_s pix) => pix = new lum_s((ushort)((0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue) * 65535f));
    public static void SKColorFTo(SKColorF color, out lum_f pix) => pix = new lum_f(0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue);
    public static void SKColorFTo(SKColorF color, out lum_d pix) => pix = new lum_d(0.299 * color.Red + 0.587 * color.Green + 0.114 * color.Blue);

    public static void SKColorFTo(SKColorF color, out rgbla_b pix) { byte l = (byte)((0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue) * 255f); pix = new rgbla_b((byte)(color.Red * 255f), (byte)(color.Green * 255f), (byte)(color.Blue * 255f), l, (byte)(color.Alpha * 255f)); }
    public static void SKColorFTo(SKColorF color, out rgbla_s pix) { ushort l = (ushort)((0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue) * 65535f); pix = new rgbla_s((ushort)(color.Red * 65535f), (ushort)(color.Green * 65535f), (ushort)(color.Blue * 65535f), l, (ushort)(color.Alpha * 65535f)); }
    public static void SKColorFTo(SKColorF color, out rgbla_f pix) { float l = 0.299f * color.Red + 0.587f * color.Green + 0.114f * color.Blue; pix = new rgbla_f(color.Red, color.Green, color.Blue, l, color.Alpha); }
    public static void SKColorFTo(SKColorF color, out rgbla_d pix) { double l = 0.299 * color.Red + 0.587 * color.Green + 0.114 * color.Blue; pix = new rgbla_d(color.Red, color.Green, color.Blue, l, color.Alpha); }

    public static void SKColorFTo(SKColorF color, out hsv pix)
    {
        rgba_d d = new rgba_d(color.Red, color.Green, color.Blue, color.Alpha);
        pix = (hsv)d;
    }

    
}