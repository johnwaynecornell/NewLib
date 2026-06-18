// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Threading;

namespace Lightning
{
    public class Random_MT19937 : Random_Generator
    {
        private const int N = 624;
        private const int M = 397;
        private const uint MATRIX_A = 0x9908b0dfU;
        private const uint UPPER_MASK = 0x80000000U;
        private const uint LOWER_MASK = 0x7fffffffU;

        private uint[] mt = new uint[N];
        private int mti = N + 1;

        public Random_MT19937() : base()
        {
        }
        
        public Random_MT19937(uint seed) : base(seed)
        {
        }

        public override void SetSeed(uint seed)
        {
            base.SetSeed(seed);
            
            mt[0] = seed & 0xffffffffU;
            for (mti = 1; mti < N; mti++)
            {
                mt[mti] = (1812433253U * (mt[mti - 1] ^ (mt[mti - 1] >> 30)) + (uint)mti);
            }
            
        }

        public override uint GetUint()
        {
            if (mti >= N)
            {
                int kk;
                for (kk = 0; kk < N - M; kk++)
                {
                    uint y = (mt[kk] & UPPER_MASK) | (mt[kk + 1] & LOWER_MASK);
                    mt[kk] = mt[kk + M] ^ (y >> 1) ^ ((y & 1) * MATRIX_A);
                }

                for (; kk < N - 1; kk++)
                {
                    uint y = (mt[kk] & UPPER_MASK) | (mt[kk + 1] & LOWER_MASK);
                    mt[kk] = mt[kk + (M - N)] ^ (y >> 1) ^ ((y & 1) * MATRIX_A);
                }

                uint y2 = (mt[N - 1] & UPPER_MASK) | (mt[0] & LOWER_MASK);
                mt[N - 1] = mt[M - 1] ^ (y2 >> 1) ^ ((y2 & 1) * MATRIX_A);

                mti = 0;
            }

            uint y3 = mt[mti++];

            y3 ^= (y3 >> 11);
            y3 ^= (y3 << 7) & 0x9d2c5680U;
            y3 ^= (y3 << 15) & 0xefc60000U;
            y3 ^= (y3 >> 18);

            return y3;
        }
    }
}