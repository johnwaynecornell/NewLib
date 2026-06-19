using System.Reflection;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using NewLib;
using SkiaSharp;

namespace NewLib_Skia;

public class PixDataEisel
{
    public static void WithPixDataView(_Eisel eisel, Action<PixData> action)
    {
        using (var lease = eisel.PixelLease())
        {
            PixData pix = new PixData();
            pix.width = eisel.Width;
            pix.height = eisel.Height;
            pix.pix_format = eisel.PixelFormat;
            pix.pix_data_free = null;
            pix.pix_data = lease.Data;
            
            action(pix);
        }
    }
    
    public static T WithPixDataView<T>(_Eisel eisel, Func<PixData, T> func)
    {
        using (var lease = eisel.PixelLease())
        {
            PixData pix = new PixData();
            pix.width = eisel.Width;
            pix.height = eisel.Height;
            pix.pix_format = eisel.PixelFormat;
            pix.pix_data_free = null;
            pix.pix_data = lease.Data;
            
            return func(pix);
        }
    }

    
    /// <summary>
    /// Executes an action with a temporary <see cref="SKBitmap"/> view of the <see cref="_Eisel"/>.
    /// </summary>
    public static void WithBitmapView(_Eisel eisel, Action<SKBitmap> action, SKAlphaType? alphaType = null)
    {
        ArgumentNullException.ThrowIfNull(action);
        
        WithPixDataView(eisel,  (data => PixDataSkia.WithBitmapView(data, action, alphaType)));
        
    }

    /// <summary>
    /// Executes a function with a temporary <see cref="SKBitmap"/> view of the <see cref="_Eisel"/> and returns its result.
    /// </summary>
    public static T WithBitmapView<T>(_Eisel eisel, Func<SKBitmap, T> func, SKAlphaType? alphaType = null)
    {
        ArgumentNullException.ThrowIfNull(func);
        
        return WithPixDataView(eisel,  (data => PixDataSkia.WithBitmapView<T>(data, func, alphaType)));
    }

    /// <summary>
    /// Executes an action with a temporary <see cref="SKCanvas"/> targeting the <see cref="_Eisel"/>.
    /// </summary>
    public static void WithCanvasView(_Eisel eisel, Action<SKBitmap, SKCanvas> action, SKAlphaType? alphaType = null)
    {
        ArgumentNullException.ThrowIfNull(action);

        WithPixDataView(eisel,  (data => PixDataSkia.WithCanvasView(data, action, alphaType)));
    }

    /// <summary>
    /// Executes a function with a temporary <see cref="SKCanvas"/> targeting the <see cref="_Eisel"/> and returns its result.
    /// </summary>
    public static T WithCanvasView<T>(_Eisel eisel, Func<SKBitmap, SKCanvas, T> func, SKAlphaType? alphaType = null)
    {
        ArgumentNullException.ThrowIfNull(func);

        return WithPixDataView(eisel,  (data => PixDataSkia.WithCanvasView<T>(data, func, alphaType)));
    }


    public static _Eisel LoadFromFile(string file, Type EiselType)
    {
        SKBitmap bmp;
        using FileStream f = new FileStream(file, FileMode.Open);
        bmp = SKBitmap.Decode(f);

        _Eisel A = (_Eisel) EiselType.GetConstructor(BindingFlags.Public | BindingFlags.Instance, new Type[]{typeof(int),typeof(int)}).Invoke(new object[]{bmp.Width, bmp.Height});
        PixDataEisel.WithCanvasView(A, (bitmap, canvas) => canvas.DrawBitmap(bmp, 0, 0));
        
        return A;
    }


}