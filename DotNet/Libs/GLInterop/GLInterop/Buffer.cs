// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Runtime.InteropServices;

namespace GLInterop
{
	public class Buffer : IDisposable
	{
		public uint Handle;
		public GCHandle? gc;

		public Buffer ()
		{
			if (gc != null)
				gc.Value.Free ();
			
			Handle = GLInterop.GL.GenBuffer ();
		}

		public virtual void Dispose()
		{
			GLInterop.GL.DestroyBuffer (Handle);
		}

		public void Data(Object O, int Length)
		{
			//if (gc != null)

			gc = GCHandle.Alloc (O, GCHandleType.Pinned);
			IntPtr p = gc.Value.AddrOfPinnedObject ();

			GL.BufferData(Handle, p, Length);
			gc.Value.Free ();
		}

		public void EnableAttrib(int Attribute)
		{
			GLInterop.GL.EnableVertexAttribArray (Handle, Attribute);
		}

		public void Bind()
		{
			GLInterop.GL.BindBuffer (Handle);
		}


	}
}

