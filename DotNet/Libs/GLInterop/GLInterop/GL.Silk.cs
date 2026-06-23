// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
//
// GL.Silk.cs — Silk.NET implementations that replace every JWC_GLStub DllImport.
// The public method signatures are preserved so existing callers recompile unchanged.
//
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using NewLib;
using Lightning;
using CrystalOpenGL;
using Silk.NET.OpenGL;

namespace GLInterop
{
    public partial class GL
    {
        // ── GL instance accessor ──────────────────────────────────────────────

        // Fully-qualified to avoid shadowing by the outer GL class name.
        private static Silk.NET.OpenGL.GL Silk => GLInteropContext.SilkGL;

        // ── Sampler unit assignment ───────────────────────────────────────────
        //
        // JWC_GLStub used `unit = texture.Handle` in BindTexture and `unit = sampler.Handle` in
        // SamplerUniform.  This replaced that fragile implicit mapping with an explicit per-thread
        // dictionary so sampler objects get stable units regardless of creation order.

        [ThreadStatic] private static Dictionary<uint, int>? _samplerUnitMap;
        [ThreadStatic] private static int _nextSamplerUnit;

        private static Dictionary<uint, int> SamplerUnits
            => _samplerUnitMap ??= new Dictionary<uint, int>();

        private static int GetOrAssignUnit(uint samplerHandle)
        {
            if (!SamplerUnits.TryGetValue(samplerHandle, out int unit))
                SamplerUnits[samplerHandle] = unit = _nextSamplerUnit++;
            return unit;
        }

        // ── Shader / program error capture ───────────────────────────────────

        private static string _lastError = "";
        private static GCHandle _errorBytesHandle;

        public static IntPtr TextError()
        {
            if (_errorBytesHandle.IsAllocated) _errorBytesHandle.Free();
            byte[] bytes = Encoding.UTF8.GetBytes(_lastError + "\0");
            _errorBytesHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
            return _errorBytesHandle.AddrOfPinnedObject();
        }

        // ── Render-to-texture FBO state (thread-static) ───────────────────────

        [ThreadStatic] private static uint _rttFbo;
        [ThreadStatic] private static uint _rttRbo;
        [ThreadStatic] private static int  _rttPrevFbo;
        [ThreadStatic] private static int[]? _rttPrevVp;

        // ── Struct-to-float helper ────────────────────────────────────────────
        //
        // Reads `count` doubles from the start of any blittable struct and converts
        // them to float.  Works for Vec2D_d, Vec3D_d, Pnt2D_d, Pnt3D_d, rgba_d,
        // Mat3D_d etc. without depending on field names.

        private static float[] StructDoubles<T>(ref T val, int count) where T : struct
        {
            byte[] bytes = new byte[count * 8];
            GCHandle h = GCHandle.Alloc(val, GCHandleType.Pinned);
            System.Runtime.InteropServices.Marshal.Copy(h.AddrOfPinnedObject(), bytes, 0, bytes.Length);
            h.Free();
            float[] f = new float[count];
            for (int i = 0; i < count; i++)
                f[i] = (float)BitConverter.ToDouble(bytes, i * 8);
            return f;
        }

        // ════════════════════════════════════════════════════════════════════════
        // ERROR / DIAGNOSTIC
        // ════════════════════════════════════════════════════════════════════════

        public static int Error(string text)
        {
            int err = (int)Silk.GetError();
            if (err != 0)
                Console.Error.WriteLine($"[GLInterop] GL Error 0x{err:X} at: {text}");
            return err;
        }
        
        // ════════════════════════════════════════════════════════════════════════
        // DRAW / RENDER STATE
        // ════════════════════════════════════════════════════════════════════════

        public static void DrawBuffer(Gl.e_DrawBufferMode mode)
            => GLBridges.DrawBuffer(Silk, (DrawBufferMode)(int)mode);

        public static bool SelectBuffer(Gl.e_DrawBufferMode Buffer, bool read)
        {
            if (read) GLBridges.ReadBuffer(Silk, (ReadBufferMode)(int)Buffer);
            else      GLBridges.DrawBuffer(Silk, (DrawBufferMode)(int)Buffer);
            return true;
        }

