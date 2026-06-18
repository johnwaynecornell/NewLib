// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Threading;

namespace Lightning
{
    public abstract class Random_Generator
    {
        public class SeedSource
        {
            public static DateTime ZeroTime;
            public static int counter;

            public static uint[] begin;

            static SeedSource()
            {
                ZeroTime = DateTime.FromBinary(0);
                counter = 0;

                begin = new uint[256];
                
                DateTime Now = DateTime.Now;

                TimeSpan S = (Now - DateTime.FromBinary(0));

                double q = S.TotalSeconds * S.TotalMilliseconds;

                ulong t = (ulong)BitConverter.DoubleToInt64Bits(q);

                uint seed = ((uint)(t >> 32)) ^ ((uint)t);

                Random_MT19937 r = new Random_MT19937(seed);

                for (int i = 0; i < begin.Length; i++)
                {
                    begin[i] = r.GetUint();
                }
            }
            public static uint GetSeed()
            {
                DateTime Now = DateTime.Now;

                TimeSpan S = (Now - DateTime.FromBinary(0));

                double q = S.TotalSeconds * S.TotalMilliseconds;

                ulong t = (ulong)BitConverter.DoubleToInt64Bits(q);

                uint seed = ((uint)(t >> 32)) ^ ((uint)t);

                seed ^= begin[Interlocked.Increment(ref counter) % begin.Length];

                return seed;
            }
        }

        public Random_Generator()
        {
            SetSeed(SeedSource.GetSeed());
        }
        public Random_Generator(uint seed)
        {
            SetSeed(seed);
        }

        public virtual void SetSeed(uint seed)
        {
            ByesRemain = 0;
        }
        public abstract uint GetUint();
        
        private uint ByteRegister;
        private int ByesRemain;
        
        public virtual Byte GetByte()
        {
            if (ByesRemain == 0)
            {
                ByteRegister = GetUint();
                ByesRemain = 4;
            }

            ByesRemain--;
            Byte R = (Byte)(ByteRegister & 0xFF);
            ByteRegister >>= 8;

            return R;
        }
    }
}