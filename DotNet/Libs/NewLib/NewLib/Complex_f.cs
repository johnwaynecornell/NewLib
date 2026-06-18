// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
    public struct Complex_f
    {
        public float R;
        public float I;

        public override string ToString()
        {
            return $"({R}+{I}i)";
        }

        public static implicit operator Complex_f(float r)
        {
            Complex_f Q;
            Q.R = r;
            Q.I = 0.0f;

            return Q;
        }

        public Complex_f(float r, float i)
        {
            R = r;
            I = i;
        }

        public static Complex_f operator +(Complex_f A, Complex_f B)
        {
            Complex_f Q;
            Q.R = A.R + B.R;
            Q.I = A.I + B.I;

            return Q;
        }

        public static Complex_f operator -(Complex_f A, Complex_f B)
        {
            Complex_f Q;
            Q.R = A.R - B.R;
            Q.I = A.I - B.I;

            return Q;
        }

        public static Complex_f operator *(Complex_f A, Complex_f B)
        {
            Complex_f Q;
            float k1 = B.R * (A.R + A.I);
            float k2 = A.R * (B.I - B.R);
            float k3 = A.I * (B.R + B.I);

            Q.R = k1 - k3;
            Q.I = k1 + k2;

            return Q;
        }

        public static Complex_f operator /(Complex_f A, Complex_f B)
        {
            Complex_f Q;
            float denominator = B.R * B.R + B.I * B.I;

            Q.R = (A.R * B.R + A.I * B.I) / denominator;
            Q.I = (A.I * B.R - A.R * B.I) / denominator;

            return Q;
        }

        public static float Abs(Complex_f a)
        {
            return a.D;
        }

        public static bool operator ==(Complex_f a, Complex_f b)
        {
            return a.R == b.R && a.I == b.I;
        }

        public static bool operator !=(Complex_f a, Complex_f b)
        {
            return a.R != b.R || a.I != b.I;
        }

        public static Complex_f Zero = 0.0f;
        public static Complex_f One = 1.0f;

        public static Complex_f Exp(Complex_f z)
        {
            if (z == Complex_f.Zero)
                return Complex_f.One;

            Complex_f sum = Complex_f.One + z;
            Complex_f old_sum = Complex_f.Zero;
            int n = 2;
            float tolerance = 1e-10f;
            Complex_f pow = z;

            while (Complex_f.Abs(sum - old_sum) > tolerance)
            {
                old_sum = sum;
                pow *= z;
                sum += pow * (Complex_f)Numeric.InverseFactorialTable[n];
                n++;
            }

            return sum;
        }

        public static Complex_f Log(Complex_f z)
        {
            float magnitude = Complex_f.Abs(z);
            float angle = (float)Math.Atan2(z.I, z.R);
            Complex_f result = new Complex_f((float)Math.Log(magnitude), angle);
            return result;
        }

        public static Complex_f Sqrt(Complex_f z)
        {
            float magnitude = (float) Math.Sqrt(Complex_f.Abs(z));;
            float angle = Arg(z) / 2;
            Complex_f result = magnitude * Exp(new Complex_f(0, angle));
            return result;
        }

        public static Complex_f Pow(Complex_f z, Complex_f w)
        {
            Complex_f result = Exp(w * Log(z));
            return result;
        }

        public static Complex_f Reciprocal(Complex_f z)
        {
            float denominator = z.R * z.R + z.I * z.I;
            Complex_f result = new Complex_f(z.R / denominator, -z.I / denominator);
            return result;
        }

        public static float Arg(Complex_f z)
        {
            return z.Th;
        }

        public float Th
        {
            get { return (float)Math.Atan2(I, R); }

            set
            {
                float thd = value - Th;

                float r = this.R, i = this.I;
                float cs = (float)Math.Cos(thd);
                float sn = (float)Math.Sin(thd);

                this.R = r * cs - i * sn;
                this.I = i * cs + r * sn;
            }
        }
        
        public float D
        {
            get { return (float)Math.Sqrt(R * R + I * I); }

            set
            {
                float d = D;

                R = R / d * value;
                I = I / d * value;
            }
        }
    }
}