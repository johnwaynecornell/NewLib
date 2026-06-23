// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using NewLib;

namespace GLInterop
{
	public class Sampler : IDisposable
	{
		public uint Handle;

		public Sampler ()
		{
			Handle = GL.GenSampler ();
		}

		public virtual void Dispose()
		{
			GL.DeleteSampler (Handle);
		}

		public void Bind(Texture T)
		{
			T.Select();
			GL.BindTexture (T.Handle, Handle);
		}

		public void Bind(Texture3D T)
		{
			T.Select();
			GL.BindTexture3D (T.Handle, Handle);
		}
		public void SamplerSetFiltering(Gl.e_TextureMagFilter Mag, Gl.e_TextureMinFilter Min)
		{
			GL.SamplerSetFiltering (Handle, Mag, Min);
		}
		public void SamplerUniform(Program program, String Variable)
		{
			GL.SamplerUniform (Handle, program.Handle, Variable);
		}
	}
}

