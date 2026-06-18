// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    public class Modulo
    {
        public static int Add(int A, int B, int Modulus)
        {
            int X = (A + B) % Modulus;

            return X < 0 ? -X : X;

        }

        public static int Sub(int A, int B, int Modulus)
        {
            int X = (A - B) % Modulus;

            return X < 0 ? -X : X;
        }

        public static int Mul(int A, int B, int Modulus)
        {
            int X = (A * B) % Modulus;

            return X < 0 ? -X : X;
        }

        public static int Div(int A, int B, int Modulus)
        {
            int X = (A / B) % Modulus;

            return X < 0 ? -X : X;
        }
    }

    public class Balanced
    {
        public static double Osc(double In)
        {
            return Math.Abs(In - .5) * 2.0;
        }

        public static double Cos(double In)
        {
            return Math.Cos(In * Math.PI / 2.0);
        }

        public static double Sin(double In)
        {
            return Math.Sin(In * Math.PI / 2.0);
        }

        public static double Frac(double In)
        {
            return In - (int)In;
        }
    }
}
