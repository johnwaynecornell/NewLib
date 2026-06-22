// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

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

        public static Dictionary<Type, Type> PixelTypeMap = new()
        {
            { typeof(rgba_b), typeof(BEisel) },
            { typeof(rgba_f), typeof(FEisel) },
            { typeof(rgba_s), typeof(SEisel) },
            { typeof(rgba_d), typeof(DEisel) },
        };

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
    }
}