        public static void DrawArrays(int Offset, int Length)
            => Silk.DrawArrays(PrimitiveType.Triangles, Offset, (uint)Length);

        public static void DrawArraysPoints(int Offset, int Length)
            => Silk.DrawArrays(PrimitiveType.Points, Offset, (uint)Length);

        public static void DrawArraysStrip(int Offset, int Length)
            => Silk.DrawArrays(PrimitiveType.TriangleStrip, Offset, (uint)Length);

        public static void DrawArraysLines(int Offset, int Length)
            => Silk.DrawArrays(PrimitiveType.Lines, Offset, (uint)Length);

        public static void DrawElements(int Offset, int Length)
            => GLBridges.DrawElements(Silk, PrimitiveType.Triangles, (uint)Length,
               DrawElementsType.UnsignedInt, (IntPtr)(Offset * sizeof(uint)));

        public static void DrawElementsStrip(int Offset, int Length)
            => GLBridges.DrawElements(Silk, PrimitiveType.TriangleStrip, (uint)Length,
               DrawElementsType.UnsignedInt, (IntPtr)(Offset * sizeof(uint)));

        public static void DrawElementsLines(int Offset, int Length)
            => GLBridges.DrawElements(Silk, PrimitiveType.Lines, (uint)Length,
               DrawElementsType.UnsignedInt, (IntPtr)(Offset * sizeof(uint)));

        public static void ClearVars(ref rgba_d color, float depth)
        {
            float[] f = StructDoubles(ref color, 4);
            Silk.ClearColor(f[0], f[1], f[2], f[3]);
            Silk.ClearDepth(depth);
            Silk.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        }

        public static void Viewport(int x, int y, int w, int h)
            => Silk.Viewport(x, y, (uint)w, (uint)h);

        public static void BeginSceen3()
        {
            var gl = Silk;
            gl.Enable(EnableCap.DepthTest);
            gl.DepthFunc(DepthFunction.Less);
            gl.Disable(EnableCap.CullFace);
            
            gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            Error("gl.BlendFunc");
            gl.Enable(EnableCap.Blend);
            Error("glEnable(GL_BLEND)");
            
            //gl.Enable(EnableCap.CullFace);
            
            //gl.Enable(EnableCap.CullFace);
            //gl.CullFace(TriangleFace.Back);
            //gl.FrontFace(FrontFaceDirection.Ccw);
        }

        public static void EndSceen() => Silk.Flush();

        public static void Flush()  => Silk.Flush();
        public static void Finish() => Silk.Finish();

        // ── Obsolete fixed-function scene ─────────────────────────────────────

        [Obsolete("Fixed-function lighting pipeline removed in GL 3.2 core. Use BeginSceen3() and shader uniforms.")]
        public static void BeginSceen(bool UseTexture) => BeginSceen3();

        [Obsolete("Fixed-function matrix stacks removed in GL 3.2 core. Use LoadMatrix() + shader uniforms.")]
        public static void ViewMatrix(ref Mat3D_d matrix) { }

        [Obsolete("Fixed-function matrix stacks removed in GL 3.2 core. Use LoadMatrix() + shader uniforms.")]
        public static void ProjMatrix(ref Mat3D_d matrix) { }

        [Obsolete("glRasterPos removed in GL 3.1 core.")]
        public static bool RasterPos(double x, double y, double z, double w) => false;

        [Obsolete("glWindowPos removed in GL 3.1 core.")]
        public static bool WindowPos(double x, double y, double z) => false;

        [Obsolete("Fixed-function orthographic projection removed from GL core. Build an ortho matrix instead.")]
        public static void Ortho(int width, int height) { }

        [Obsolete("glDrawPixels removed in GL 3.1 core. Render via a texture quad instead.")]
        public static bool DrawPixels(int width, int height, int format, int type, IntPtr data) => false;

        [Obsolete("Use GLRenderer or a texture quad.")]
        public static void DrawFramebuffer(IntPtr data, int width, int height) { }

        [Obsolete("Use VAO/VBO + DrawArrays().")]
        public static void DrawBufferLines(IntPtr Buffer, int Count, IntPtr Indexes) { }

        [Obsolete("Use VAO/VBO + DrawArrays().")]
        public static void DrawBufferTriangles(IntPtr Buffer, int Count, IntPtr Indexes) { }

