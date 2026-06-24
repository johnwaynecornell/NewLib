// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using NewLib;
using Lightning;
using Lightning.V1;
using CrystalCatalystLibrary.net;
using CrystalOpenGL;
using NewLib_Skia;

namespace GLInterop
{
    public class Texture : IDisposable
    {
        public uint Handle;
        public int Width;
        public int Height;

        public Type PixelType;

        // PixData format string for this texture, e.g. "rgba:int8", "rgba:int16", "rgba:float32"
        public string PixFormat;

        // ── Constructors ─────────────────────────────────────────────────────

        /// <summary>Creates a texture with the default pixel format (rgba:int8 / rgba_b).</summary>
        public Texture(int Width, int Height) : this(Width, Height, "rgba:int8") { }

        /// <summary>
        /// Creates a texture with the given PixData format string.
        /// Supported formats: any NewLib pixel type expressed as "channels:type",
        /// e.g. "rgba:int8", "rgba:int16", "bgra:int8", "rgba:float32", "rgba:float64".
        /// Formats not natively supported by OpenGL are auto-converted via CrystalOpenGL.
        /// </summary>
        public Texture(int Width, int Height, string pixFormat)
        {
            this.Width  = Width;
            this.Height = Height;
            PixFormat   = pixFormat;
            PixelType   = ResolvePixelType(pixFormat);

            Handle = CreateHandle_Modern(GLInteropContext.SilkGL, Width, Height, pixFormat);

            // Sync legacy format fields for GetPixels(IntPtr) and potential external use
            if (GLPixFormatMap.TryGetUploadFormat(pixFormat, out var ifmt, out var fmt, out var dt))
            {
                internal_format = (int)ifmt;
                format          = (int)fmt;
                data_type       = (int)dt;
            }

            Select();
            Sampler = new Sampler();
            Sampler.Bind(this);
            Sampler.SamplerSetFiltering(Gl.e_TextureMagFilter.LINEAR, Gl.e_TextureMinFilter.LINEAR);
        }

        /// <summary>
        /// Creates a texture for the given NewLib pixel struct type (e.g. typeof(rgba_b), typeof(rgba_s)).
        /// The format is inferred from the type name via <see cref="Pixels.pixFormatOf(Type)"/>.
        /// Defaults to rgba_b if the type is not recognised.
        /// </summary>
        public Texture(int Width, int Height, Type PixelType)
            : this(Width, Height, Pixels_NewLib.pixFormatOf(PixelType) is { Length: > 0 } pf ? pf : "rgba:int8")
        {
            this.PixelType = PixelType;
        }

        // ── Legacy format fields ─────────────────────────────────────────────

        public int internal_format;
        public int format;
        public int data_type;

        public Sampler Sampler;

        // ── Wrap / select / render-to ─────────────────────────────────────────

        public enum e_WrapMode { GL_CLAMP_TO_EDGE = 0x812F }

        public void WrapMode(Gl.e_TextureWrapMode x, Gl.e_TextureWrapMode y)
            => GL.WrapMode(Handle, x, y);

        public void Select() => GL.SelectTexture(Handle);

        public void BeginRenderTo() => GL.BeginRenderToTexture(Handle, Width, Height);
        public void EndRenderTo()   => GL.EndRenderToTexture();

        ~Texture() { }

        public virtual void Dispose()
        {
            Sampler.Dispose();
            GL.DestroyTexture(Handle);
        }

        // ── SetPixels overloads ───────────────────────────────────────────────

        /// <summary>Upload from a pinned raw byte pointer (format must match PixFormat).</summary>
        public void SetPixels(IntPtr buffer)
        {
            var pd = MakePixData(buffer, PixFormat, Width, Height);
            GLTextureHelper.WritePixels(GLInteropContext.SilkGL, Handle, pd);
        }

        /// <summary>Upload from a raw byte array (rgba_b / rgba:int8 assumed).</summary>
        public void SetPixels(byte[] Mem)
            => GL.SetPixels(Handle, Width, Height, internal_format, format, data_type, Mem);

        /// <summary>Upload from an array (rank 1 or 2). Dimensions and type are validated.</summary>
        public void SetPixels(Array data)
            => GL.SetPixels(Handle, Width, Height, internal_format, format, data_type, data);

        /// <summary>Upload from a BEisel (rgba:int8).</summary>
        public void SetPixels(BEisel B)
        {
            using var lease = B.PixelLease();
            SetPixels(lease.Data);
        }

        /// <summary>Upload from a SEisel (rgba:int16).</summary>
        public void SetPixels(SEisel S)
        {
            using var lease = S.PixelLease();
            SetPixelsFromEisel(lease.Data, S.PixelFormat, S.Width, S.Height);
        }

