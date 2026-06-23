// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Runtime.InteropServices;

namespace GLInterop
{
    public class IndexBuffer : IDisposable
    {
        public uint Handle;
        //public GCHandle? gc;

        public IndexBuffer ()
        {
          //  if (gc != null)
            //    gc.Value.Free ();
			
            Handle = GLInterop.GL.GenBuffer ();
        }

        public virtual void Dispose()
        {
            GLInterop.GL.DestroyBuffer (Handle);
        }

        public void Data(int[] data)
        {
            //if (gc != null)
            //    gc.Value.Free ();

            //gc = GCHandle.Alloc (O, GCHandleType.Pinned);
            //IntPtr p = gc.Value.AddrOfPinnedObject ();

            GL.BufferIndexData(Handle, data, data.Length*4);
        }
        
        public void Bind()
        {
            GLInterop.GL.BindIndexBuffer (Handle);
        }
    }
}