        // ════════════════════════════════════════════════════════════════════════
        // CONTEXT MANAGEMENT (all obsolete — use CrystalWindow)
        // ════════════════════════════════════════════════════════════════════════

        [Obsolete("GLX context creation removed. Use CrystalWindow.GLInitVersioned().")]
        public static IntPtr CreateContext(ref IntPtr Display, ref IntPtr Window, bool Stereo, bool useV2)
            => IntPtr.Zero;

        [Obsolete("GTK event loop removed. Use CrystalWindow event callbacks.")]
        public static bool GLWindowMessageIteration(IntPtr _Ctx, IntPtr _Display, IntPtr _Window,
            VoidDelegate ExposeProc) => false;

        [Obsolete("Use CrystalWindow.GLMakeCurrent().")]
        public static void MakeContextCurrent(IntPtr _Display, IntPtr _Window, IntPtr Context) { }

        [Obsolete("Use CrystalWindow.GLPresent().")]
        public static void SwapBuffers(IntPtr _Display, IntPtr _Window) { }

        [Obsolete("Use CrystalWindow lifecycle management.")]
        public static void DestroyContext(IntPtr _Display, IntPtr Context) { }

        [Obsolete("Use CrystalWindow.")]
        public static void ResizeWindow(IntPtr _Display, IntPtr _Window, int width, int height) { }

        [Obsolete("Use CrystalWindow.")]
        public static void MoveWindow(IntPtr _Display, IntPtr _Window, int X, int Y) { }

        // ════════════════════════════════════════════════════════════════════════
        // 2-D TEXTURES
        // ════════════════════════════════════════════════════════════════════════

        public static uint CreateTexture(int Width, int Height)
            => CreateTexture2(Width, Height,
               (int)InternalFormat.Rgba8, (int)PixelFormat.Rgba, (int)PixelType.UnsignedByte);

        public static uint CreateTexture2(int Width, int Height, int internal_format, int format, int datatype)
        {
            var gl = Silk;
            int prev = GLHelper.GetInteger(gl, GetPName.TextureBinding2D);
            uint t = gl.GenTexture();
            gl.BindTexture(TextureTarget.Texture2D, t);
            GLBridges.TexImage2D(gl, TextureTarget.Texture2D, 0,
                (InternalFormat)internal_format, (uint)Width, (uint)Height, 0,
                (PixelFormat)format, (PixelType)datatype, IntPtr.Zero);
            gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            gl.BindTexture(TextureTarget.Texture2D, (uint)prev);
            return t;
        }

        public static void DestroyTexture(uint Texture) => Silk.DeleteTexture(Texture);

        public static void SelectTexture(uint Texture)
            => Silk.BindTexture(TextureTarget.Texture2D, Texture);

