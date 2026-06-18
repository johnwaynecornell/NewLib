// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using Lightning;

namespace TestRandom_MT19937
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            ulong t;
            uint seed;

            const int count = 16;

            uint[] seeds = new uint[count];
            
            for (int i = 0; i < seeds.Length; i++)
            {
                DateTime Now = DateTime.Now;

                TimeSpan S = (Now - DateTime.FromBinary(0));

                double q = S.TotalSeconds * S.TotalMilliseconds;
                
                t = (ulong)BitConverter.DoubleToInt64Bits(q);
                
                seed = ((uint)(t >> 32)) ^ ((uint)t);

                seeds[i] = seed;
            }

            for (int i = 0; i < seeds.Length; i++)
            {
                Console.WriteLine("{0:X8}", seeds[i]);
            }

/*

            Random_MT19937 R = new Random_MT19937(((uint)(t >> 32)) ^ ((uint)t));
            for (int i = 0; i < 16; i++)
            {
                for (int y = 0; y < 16; y++)
                {
                    Console.Write("{0:X8} ", R.ExtractNumber());
                }
                Console.WriteLine();
            }
*/
        }
    }
}