// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

using System.Reflection;
using System.Runtime.InteropServices;
using Lightning.V1;

namespace NewLib
{
    public class Eisel
    {
        public int Height;
        public int Width;
        
        public string PixelFormat {get;}
        public Type PixelType {get;}
        
        public Array Memory {get; set; }

        public object? UserTag1;
        public object? UserTag2;
        public object? UserTag3;
        
        protected long _lockcount = 0;
        public long LockCount => _lockcount;
        protected GCHandle memory_bits = default;
        
        public Eisel(int width, int height, Type pixels)
        {
            Type arrayType = pixels.MakeArrayType(2);
            Memory = (Array) arrayType.GetConstructor(new Type[] {typeof(int), typeof(int)})
                .Invoke(new object[] {height, width});

            this.PixelType = pixels;
            this.PixelFormat = Pixels_NewLib.pixFormatOf(pixels);
            
            this.Width = width;
            this.Height = height;
        }
        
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
        
        public static Eisel CreateEisel(int width, int height, Type eiselOrPixelType)
        {
            if (Pixels_NewLib.PixelTypeMap.TryGetValue(eiselOrPixelType, out var pixelType)) eiselOrPixelType = pixelType;
            
            if (!typeof(Eisel).IsAssignableFrom(eiselOrPixelType))
                throw new ArgumentException(
                    $"Type {eiselOrPixelType.Name} does not inherit from _Eisel",
                    nameof(eiselOrPixelType));

            var constructor = eiselOrPixelType.GetConstructor(
                BindingFlags.Public | BindingFlags.Instance,
                null,
                new[] { typeof(int), typeof(int) },
                null);
            
            if (constructor != null) return (Eisel)constructor.Invoke(new object[] { width, height });
            
            if (Pixels_NewLib.pixNames.Contains(eiselOrPixelType.Name)) return new Eisel(width, height, eiselOrPixelType);
            
            throw new ArgumentException(
                $"Type {eiselOrPixelType.Name} is not a valid pixel type",
                nameof(eiselOrPixelType));
        }
    }
}