        public static void WrapMode(uint Texture, Gl.e_TextureWrapMode x, Gl.e_TextureWrapMode y)
        {
            var gl = Silk;
            int prev = GLHelper.GetInteger(gl, GetPName.TextureBinding2D);
            gl.BindTexture(TextureTarget.Texture2D, Texture);
            gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)x);
            gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)y);
            gl.BindTexture(TextureTarget.Texture2D, (uint)prev);
        }

        public static void SetPixels(uint Texture, int Width, int Height, IntPtr Mem)
            => SetPixels2(Texture, Width, Height,
               (int)InternalFormat.Rgba8, (int)PixelFormat.Rgba, (int)PixelType.UnsignedByte, Mem);

        public static void SetPixels2(uint Texture, int Width, int Height,
            int internal_format, int format, int data_type, IntPtr Mem)
        {
            var gl = Silk;
            int prev = GLHelper.GetInteger(gl, GetPName.TextureBinding2D);
            gl.BindTexture(TextureTarget.Texture2D, Texture);
            GLBridges.TexImage2D(gl, TextureTarget.Texture2D, 0,
                (InternalFormat)internal_format, (uint)Width, (uint)Height, 0,
                (PixelFormat)format, (PixelType)data_type, Mem);
            gl.BindTexture(TextureTarget.Texture2D, (uint)prev);
        }

        public static void SetPixels(uint Texture, int Width, int Height,
            int internal_format, int format, int data_type, Array Mem)
        {
            ValidateArray2D(Mem, Width, Height, format, data_type);
            GCHandle h = GCHandle.Alloc(Mem, GCHandleType.Pinned);
            try
            {
                SetPixels2(Texture, Width, Height, internal_format, format, data_type, h.AddrOfPinnedObject());
            }
            finally { h.Free(); }
        }

        public static void GetPixels(uint Texture, IntPtr Mem)
            => GetPixels2(Texture, (int)PixelFormat.Rgba, (int)PixelType.UnsignedByte, Mem);

        public static void GetPixels2(uint Texture, int format, int data_type, IntPtr Mem)
        {
            var gl = Silk;
            int prev = GLHelper.GetInteger(gl, GetPName.TextureBinding2D);
            gl.BindTexture(TextureTarget.Texture2D, Texture);
            gl.PixelStore(PixelStoreParameter.PackAlignment, 1);
            GLBridges.GetTexImage(gl, TextureTarget.Texture2D, 0, (PixelFormat)format, (PixelType)data_type, Mem);
            gl.BindTexture(TextureTarget.Texture2D, (uint)prev);
        }

        public static void GetPixels(uint Texture, int Width, int Height, int format, int data_type, Array Mem)
        {
            ValidateArray2D(Mem, Width, Height, format, data_type);
            GCHandle h = GCHandle.Alloc(Mem, GCHandleType.Pinned);
            try
            {
                GetPixels2(Texture, format, data_type, h.AddrOfPinnedObject());
            }
            finally { h.Free(); }
        }

        public static bool ReadPixels(int x, int y, int w, int h, int format, int type, IntPtr data)
        {
            try
            {
                GLBridges.ReadPixels(Silk, x, y, (uint)w, (uint)h, (PixelFormat)format, (PixelType)type, data);
                return true;
            }
            catch { return false; }
        }

        // ── Render to texture via FBO ─────────────────────────────────────────

        public static void BeginRenderToTexture(uint Texture, int w, int h)
        {
            var gl = Silk;
            _rttPrevFbo = GLHelper.GetInteger(gl, GetPName.DrawFramebufferBinding);
            _rttPrevVp  ??= new int[4];
            gl.GetInteger(GetPName.Viewport, _rttPrevVp);

            _rttFbo = gl.GenFramebuffer();
            gl.BindFramebuffer(FramebufferTarget.Framebuffer, _rttFbo);
            gl.FramebufferTexture2D(FramebufferTarget.Framebuffer,
                FramebufferAttachment.ColorAttachment0, TextureTarget.Texture2D, Texture, 0);

            _rttRbo = gl.GenRenderbuffer();
            gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, _rttRbo);
            gl.RenderbufferStorage(RenderbufferTarget.Renderbuffer, InternalFormat.Depth24Stencil8, (uint)w, (uint)h);
            gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer,
                FramebufferAttachment.DepthStencilAttachment, RenderbufferTarget.Renderbuffer, _rttRbo);

            gl.Viewport(0, 0, (uint)w, (uint)h);
        }

        public static void EndRenderToTexture()
        {
            var gl = Silk;
            gl.BindFramebuffer(FramebufferTarget.Framebuffer, (uint)_rttPrevFbo);
            if (_rttPrevVp != null)
                gl.Viewport(_rttPrevVp[0], _rttPrevVp[1], (uint)_rttPrevVp[2], (uint)_rttPrevVp[3]);
            gl.DeleteFramebuffer(_rttFbo);
            gl.DeleteRenderbuffer(_rttRbo);
            _rttFbo = _rttRbo = 0;
        }

        // ════════════════════════════════════════════════════════════════════════
        // 3-D TEXTURES
        // ════════════════════════════════════════════════════════════════════════

        public static uint CreateTexture3D(int Width, int Height, int Depth)
            => CreateTexture23D(Width, Height, Depth,
               (int)InternalFormat.Rgba8, (int)PixelFormat.Rgba, (int)PixelType.UnsignedByte);

        public static uint CreateTexture23D(int Width, int Height, int Depth, int internal_format, int format, int type)
        {
            var gl = Silk;
            uint t = gl.GenTexture();
            gl.BindTexture(TextureTarget.Texture3D, t);
            gl.TexImage3D<byte>(TextureTarget.Texture3D, 0, (InternalFormat)internal_format,
                (uint)Width, (uint)Height, (uint)Depth, 0,
                (PixelFormat)format, (PixelType)type, ReadOnlySpan<byte>.Empty);
            gl.TexParameter(TextureTarget.Texture3D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
            gl.TexParameter(TextureTarget.Texture3D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
            return t;
        }

        public static void DestroyTexture3D(uint TEXTURE) => Silk.DeleteTexture(TEXTURE);

        public static void SelectTexture3D(uint TEXTURE)
            => Silk.BindTexture(TextureTarget.Texture3D, TEXTURE);

        public static void EnableTexture3D() { /* no-op in core profile */ }

        public static void WrapMode3D(uint Texture,
            Gl.e_TextureWrapMode xMode, Gl.e_TextureWrapMode yMode, Gl.e_TextureWrapMode zMode)
        {
            var gl = Silk;
            gl.BindTexture(TextureTarget.Texture3D, Texture);
            gl.TexParameter(TextureTarget.Texture3D, TextureParameterName.TextureWrapS, (int)xMode);
            gl.TexParameter(TextureTarget.Texture3D, TextureParameterName.TextureWrapT, (int)yMode);
            gl.TexParameter(TextureTarget.Texture3D, TextureParameterName.TextureWrapR, (int)zMode);
        }

        public static void SetPixels3D(uint TEXTURE, int Width, int Height, int Depth, IntPtr Mem)
            => SetPixels23D(TEXTURE, Width, Height, Depth,
               (int)InternalFormat.Rgba8, (int)PixelFormat.Rgba, (int)PixelType.UnsignedByte, Mem);

        public static void SetPixels3D(uint TEXTURE, int Width, int Height, int Depth,
            int internal_format, int format, int type, Array Mem)
        {
            ValidateArray3D(Mem, Width, Height, Depth, format, type);
            GCHandle h = GCHandle.Alloc(Mem, GCHandleType.Pinned);
            try
            {
                SetPixels23D(TEXTURE, Width, Height, Depth, internal_format, format, type, h.AddrOfPinnedObject());
            }
            finally { h.Free(); }
        }

        public static void SetPixels23D(uint TEXTURE, int Width, int Height, int Depth,
            int internal_format, int format, int type, IntPtr Mem)
        {
            var gl = Silk;
            gl.BindTexture(TextureTarget.Texture3D, TEXTURE);
            GLBridges.TexImage3D(gl, TextureTarget.Texture3D, 0, (InternalFormat)internal_format,
                (uint)Width, (uint)Height, (uint)Depth, 0,
                (PixelFormat)format, (PixelType)type, Mem);
        }

        public static void GetPixels3D(uint TEXTURE, IntPtr Mem)
        {
            var gl = Silk;
            gl.BindTexture(TextureTarget.Texture3D, TEXTURE);
            GLBridges.GetTexImage(gl, TextureTarget.Texture3D, 0, PixelFormat.Rgba, PixelType.UnsignedByte, Mem);
        }

        public static void GetPixels3D(uint TEXTURE, int Width, int Height, int Depth, int format, int type, Array Mem)
        {
            ValidateArray3D(Mem, Width, Height, Depth, format, type);
            GCHandle h = GCHandle.Alloc(Mem, GCHandleType.Pinned);
            try
            {
                GetPixels23D(TEXTURE, format, type, h.AddrOfPinnedObject());
            }
            finally { h.Free(); }
        }

        public static void GetPixels23D(uint TEXTURE, int format, int type, IntPtr Mem)
        {
            var gl = Silk;
            gl.BindTexture(TextureTarget.Texture3D, TEXTURE);
            GLBridges.GetTexImage(gl, TextureTarget.Texture3D, 0, (PixelFormat)format, (PixelType)type, Mem);
        }

        private static int GetPixelSize(int format, int type)
        {
            int components = (PixelFormat)format switch
            {
                PixelFormat.Red => 1,
                PixelFormat.RG => 2,
                PixelFormat.Rgb => 3,
                PixelFormat.Bgr => 3,
                PixelFormat.Rgba => 4,
                PixelFormat.Bgra => 4,
                _ => 0
            };
            int componentSize = (PixelType)type switch
            {
                PixelType.UnsignedByte => 1,
                PixelType.Byte => 1,
                PixelType.UnsignedShort => 2,
                PixelType.Short => 2,
                PixelType.UnsignedInt => 4,
                PixelType.Int => 4,
                PixelType.Float => 4,
                _ => 0
            };
            return components * componentSize;
        }

        private static void ValidateArray2D(Array array, int w, int h, int format, int type)
        {
            int pixelSize = GetPixelSize(format, type);
            Type elementType = array.GetType().GetElementType() ?? typeof(byte);
            int elementSize = elementType.IsEnum ? Marshal.SizeOf(Enum.GetUnderlyingType(elementType)) : Marshal.SizeOf(elementType);

            if (array.Rank == 2)
            {
                if (array.GetLength(0) < h || array.GetLength(1) < w)
                    throw new ArgumentException($"Array dimensions {array.GetLength(0)}x{array.GetLength(1)} " +
                                               $"are too small for texture {h}x{w}");

                if (pixelSize > 0 && elementSize != pixelSize)
                {
                    throw new ArgumentException($"Array element size {elementSize} does not match expected pixel size {pixelSize} " +
                                               $"for format {(PixelFormat)format} and type {(PixelType)type}");
                }
            }
            else if (array.Rank == 1)
            {
                long totalBytesNeeded = (long)w * h * pixelSize;
                long totalBytesProvided = (long)array.Length * elementSize;
                if (totalBytesProvided < totalBytesNeeded)
                    throw new ArgumentException($"Array total size {totalBytesProvided} bytes is too small for texture {w}x{h} " +
                                               $"({totalBytesNeeded} bytes needed)");
            }
            else
            {
                throw new ArgumentException($"Expected 1D or 2D array, got rank {array.Rank}");
            }
        }

        private static void ValidateArray3D(Array array, int w, int h, int d, int format, int type)
        {
            int pixelSize = GetPixelSize(format, type);
            Type elementType = array.GetType().GetElementType() ?? typeof(byte);
            int elementSize = elementType.IsEnum ? Marshal.SizeOf(Enum.GetUnderlyingType(elementType)) : Marshal.SizeOf(elementType);

            if (array.Rank == 3)
            {
                if (array.GetLength(0) < d || array.GetLength(1) < h || array.GetLength(2) < w)
                    throw new ArgumentException($"Array dimensions {array.GetLength(0)}x{array.GetLength(1)}x{array.GetLength(2)} " +
                                               $"are too small for texture {d}x{h}x{w}");

                if (pixelSize > 0 && elementSize != pixelSize)
                {
                    throw new ArgumentException($"Array element size {elementSize} does not match expected pixel size {pixelSize} " +
                                               $"for format {(PixelFormat)format} and type {(PixelType)type}");
                }
            }
            else if (array.Rank == 1)
            {
                long totalBytesNeeded = (long)w * h * d * pixelSize;
                long totalBytesProvided = (long)array.Length * elementSize;
                if (totalBytesProvided < totalBytesNeeded)
                    throw new ArgumentException($"Array total size {totalBytesProvided} bytes is too small for texture {w}x{h}x{d} " +
                                               $"({totalBytesNeeded} bytes needed)");
            }
            else
            {
                throw new ArgumentException($"Expected 1D or 3D array, got rank {array.Rank}");
            }
        }

        // ════════════════════════════════════════════════════════════════════════
        // BUFFERS / VAO
        // ════════════════════════════════════════════════════════════════════════

        public static uint GenBuffer() => Silk.GenBuffer();

        public static void BufferData(uint Buffer, IntPtr Data, int Length)
        {
            var gl = Silk;
            gl.BindBuffer(BufferTargetARB.ArrayBuffer, Buffer);
            GLBridges.BufferData(gl, BufferTargetARB.ArrayBuffer, (UIntPtr)Length, Data, BufferUsageARB.DynamicDraw);
        }

        public static void BufferIndexData(uint Buffer, int[] Data, int Length)
        {
            var gl = Silk;
            gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, Buffer);
            GCHandle h = GCHandle.Alloc(Data, GCHandleType.Pinned);
            try
            {
                GLBridges.BufferData(gl, BufferTargetARB.ElementArrayBuffer,
                    (UIntPtr)(Length * sizeof(int)), h.AddrOfPinnedObject(), BufferUsageARB.StaticDraw);
            }
            finally { h.Free(); }
        }

        public static void NamedBufferData(uint Buffer, IntPtr Data, int Length)
        {
            // Use bind-and-upload; DSA NamedBufferData requires GL 4.5 which may not be present.
            var gl = Silk;
            int prev = GLHelper.GetInteger(gl, GetPName.ArrayBufferBinding);
            gl.BindBuffer(BufferTargetARB.ArrayBuffer, Buffer);
            GLBridges.BufferData(gl, BufferTargetARB.ArrayBuffer, (UIntPtr)Length, Data, BufferUsageARB.DynamicDraw);
            gl.BindBuffer(BufferTargetARB.ArrayBuffer, (uint)prev);
        }

        public static void DestroyBuffer(uint Buffer) => Silk.DeleteBuffer(Buffer);

        public static void EnableVertexAttribArray(uint Buffer, int Index)
        {
            // The original GLStub bound the VBO then enabled the attribute in the current VAO.
            Silk.BindBuffer(BufferTargetARB.ArrayBuffer, Buffer);
            Silk.EnableVertexAttribArray((uint)Index);
        }

        public static void BindBuffer(uint Buffer)
            => Silk.BindBuffer(BufferTargetARB.ArrayBuffer, Buffer);

        public static void BindIndexBuffer(uint Buffer)
            => Silk.BindBuffer(BufferTargetARB.ElementArrayBuffer, Buffer);

        public static uint GenVAO()          => Silk.GenVertexArray();
        public static void DeleteVAO(uint Array) => Silk.DeleteVertexArray(Array);
        public static void BindVertexArray(uint Array) => Silk.BindVertexArray(Array);

        public static void VertexAttribPointer(uint index, int size, int type, bool normalized, int stride, IntPtr Offset)
            => GLBridges.VertexAttribPointer(Silk, index, size, (GLEnum)type, normalized, (uint)stride, Offset);

        public static void EnableTexture2D() { /* no-op in core profile */ }

        // ════════════════════════════════════════════════════════════════════════
        // SHADERS / PROGRAMS
        // ════════════════════════════════════════════════════════════════════════

        public static uint Shader(string Source, bool isVertex)
        {
            var gl = Silk;
            var stype = isVertex ? ShaderType.VertexShader : ShaderType.FragmentShader;
            uint s = gl.CreateShader(stype);
            gl.ShaderSource(s, Source);
            gl.CompileShader(s);
            gl.GetShader(s, ShaderParameterName.CompileStatus, out int status);
            if (status == 0)
            {
                _lastError = gl.GetShaderInfoLog(s);
                gl.DeleteShader(s);
                return 0;
            }
            return s;
        }

        public static void DeleteShader(uint s) => Silk.DeleteShader(s);

        public static uint Program(uint Fragment, uint Vertex)
        {
            var gl = Silk;
            uint p = gl.CreateProgram();
            gl.AttachShader(p, Fragment);
            gl.AttachShader(p, Vertex);
            gl.LinkProgram(p);
            gl.GetProgram(p, ProgramPropertyARB.LinkStatus, out int status);
            if (status == 0)
            {
                _lastError = gl.GetProgramInfoLog(p);
                gl.DeleteProgram(p);
                return 0;
            }
            return p;
        }

        public static void UseProgram(uint p) => Silk.UseProgram(p);
        public static void DeleteProgram(uint p) => Silk.DeleteProgram(p);

        public static int UniformLocation(uint Program, string Parameter)
            => Silk.GetUniformLocation(Program, Parameter);

        public static int AttributeLocation(uint Program, string Parameter)
            => (int)Silk.GetAttribLocation(Program, Parameter);

        // ════════════════════════════════════════════════════════════════════════
        // UNIFORMS
        // ════════════════════════════════════════════════════════════════════════

        public static void LoadMatrix(uint Program, string Name, ref Mat3D_d Matrix)
        {
            int loc = Silk.GetUniformLocation(Program, Name);
            if (loc < 0) return;
            float[] f = StructDoubles(ref Matrix, 16);
            Silk.UniformMatrix4(loc, 1, false, new ReadOnlySpan<float>(f));
        }

        // UniformVertex3 — Vec2D_d is a homogeneous 2-D vector (x, y, w → 3 doubles)
        public static void UniformVertex3(uint Program, string Parameter, ref Vec2D_d val)
        {
            int loc = Silk.GetUniformLocation(Program, Parameter);
            float[] f = StructDoubles(ref val, 3);
            Silk.Uniform3(loc, f[0], f[1], f[2]);
        }

        // UniformVertex4 — Vec3D_d is a homogeneous 3-D vector (x, y, z, w → 4 doubles)
        public static void UniformVertex4(uint Program, string Parameter, ref Vec3D_d val)
        {
            int loc = Silk.GetUniformLocation(Program, Parameter);
            float[] f = StructDoubles(ref val, 4);
            Silk.Uniform4(loc, f[0], f[1], f[2], f[3]);
        }

        // UniformVertex2 — Pnt2D_d is a 2-D point (x, y → 2 doubles)
        public static void UniformVertex2(uint Program, string Parameter, ref Pnt2D_d val)
        {
            int loc = Silk.GetUniformLocation(Program, Parameter);
            float[] f = StructDoubles(ref val, 2);
            Silk.Uniform2(loc, f[0], f[1]);
        }

        // UniformVertex3 — Pnt3D_d is a 3-D point (x, y, z → 3 doubles)
        public static void UniformVertex3(uint Program, string Parameter, ref Pnt3D_d val)
        {
            int loc = Silk.GetUniformLocation(Program, Parameter);
            float[] f = StructDoubles(ref val, 3);
            Silk.Uniform3(loc, f[0], f[1], f[2]);
        }

        // UniformColor4 — rgba_d is 4 doubles (r, g, b, a)
        public static void UniformColor4(uint Program, string Parameter, ref rgba_d val)
        {
            int loc = Silk.GetUniformLocation(Program, Parameter);
            float[] f = StructDoubles(ref val, 4);
            Silk.Uniform4(loc, f[0], f[1], f[2], f[3]);
        }

        public static void Uniformi(uint Program, string Parameter, int val)
            => Silk.Uniform1(Silk.GetUniformLocation(Program, Parameter), val);

        public static void Uniformf(uint Program, string Parameter, float val)
            => Silk.Uniform1(Silk.GetUniformLocation(Program, Parameter), val);

        // ════════════════════════════════════════════════════════════════════════
        // SAMPLERS
        // ════════════════════════════════════════════════════════════════════════

        public static uint GenSampler() => Silk.GenSampler();

        public static void SamplerSetFiltering(uint uiSampler, Gl.e_TextureMagFilter Mag, Gl.e_TextureMinFilter Min)
        {
            var gl = Silk;
            gl.SamplerParameter(uiSampler, SamplerParameterI.TextureMagFilter, (int)Mag);
            gl.SamplerParameter(uiSampler, SamplerParameterI.TextureMinFilter, (int)Min);
        }

        public static void BindTexture(uint Texture, uint uiSampler)
        {
            int unit = GetOrAssignUnit(uiSampler);
            var gl = Silk;
            gl.ActiveTexture(TextureUnit.Texture0 + unit);
            gl.BindTexture(TextureTarget.Texture2D, Texture);
            gl.BindSampler((uint)unit, uiSampler);
        }

        public static void BindTexture3D(uint Texture, uint uiSampler)
        {
            int unit = GetOrAssignUnit(uiSampler);
            var gl = Silk;
            gl.ActiveTexture(TextureUnit.Texture0 + unit);
            gl.BindTexture(TextureTarget.Texture3D, Texture);
            gl.BindSampler((uint)unit, uiSampler);
        }

        public static void DeleteSampler(uint uiSampler)
        {
            SamplerUnits.Remove(uiSampler);
            Silk.DeleteSampler(uiSampler);
        }

        public static void SamplerUniform(uint uiSampler, uint Program, string Variable)
        {
            int unit = GetOrAssignUnit(uiSampler);
            int loc  = Silk.GetUniformLocation(Program, Variable);
            Silk.Uniform1(loc, unit);
        }
    }
}