        /// <summary>Upload from a FEisel (rgba:float32).</summary>
        public void SetPixels(FEisel F)
        {
            using var lease = F.PixelLease();
            SetPixelsFromEisel(lease.Data, F.PixelFormat, F.Width, F.Height);
        }

        /// <summary>Upload from a DEisel (rgba:float64). Converted to float32 automatically.</summary>
        public void SetPixels(DEisel E, bool Invert = true)
        {
            // Note: Invert is ignored in the modern path; DEisel is auto-converted to rgba:float32.
            using var lease = E.PixelLease();
            SetPixelsFromEisel(lease.Data, E.PixelFormat, E.Width, E.Height);
        }

        /// <summary>Upload from any _Eisel subclass using its PixelFormat string.</summary>
        public void SetPixels(_Eisel e)
        {
            using var lease = e.PixelLease();
            SetPixelsFromEisel(lease.Data, e.PixelFormat, e.Width, e.Height);
        }

        // ── GetPixels overloads ───────────────────────────────────────────────

        /// <summary>Readback into a pinned raw byte pointer (format must match PixFormat).</summary>
        public void GetPixels(IntPtr buffer)
        {
            Select();
            GL.GetPixels2(Handle, format, data_type, buffer);
        }

        /// <summary>Readback into an array (rank 1 or 2). Dimensions and type are validated.</summary>
        public void GetPixels(Array data)
            => GL.GetPixels(Handle, Width, Height, format, data_type, data);

        public T[,] ToArray<T>()
        {
            T[,] data = new T[Height, Width];
            GetPixels(data);
            return data;
        }

        public Array ToArray()
        {
            Array data = Array.CreateInstance(PixelType, Height, Width);
            GetPixels(data);
            return data;
        }

        /// <summary>Readback into a BEisel (rgba:int8).</summary>
        public void GetPixels(BEisel B)
        {
            Select();
            using var lease = B.PixelLease();
            GetPixels(lease.Data);
        }

        /// <summary>Readback into a SEisel (rgba:int16).</summary>
        public void GetPixels(SEisel S)
            => GetPixelsIntoEisel(S);

        /// <summary>Readback into a FEisel (rgba:float32).</summary>
        public void GetPixels(FEisel F)
            => GetPixelsIntoEisel(F);

        /// <summary>Readback into a DEisel (rgba:float64).</summary>
        public void GetPixels(DEisel E) => GetPixelsIntoEisel(E);

        /// <summary>Readback into any _Eisel subclass using its PixelFormat string.</summary>
        public void GetPixels(_Eisel e) => GetPixelsIntoEisel(e);

        // ── Helpers ──────────────────────────────────────────────────────────

        private void SetPixelsFromEisel(IntPtr data, string eiselFormat, int w, int h)
        {
            var pd = MakePixData(data, eiselFormat, w, h);
            GLTextureHelper.WritePixels(GLInteropContext.SilkGL, Handle, pd);
        }

        private void GetPixelsIntoEisel(_Eisel e)
        {
            using var result = GLTextureHelper.ReadPixels(GLInteropContext.SilkGL, Handle, e.PixelFormat);
            if (result)
            {
                PixDataEisel.SetEiselFromPixData(e, result);
            }
        }

        private static PixData MakePixData(IntPtr data, string pixFormat, int w, int h)
            => new PixData
            {
                pix_format      = pixFormat,
                pix_data        = data,
                pix_data_length = (IntPtr)PixFormats.GetExpectedByteLength(pixFormat, w, h),
                width           = w,
                height          = h,
                // No pix_data_free — caller owns the memory.
            };

        private static uint CreateHandle_Modern(Silk.NET.OpenGL.GL gl, int w, int h, string pixFormat)
        {
            int byteCount = PixFormats.GetExpectedByteLength(pixFormat, w, h);
            byte[] zeroed = new byte[byteCount];
            GCHandle pinned = GCHandle.Alloc(zeroed, GCHandleType.Pinned);
            try
            {
                var pd = new PixData
                {
                    pix_format      = pixFormat,
                    pix_data        = pinned.AddrOfPinnedObject(),
                    pix_data_length = (IntPtr)byteCount,
                    width           = w,
                    height          = h,
                };
                return GLTextureHelper.CreateTexture2DFromPixData(gl, pd, generateMipmaps: false);
            }
            finally
            {
                pinned.Free();
            }
        }

        private static Type ResolvePixelType(string pixFormat)
        {
            string name = Pixels_NewLib.pixTypeNameFor(pixFormat);
            if (name.Length > 0)
            {
                var t = Pixels_NewLib.pixType(name);
                if (t != null) return t;
            }
            return typeof(rgba_b);
        }
    }
}
