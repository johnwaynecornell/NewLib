using System.Reflection;
using System.IO;
using System.Runtime.InteropServices;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using Lightning;
using NewLib;
using SkiaSharp;
using Pixels = CrystalCatalystLibrary.net.Pixels;

namespace NewLib_Skia;

public class PixDataEisel
{
    /// <summary>
    /// Executes an action with a temporary <see cref="PixData"/> view of the <see cref="_Eisel"/>.
    /// </summary>
    /// <param name="eisel">The eisel to view.</param>
    /// <param name="action">The action to execute with the <see cref="PixData"/>.</param>
    public static void WithPixDataView(_Eisel eisel, Action<PixData> action)
    {
        ArgumentNullException.ThrowIfNull(eisel);
        ArgumentNullException.ThrowIfNull(action);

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
    
    /// <summary>
    /// Executes a function with a temporary <see cref="PixData"/> view of the <see cref="_Eisel"/> and returns its result.
    /// </summary>
    /// <typeparam name="T">The return type of the function.</typeparam>
    /// <param name="eisel">The eisel to view.</param>
    /// <param name="func">The function to execute with the <see cref="PixData"/>.</param>
    /// <returns>The result of the function.</returns>
    public static T WithPixDataView<T>(_Eisel eisel, Func<PixData, T> func)
    {
        ArgumentNullException.ThrowIfNull(eisel);
        ArgumentNullException.ThrowIfNull(func);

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
    /// <param name="eisel">The eisel to view.</param>
    /// <param name="action">The action to execute with the <see cref="SKBitmap"/>.</param>
    /// <param name="alphaType">Optional alpha type for the bitmap view.</param>
    public static void WithBitmapView(_Eisel eisel, Action<SKBitmap> action, SKAlphaType? alphaType = null)
    {
        ArgumentNullException.ThrowIfNull(eisel);
        ArgumentNullException.ThrowIfNull(action);
        
        WithPixDataView(eisel,  (data => PixDataSkia.WithBitmapView(data, action, alphaType)));
        
    }

    /// <summary>
    /// Executes a function with a temporary <see cref="SKBitmap"/> view of the <see cref="_Eisel"/> and returns its result.
    /// </summary>
    /// <typeparam name="T">The return type of the function.</typeparam>
    /// <param name="eisel">The eisel to view.</param>
    /// <param name="func">The function to execute with the <see cref="SKBitmap"/> and return a result.</param>
    /// <param name="alphaType">Optional alpha type for the bitmap view.</param>
    /// <returns>The result of the function.</returns>
    public static T WithBitmapView<T>(_Eisel eisel, Func<SKBitmap, T> func, SKAlphaType? alphaType = null)
    {
        ArgumentNullException.ThrowIfNull(eisel);
        ArgumentNullException.ThrowIfNull(func);
        
        return WithPixDataView(eisel,  (data => PixDataSkia.WithBitmapView<T>(data, func, alphaType)));
    }

    /// <summary>
    /// Executes an action with a temporary <see cref="SKCanvas"/> targeting the <see cref="_Eisel"/>.
    /// </summary>
    /// <param name="eisel">The eisel to draw on.</param>
    /// <param name="action">The action to execute with the <see cref="SKBitmap"/> and <see cref="SKCanvas"/>.</param>
    /// <param name="alphaType">Optional alpha type for the bitmap view.</param>
    public static void WithCanvasView(_Eisel eisel, Action<SKBitmap, SKCanvas> action, SKAlphaType? alphaType = null)
    {
        ArgumentNullException.ThrowIfNull(eisel);
        ArgumentNullException.ThrowIfNull(action);

        WithPixDataView(eisel,  (data => PixDataSkia.WithCanvasView(data, action, alphaType)));
    }

    /// <summary>
    /// Executes a function with a temporary <see cref="SKCanvas"/> targeting the <see cref="_Eisel"/> and returns its result.
    /// </summary>
    /// <typeparam name="T">The return type of the function.</typeparam>
    /// <param name="eisel">The eisel to draw on.</param>
    /// <param name="func">The function to execute with the <see cref="SKBitmap"/> and <see cref="SKCanvas"/> and return a result.</param>
    /// <param name="alphaType">Optional alpha type for the bitmap view.</param>
    /// <returns>The result of the function.</returns>
    public static T WithCanvasView<T>(_Eisel eisel, Func<SKBitmap, SKCanvas, T> func, SKAlphaType? alphaType = null)
    {
        ArgumentNullException.ThrowIfNull(eisel);
        ArgumentNullException.ThrowIfNull(func);

        return WithPixDataView(eisel,  (data => PixDataSkia.WithCanvasView<T>(data, func, alphaType)));
    }

    public static void SetEiselFromPixData(_Eisel eisel, PixData data)
    {
        ArgumentNullException.ThrowIfNull(eisel);
        ArgumentNullException.ThrowIfNull(data);

        PixData proxy = new PixData();
        
        if (data.pix_format != eisel.PixelFormat)
        {
            proxy = Pixels.ConvertPixelsPix(ref data, eisel.PixelFormat);
        }

        Type pixelType = eisel.PixelType;
        
        int sz = Marshal.SizeOf(pixelType);

        IntPtr data_ptr = proxy ? proxy.pix_data : data.pix_data;
        
        using var lease = eisel.PixelLease();
        _Threading.Batch.DistributeUneven((start, end, entry, param) =>
        {
            IntPtr dst = (IntPtr) (lease.Data + start * eisel.Width * sz);
            IntPtr src = (IntPtr) (data_ptr + start * eisel.Width * sz);
            long l = (start - end) * eisel.Width * sz;
            
            byte[] buffer = new byte[l];

            Marshal.Copy(src, buffer, 0, buffer.Length);
            Marshal.Copy(buffer, 0, dst, buffer.Length);

            return null;
        }, 0, eisel.Height, null);
        
        if (proxy) proxy.Dispose();
        
    }

    /// <summary>
    /// Loads an image from a file into a new <see cref="_Eisel"/> of the specified type.
    /// </summary>
    /// <param name="file">Path to the image file.</param>
    /// <param name="EiselType">The type of <see cref="_Eisel"/> to create (must have a constructor taking width and height).</param>
    /// <returns>A new <see cref="_Eisel"/> containing the image data.</returns>
    /// <exception cref="ArgumentException">Thrown if EiselType is not an <see cref="_Eisel"/> or lacks the required constructor.</exception>
    public static _Eisel LoadFromFile(string file, Type EiselType)
    {
        if (!typeof(_Eisel).IsAssignableFrom(EiselType))
            throw new ArgumentException($"Type {EiselType.Name} does not inherit from _Eisel", nameof(EiselType));

        using SKBitmap bmp = SKBitmap.Decode(file);
        if (bmp == null) throw new IOException($"Failed to decode image from {file}");

        var constructor = EiselType.GetConstructor(BindingFlags.Public | BindingFlags.Instance, null, new Type[] { typeof(int), typeof(int) }, null);
        if (constructor == null) throw new ArgumentException($"Type {EiselType.Name} does not have a public (int, int) constructor", nameof(EiselType));

        _Eisel A = (_Eisel)constructor.Invoke(new object[] { bmp.Width, bmp.Height });
        PixDataEisel.WithCanvasView(A, (bitmap, canvas) => canvas.DrawBitmap(bmp, 0, 0));
        
        return A;
    }

    /// <summary>
    /// Loads an image from a file into a new <see cref="_Eisel"/> of type <typeparamref name="TEisel"/>.
    /// </summary>
    /// <typeparam name="TEisel">The type of <see cref="_Eisel"/> to create.</typeparam>
    /// <param name="file">Path to the image file.</param>
    /// <returns>A new <typeparamref name="TEisel"/> containing the image data.</returns>
    public static TEisel LoadFromFile<TEisel>(string file) where TEisel : _Eisel
    {
        return (TEisel)LoadFromFile(file, typeof(TEisel));
    }


}