// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace GLInterop
{
	public class VAO
	{
		public uint Handle;

		public VAO ()
		{
			Handle = GL.GenVAO ();
		}

		public void Bind()
		{
			GL.BindVertexArray (Handle);
		}

		public virtual void Dispose()
		{
			GL.DeleteVAO (Handle);
		}
	}
}

