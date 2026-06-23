// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using CrystalOpenGL;
using Lightning;
using NewLib;

namespace GLInterop
{
    public class Texture3D : IDisposable
	{
		public uint Handle;
		public int Width;
		public int Height;
		public int Depth;
		//public Window w;

		public Type PixelType;
		
		public Texture3D (int Width, int Height, int Depth)
		{
			this.Width = Width;
			this.Height = Height;
			this.Depth = Depth;

			PixelType = typeof(rgba_b);

			Handle = GL.CreateTexture3D (Width, Height, Depth);

			internal_format = (int)Silk.NET.OpenGL.InternalFormat.Rgba8;
			format          = (int)Silk.NET.OpenGL.PixelFormat.Rgba;
			data_type       = (int)Silk.NET.OpenGL.PixelType.UnsignedByte;

			Select ();

			Sampler = new Sampler ();
			Sampler.Bind (this);

			Sampler.SamplerSetFiltering (Gl.e_TextureMagFilter.LINEAR, Gl.e_TextureMinFilter.LINEAR);

		}

		public int internal_format;
		public int format;
		public int data_type;

		public Texture3D (int Width, int Height, int Depth, Type PixelType)
		{
			this.Width = Width;
			this.Height = Height;
			this.Depth = Depth;

			this.PixelType = PixelType;
			
			if (GLPixFormatMap.TryGetUploadFormat(NewLib.Pixels.pixFormatOf(PixelType), out var ifmt, out var fmt, out var dt))
			{
				internal_format = (int)ifmt;
				format          = (int)fmt;
				data_type       = (int)dt;
			}
			
			Handle = GL.CreateTexture23D (Width, Height, Depth, internal_format, format, data_type);
			Select ();

			Sampler = new Sampler ();
			Sampler.Bind (this);

			Sampler.SamplerSetFiltering (Gl.e_TextureMagFilter.LINEAR, Gl.e_TextureMinFilter.LINEAR);
		}
		
		
		public Sampler Sampler;

		public enum e_WrapMode
		{
			GL_CLAMP_TO_EDGE			= 0x812F,
		}

		public void WrapMode(Gl.e_TextureWrapMode x, Gl.e_TextureWrapMode y, Gl.e_TextureWrapMode z)
		{
			GL.WrapMode3D(Handle, x, y, z);
		}
		
		~Texture3D ()
		{
		}


		public virtual void Dispose ()
		{
			Sampler.Dispose ();
			GL.DestroyTexture (Handle);

		}


		/*
			public void GetPixels(BitmapEisel eisel)
			{
				rgba_b[,] t = new rgba_b[Height, Width];

				GetPixels (ref t);

				eisel.Lock ();

				for (int y=0; y<eisel.Height; y++) {
					for (int x=0; x<eisel.Width; x++) {
						int xx = x * Width / eisel.Width;
						int yy = (eisel.Height-1-y) * Height / eisel.Height;

						byte R = t [yy, xx].alpha;
						byte G = t[yy, xx].red;
						byte B = t[yy, xx].green;
						byte A = t[yy, xx].blue;

						//G = 0; B = 0;

						eisel.Memory [y, x] = new Rgba (R, G, B, A);
					}
				}

				eisel.Unlock ();

			}

			public void SetPixels(BitmapEisel eisel)
			{
				rgba_b[,] t = new rgba_b[Height, Width];

				eisel.Lock ();

				for (int y=0; y<Height; y++) {
					for (int x=0; x<Width; x++) {
						int xx = x * eisel.Width / Width;
						int yy = (Height-1-y) * eisel.Height / Height;

						byte R = eisel.Memory [yy, xx].R;
						byte G = eisel.Memory [yy, xx].G;
						byte B = eisel.Memory [yy, xx].B;
						byte A = eisel.Memory [yy, xx].A;


						//B = G = R = A = 0;

						//G = 0; B = 0;

						t [y, x] = new rgba_b (G, B, A, R);
					}
				}

				eisel.Unlock ();

				SetPixels (t);


			}
			*/
		public void GetPixels(Array data)
			=> GL.GetPixels3D(Handle, Width, Height, Depth, format, data_type, data);

		public void SetPixels(Array data)
			=> GL.SetPixels3D(Handle, Width, Height, Depth, internal_format, format, data_type, data);

		public void SetPixels(IntPtr buffer)
		{
			Select();
			GL.SetPixels23D(Handle, Width, Height, Depth, internal_format, format, data_type, buffer);
		}

		public void GetPixels(IntPtr buffer)
		{
			Select();
			GL.GetPixels23D(Handle, format, data_type, buffer);
		}

		public T[,,] ToArray<T>()
		{
			T[,,] data = new T[Depth, Height, Width];
			GetPixels(data);
			return data;
		}

		public Array ToArray()
		{
			Array data = Array.CreateInstance(PixelType, Depth, Height, Width);
			GetPixels(data);
			return data;
		}

		public void Select ()
		{
			//if (Handle > GL.Texture0 ()) {
			//}
			GL.SelectTexture3D (Handle);
				
		}
	}
}