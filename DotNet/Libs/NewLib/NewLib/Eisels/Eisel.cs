// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

using System.Reflection;
using System.Runtime.InteropServices;
using Lightning.V1;

namespace NewLib
{
    /// <summary>
    /// Represents a generic image buffer (an 'Eisel') that wraps a multi-dimensional array of pixels.
    /// Provides mechanism for memory pinning and direct access to pixel data through leases.
    /// </summary>
    public class Eisel
    {
        /// <summary>
        /// Gets the height of the image in pixels.
        /// </summary>
        public int Height;

        /// <summary>
        /// Gets the width of the image in pixels.
        /// </summary>
        public int Width;
        
        /// <summary>
        /// Gets the PixData format string for the pixels in this eisel (e.g., "rgba:int8").
        /// </summary>
        public string PixelFormat {get;}

        /// <summary>
        /// Gets the .NET Type of the pixels stored in the eisel.
        /// </summary>
        public Type PixelType {get;}
        
        /// <summary>
        /// Gets or sets the underlying multi-dimensional array of pixels.
        /// </summary>
        public Array Memory {get; set; }

        /// <summary>
        /// Generic user-definable tag.
        /// </summary>
        public object? UserTag1;

        /// <summary>
        /// Generic user-definable tag.
        /// </summary>
        public object? UserTag2;

        /// <summary>
        /// Generic user-definable tag.
        /// </summary>
        public object? UserTag3;
        
        protected long _lockcount = 0;

        /// <summary>
        /// Gets the current number of active locks on the pixel memory.
        /// </summary>
        public long LockCount => _lockcount;
        protected GCHandle memory_bits = default;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Eisel"/> class with specified dimensions and pixel type.
        /// </summary>
        /// <param name="width">The width of the eisel.</param>
        /// <param name="height">The height of the eisel.</param>
        /// <param name="pixels">The type of the pixels (must be a valid NewLib pixel struct).</param>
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
        
        /// <summary>
        /// Increments the lock count and pins the underlying memory if it's the first lock.
        /// </summary>
        protected void Lock()
        {
            if (Interlocked.Increment(ref _lockcount) == 1)
            {
                memory_bits = GCHandle.Alloc(Memory, GCHandleType.Pinned);
            }
        }
        
        /// <summary>
        /// Decrements the lock count and unpins the underlying memory if it's the last unlock.
        /// </summary>
        protected void Unlock()
        {
            if (Interlocked.Decrement(ref _lockcount) == 0)
            {
                memory_bits.Free();
            }
        }
        
        /// <summary>
        /// Creates a <see cref="BitLease"/> that provides direct access to the pinned pixel data.
        /// The memory remains pinned until the lease is disposed.
        /// </summary>
        /// <returns>A new <see cref="BitLease"/> instance.</returns>
        public BitLease PixelLease()
        {
            Lock();
            return new BitLease(memory_bits.AddrOfPinnedObject(), (lease => Unlock()));
        }
        
        /// <summary>
        /// Factory method to create an Eisel of a specific type.
        /// </summary>
        /// <param name="width">The width of the eisel.</param>
        /// <param name="height">The height of the eisel.</param>
        /// <param name="eiselOrPixelType">The type of Eisel to create or the type of pixels it should contain.</param>
        /// <returns>A new instance of <see cref="Eisel"/> or a derived type.</returns>
        /// <exception cref="ArgumentException">Thrown if the type is invalid or lacks a suitable constructor.</exception>
        public static Eisel CreateEisel(int width, int height, Type eiselOrPixelType)
        {
            if (Pixels_NewLib.PixelTypeMap.TryGetValue(eiselOrPixelType, out var pixelType)) eiselOrPixelType = pixelType;

            if (!typeof(Eisel).IsAssignableFrom(eiselOrPixelType))
            {
                if (Pixels_NewLib.pixNames.Contains(eiselOrPixelType.Name)) return new Eisel(width, height, eiselOrPixelType);    
                
                throw new ArgumentException(
                    $"Type {eiselOrPixelType.Name} does not inherit from _Eisel and is not a PixType",
                    nameof(eiselOrPixelType));
            }

            var constructor = eiselOrPixelType.GetConstructor(
                BindingFlags.Public | BindingFlags.Instance,
                null,
                new[] { typeof(int), typeof(int) },
                null);
            
            if (constructor != null) return (Eisel)constructor.Invoke(new object[] { width, height });
            
            throw new ArgumentException(
                $"Type {eiselOrPixelType.Name} is not a valid pixel type",
                nameof(eiselOrPixelType));
        }
    }
}