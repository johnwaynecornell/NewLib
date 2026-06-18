// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
    public class Compare
    {
        public class String
        {
            public static int ascii(string A, string B)
            {
                int ALen = A.Length;
                int BLen = B.Length;

                int CLen = ALen < BLen ? ALen : BLen;

                for (int i = 0; i < CLen; i++)
                {
                    if (A[i] < B[i]) return -1;
                    if (B[i] < A[i]) return 1;
                }

                if (ALen < BLen) return -1;
                if (BLen < ALen) return 1;
                
                return 0;
            }
        }
    }
}