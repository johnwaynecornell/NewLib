// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

using System.Reflection;
using System.Runtime.InteropServices;
using Lightning.V1;

namespace NewLib
{
    public abstract class _Eisel
    {
        public int Height;
        public int Width;
        
        public abstract string PixelFormat {get;}
        public abstract Type PixelType {get;}
        
        public abstract Array Memory {get;}

        public object UserTag1;
        public object UserTag2;
        public object UserTag3;
        
        protected long _lockcount = 0;
        public long LockCount => _lockcount;
        protected GCHandle memory_bits = default;
        
        protected void Lock()
        {
            if (Interlocked.Increment(ref _lockcount) == 1)
            {
                memory_bits = GCHandle.Alloc(Memory, GCHandleType.Pinned);
            }
        }
        
        protected void Unlock()
        {
            if (Interlocked.Decrement(ref _lockcount) == 0)
            {
                memory_bits.Free();
            }
        }
        
        public BitLease PixelLease()
        {
            Lock();
            return new BitLease(memory_bits.AddrOfPinnedObject(), (lease => Unlock()));
        }
        
        public static _Eisel CreateEisel(Type eiselType, int width, int height)
        {
            if (!typeof(_Eisel).IsAssignableFrom(eiselType))
                throw new ArgumentException(
                    $"Type {eiselType.Name} does not inherit from _Eisel",
                    nameof(eiselType));

            var constructor = eiselType.GetConstructor(
                BindingFlags.Public | BindingFlags.Instance,
                null,
                new[] { typeof(int), typeof(int) },
                null);

            if (constructor == null)
                throw new ArgumentException(
                    $"Type {eiselType.Name} does not have a public (int, int) constructor",
                    nameof(eiselType));

            return (_Eisel)constructor.Invoke(new object[] { width, height });
        }
    }
}