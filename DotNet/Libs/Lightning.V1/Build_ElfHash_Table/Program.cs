// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;

namespace Build_ElfHash_Table
{
    internal class Program
    {
        Random rand = new Random(983745);
        
        public static void Main(string[] args)
        {
            Program p = new Program();
            p._Main(args);
        }

        public List<int> A = new List<int>();
        public List<int> B = new List<int>();

        private bool init = false;

        public void scramble(List<int> l)
        {
            for (int i=0; i<0x200; i++)
            {
                int a = rand.Next(0x100);
                int b;
                do
                {
                    b = rand.Next(0x100);
                } while (a == b);

                int v = l[a];
                l[a] = l[b];
                l[b] = v;
            }
        }

        public int pop(List<int> l)
        {
            int i = rand.Next(l.Count);
            int v = l[i];
            l.RemoveAt(i);
            return v;
        }
        public ulong getEntry()
        {
            int i;
                
            if (!init)
            {
                for (i=0; i<0x100; i++) { A.Add(i); B.Add(i);}

                scramble(A);
                scramble(B);
                init = true;
            }

            int v = pop(A);
            int v2 = pop(B);
            return ((ulong) v << 40) + (ulong) v;
        }

        
        public ulong _getEntry()
        {
            ulong seed = 0x00000000FFFFFFFF;

            for (int s = 0; s < 64; s++)
            {
                bool bitA, bitB;
                
                do
                {
                    int b1 = rand.Next(64);
                    int b2;

                    do
                    {
                        b2 = rand.Next(64);
                    } while (b2 == b1);

                    bitA = (seed & (ulong) (1l << b1)) != 0;
                    bitB = (seed & (ulong) (1l << b2)) != 0;


                    if (bitA != bitB) seed ^= (ulong) (1l << b1) | (ulong) (1l << b2);

                } while (bitA == bitB);
            }

            return seed;
        }
        
        public void _Main(string[] args)
        {
            int col = 0;

            for (int i = 0; i < 256; i++)
            {
                ulong e = getEntry();

                int bitS = 0;

                for (ulong E = e; E != 0; E >>= 1)
                    if ((E & 1) != 0)
                        bitS++;

                Console.Write("0x{0:X16}", e);

                if (i != 255) Console.Write(", ");
                col++;

                if (col == 5)
                {
                    Console.WriteLine();
                    col = 0;
                }
            }
        }
    }
}