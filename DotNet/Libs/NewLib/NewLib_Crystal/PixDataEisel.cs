using System.Reflection;
using System.IO;
using System.Runtime.InteropServices;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using Lightning;
using NewLib;
using SkiaSharp;

namespace NewLib_Skia;

    /// <summary>
    /// Provides interoperability between <see cref="Eisel"/>, <see cref="PixData"/>, and <see cref="SKBitmap"/>.
    /// This class serves as a bridge for using SkiaSharp and CrystalCatalyst library features with NewLib eisel buffers.
    /// </summary>
    public class PixDataEisel
    {
        /// <summary>
        /// Executes an action with a temporary <see cref="PixData"/> view of the <see cref="Eisel"/>.
        /// </summary>
        /// <param name="eisel">The eisel to view.</param>
        /// <param name="action">The action to execute with the <see cref="PixData"/>.</param>
        public static void WithPixDataView(Eisel eisel, Action<PixData> action)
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
                pix.pix_data_length = pix.width * pix.height * Marshal.SizeOf(eisel.PixelType);
                
                action(pix);
            }
        }
        
        /// <summary>
        /// Executes an action with a temporary <see cref="PixData"/> view of a 2D <see cref="Array"/>.
        /// </summary>
        /// <param name="array">The 2D array to view.</param>
        /// <param name="action">The action to execute with the <see cref="PixData"/>.</param>
        public static void WithPixDataView(Array array, Action<PixData> action)
        {
            ArgumentNullException.ThrowIfNull(array);
            ArgumentNullException.ThrowIfNull(action);

            PixData pixData = new PixData();
            pixData.width = array.GetLength(0);
            pixData.height = array.GetLength(1);
            var elementType = array.GetType().GetElementType();
            if (elementType == null) throw new ArgumentException("Array must have an element type", nameof(array));
            pixData.pix_format = Pixels_NewLib.pixFormatOf(elementType);

            GCHandle handle = GCHandle.Alloc(array, GCHandleType.Pinned);
            try
            {
                pixData.pix_data = handle.AddrOfPinnedObject();
                pixData.pix_data_free = null;
                
                action(pixData);
                
            }
            finally
            {
                handle.Free();
            }
        }
        
        /// <summary>
        /// Executes a function with a temporary <see cref="PixData"/> view of the <see cref="Eisel"/> and returns its result.
        /// </summary>
        /// <typeparam name="T">The return type of the function.</typeparam>
        /// <param name="eisel">The eisel to view.</param>
        /// <param name="func">The function to execute with the <see cref="PixData"/>.</param>
        /// <returns>The result of the function.</returns>
        public static T WithPixDataView<T>(Eisel eisel, Func<PixData, T> func)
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
        /// Executes an action with a temporary <see cref="SKBitmap"/> view of the <see cref="Eisel"/>.
        /// </summary>
        /// <param name="eisel">The eisel to view.</param>
        /// <param name="action">The action to execute with the <see cref="SKBitmap"/>.</param>
        /// <param name="alphaType">Optional alpha type for the bitmap view.</param>
        public static void WithBitmapView(Eisel eisel, Action<SKBitmap> action, SKAlphaType? alphaType = null)
        {
            ArgumentNullException.ThrowIfNull(eisel);
            ArgumentNullException.ThrowIfNull(action);
            
            WithPixDataView(eisel,  (data => PixDataSkia.WithBitmapView(data, action, alphaType)));
            
        }

        /// <summary>
        /// Executes a function with a temporary <see cref="SKBitmap"/> view of the <see cref="Eisel"/> and returns its result.
        /// </summary>
        /// <typeparam name="T">The return type of the function.</typeparam>
        /// <param name="eisel">The eisel to view.</param>
        /// <param name="func">The function to execute with the <see cref="SKBitmap"/> and return a result.</param>
        /// <param name="alphaType">Optional alpha type for the bitmap view.</param>
        /// <returns>The result of the function.</returns>
        public static T WithBitmapView<T>(Eisel eisel, Func<SKBitmap, T> func, SKAlphaType? alphaType = null)
        {
            ArgumentNullException.ThrowIfNull(eisel);
            ArgumentNullException.ThrowIfNull(func);
            
            return WithPixDataView(eisel,  (data => PixDataSkia.WithBitmapView<T>(data, func, alphaType)));
        }

        /// <summary>
        /// Executes an action with a temporary <see cref="SKCanvas"/> targeting the <see cref="Eisel"/>.
        /// </summary>
        /// <param name="eisel">The eisel to draw on.</param>
        /// <param name="action">The action to execute with the <see cref="SKBitmap"/> and <see cref="SKCanvas"/>.</param>
        /// <param name="alphaType">Optional alpha type for the bitmap view.</param>
        public static void WithCanvasView(Eisel eisel, Action<SKBitmap, SKCanvas> action, SKAlphaType? alphaType = null)
        {
            ArgumentNullException.ThrowIfNull(eisel);
            ArgumentNullException.ThrowIfNull(action);

            WithPixDataView(eisel,  (data => PixDataSkia.WithCanvasView(data, action, alphaType)));
        }

        /// <summary>
        /// Executes a function with a temporary <see cref="SKCanvas"/> targeting the <see cref="Eisel"/> and returns its result.
        /// </summary>
        /// <typeparam name="T">The return type of the function.</typeparam>
        /// <param name="eisel">The eisel to draw on.</param>
        /// <param name="func">The function to execute with the <see cref="SKBitmap"/> and <see cref="SKCanvas"/> and return a result.</param>
        /// <param name="alphaType">Optional alpha type for the bitmap view.</param>
        /// <returns>The result of the function.</returns>
        public static T WithCanvasView<T>(Eisel eisel, Func<SKBitmap, SKCanvas, T> func, SKAlphaType? alphaType = null)
        {
            ArgumentNullException.ThrowIfNull(eisel);
            ArgumentNullException.ThrowIfNull(func);

            return WithPixDataView(eisel,  (data => PixDataSkia.WithCanvasView<T>(data, func, alphaType)));
        }

        /// <summary>
        /// Copies pixel data from a <see cref="PixData"/> structure into an <see cref="Eisel"/>.
        /// Performs format conversion if necessary.
        /// </summary>
        /// <param name="eisel">The destination eisel.</param>
        /// <param name="data">The source pixel data.</param>
        public static void SetEiselFromPixData(Eisel eisel, PixData data)
        {
            ArgumentNullException.ThrowIfNull(eisel);
            ArgumentNullException.ThrowIfNull(data);

            PixData? proxy = null;

            try
            {
                PixData src = data;

                if (data.pix_format != eisel.PixelFormat)
                {
                    proxy = Pixels.ConvertPixelsPix(ref data, eisel.PixelFormat);
                    src = proxy.Value;
                }

                using var lease = eisel.PixelLease();
                Pixels.CopyTo(ref src, lease.Data);
            }
            finally
            {
                proxy?.Dispose();
            }
        }

        /// <summary>
        /// Converts <see cref="PixData"/> to a 2D .NET <see cref="Array"/>.
        /// </summary>
        /// <param name="data">The source pixel data.</param>
        /// <returns>A new 2D array containing the pixels.</returns>
        public static Array ToArray(PixData data)
        {
            Type pixType = Pixels_NewLib.pixType(Pixels_NewLib.pixTypeNameFor(data.pix_format));
            Array Return = Array.CreateInstance(pixType, data.width, data.height);
            WithPixDataView(Return, pixData =>
            {
                Pixels.CopyTo(ref pixData, data.pix_data);
            });
            
            return Return;
        }
        
        /// <summary>
        /// Creates a <see cref="PixData"/> structure from a 2D .NET <see cref="Array"/>.
        /// The returned <see cref="PixData"/> owns a copy of the array data.
        /// </summary>
        /// <param name="array">The source array.</param>
        /// <returns>A new <see cref="PixData"/> instance.</returns>
        public static PixData FromArray(Array array)
        {
            PixData r = new PixData();
            WithPixDataView(array, pixData =>
            {
                r = Pixels.CopyOrConvertPix(ref pixData, pixData.pix_format);
            });
            
            return r;
        }

        /// <summary>
        /// Copies pixels from <see cref="PixData"/> to an existing 2D <see cref="Array"/>.
        /// Validates dimensions and format.
        /// </summary>
        /// <param name="pix">The source pixel data.</param>
        /// <param name="Return">The destination array.</param>
        public static void GetPixelsArrayExplicit(PixData pix, Array Return)
        {
            ArgumentNullException.ThrowIfNull(pix);
            ArgumentNullException.ThrowIfNull(Return);
            
            if (Return.Rank != 2)
            {
                throw new ArgumentException(
                    $"Array must be two-dimensional, got {Return.Rank} dimensions",
                    nameof(Return));
            }

            if (Return.GetLength(0) != pix.width || Return.GetLength(1) != pix.height)
            {
                throw new ArgumentException(
                    $"Array dimensions ({Return.GetLength(0)}x{Return.GetLength(1)}) do not match PixData dimensions ({pix.width}x{pix.height})",
                    nameof(Return));
            }

            var elementType = Return.GetType().GetElementType();
            if (elementType == null) throw new ArgumentException("Array must have an element type", nameof(Return));
            string expectedFormat = Pixels_NewLib.pixFormatOf(elementType);
            if (expectedFormat != pix.pix_format)
            {
                throw new ArgumentException(
                    $"Array element type does not match PixData format. Expected {expectedFormat}, got {pix.pix_format}",
                    nameof(Return));
            }
            
            IntPtr expectedLength = PixFormats.GetExpectedByteLength(expectedFormat, pix.width, pix.height);
            
            if (pix.pix_data_length != expectedLength) throw new ArgumentException(
                $"Array length ({pix.pix_data_length}) does not match expected length ({expectedLength})",
                nameof(Return));

            WithPixDataView(Return, pixData => { Pixels.CopyTo(ref pix, pixData.pix_data); });
        }

        /// <summary>
        /// Copies pixels from a 2D <see cref="Array"/> to an existing <see cref="PixData"/>.
        /// Validates dimensions and format.
        /// </summary>
        /// <param name="pix">The destination pixel data.</param>
        /// <param name="Source">The source array.</param>
        public static void SetPixelsArrayExplicit(PixData pix, Array Source)
        {
            ArgumentNullException.ThrowIfNull(pix);
            ArgumentNullException.ThrowIfNull(Source);

            if (Source.Rank != 2)
            {
                throw new ArgumentException(
                    $"Array must be two-dimensional, got {Source.Rank} dimensions",
                    nameof(Source));
            }
            
            if (Source.GetLength(0) != pix.width || Source.GetLength(1) != pix.height)
            {
                throw new ArgumentException(
                    $"Array dimensions ({Source.GetLength(0)}x{Source.GetLength(1)}) do not match PixData dimensions ({pix.width}x{pix.height})",
                    nameof(Source));
            }

            var elementType = Source.GetType().GetElementType();
            if (elementType == null) throw new ArgumentException("Array must have an element type", nameof(Source));
            string expectedFormat = Pixels_NewLib.pixFormatOf(elementType);
            if (expectedFormat != pix.pix_format)
            {
                throw new ArgumentException(
                    $"Array element type does not match PixData format. Expected {expectedFormat}, got {pix.pix_format}",
                    nameof(Source));
            }
            
            IntPtr expectedLength = PixFormats.GetExpectedByteLength(expectedFormat, pix.width, pix.height);
            
            if (pix.pix_data_length != expectedLength) throw new ArgumentException(
                $"Array length ({pix.pix_data_length}) does not match expected length ({expectedLength})",
                nameof(Source));
            
            WithPixDataView(Source, pixData => { Pixels.CopyFrom(ref pix, pixData.pix_data); });
        }
        
        /// <summary>
        /// Loads an image from a file into a new <see cref="Eisel"/> of the specified type.
        /// </summary>
        /// <param name="file">Path to the image file.</param>
        /// <param name="eiselType">The type of <see cref="Eisel"/> to create (must have a constructor taking width and height).</param>
        /// <returns>A new <see cref="Eisel"/> containing the image data.</returns>
        /// <exception cref="ArgumentException">Thrown if EiselType is not an <see cref="Eisel"/> or lacks the required constructor.</exception>
        /// <exception cref="IOException">Thrown if the image cannot be decoded.</exception>
        public static Eisel LoadFromFile(string file, Type eiselType)
        {
            using SKBitmap bmp = SKBitmap.Decode(file);
            if (bmp == null) throw new IOException($"Failed to decode image from {file}");

            Eisel eisel = Eisel.CreateEisel(bmp.Width, bmp.Height, eiselType);
            
            using PixData bmp_view = PixDataSkia.CreatePixDataView(bmp);
            
            PixDataEisel.SetEiselFromPixData(eisel, bmp_view);
            
            return eisel;
        }
        
        /// <summary>
        /// Saves an <see cref="Eisel"/> to a file in the specified format.
        /// Handles color format conversion if necessary.
        /// </summary>
        /// <param name="eisel">The eisel to save.</param>
        /// <param name="file">The destination file path.</param>
        /// <param name="format">The image format (e.g., PNG, JPEG).</param>
        /// <param name="quality">The encoding quality (0-100).</param>
        public static void SaveToFile(Eisel eisel, string file, SKEncodedImageFormat format, int quality=100)
        {
            PixDataEisel.WithPixDataView(eisel, eisel_view =>
            {
                PixData proxy = default;
                SKBitmap bmp;
                if (PixDataSkia.TryGetImageInfo(eisel_view, out var info, null))
                {
                    bmp = PixDataSkia.CreateBitmapView(eisel_view);
                } else
                {

                    proxy = Pixels.ConvertPixelsPix(ref eisel_view, "rgba:int8");
                    bmp = PixDataSkia.CreateBitmapView(proxy);
                }

                try
                {
                    using Stream fileStream = File.OpenWrite(file);
                    bmp.Encode(fileStream, format, quality: quality);
                    
                }
                finally
                {
                    bmp.Dispose();
                    if (proxy) proxy.Dispose();
                } 
            });
        }

        /// <summary>
        /// Loads an image from a file into a new <see cref="Eisel"/> of type <typeparamref name="TEisel"/>.
        /// </summary>
        /// <typeparam name="TEisel">The type of <see cref="Eisel"/> to create.</typeparam>
        /// <param name="file">Path to the image file.</param>
        /// <returns>A new <typeparamref name="TEisel"/> containing the image data.</returns>
        public static TEisel LoadFromFile<TEisel>(string file) where TEisel : Eisel
        {
            return (TEisel)LoadFromFile(file, typeof(TEisel));
        }
    }