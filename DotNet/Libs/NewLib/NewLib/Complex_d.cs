// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
    public struct Complex_d
    {
        public double R;
        public double I;

        public override string ToString()
        {
            return $"({R}+{I}i)";
        }

        public static implicit operator Complex_d(double r)
        {
            Complex_d Q;
            Q.R = r;
            Q.I = 0.0;

            return Q;
        }
        public Complex_d(double r, double i)
        {
            R = r;
            I = i;
        }

        public static Complex_d operator +(Complex_d A, Complex_d B)
        {
            Complex_d Q;
            Q.R = A.R + B.R;
            Q.I = A.I + B.I;

            return Q;
        }

        public static Complex_d operator -(Complex_d A, Complex_d B)
        {
            Complex_d Q;
            Q.R = A.R - B.R;
            Q.I = A.I - B.I;

            return Q;
        }

        public static Complex_d operator *(Complex_d A, Complex_d B)
        {
            Complex_d Q;
            //Q.r = A.r * B.r;
            //Q.i = A.i * B.i;

            double k1 = B.R * (A.R + A.I);
            double k2 = A.R * (B.I - B.R);
            double k3 = A.I * (B.R + B.I);

            Q.R = k1 - k3;
            Q.I = k1 + k2;

            //Q.r = A.r * B.r - A.i * B.i;
            //Q.i = A.r * B.i + A.i * B.r;

            return Q;
        }

        public static Complex_d operator /(Complex_d A, Complex_d B)
        {
            Complex_d Q;
            //Q.r = A.r / B.r;
            //Q.i = A.i / B.i;

            Q.R = (A.R * B.R + A.I * B.I) / (B.R * B.R + B.I * B.I);
            Q.I = (A.I * B.R - A.R * B.I) / (B.R * B.R + B.I * B.I);

            return Q;
        }

        public static double Abs(Complex_d a)
        {
            return a.D;
        }

        public static bool operator ==(Complex_d a, Complex_d b)
        {
            if (a.R != b.R) return false;
            if (a.I != b.I) return false;

            return true;
        }
        
        public static bool operator !=(Complex_d a, Complex_d b)
        {
            if (a.R != b.R) return true;
            if (a.I != b.I) return true;

            return false;
        }

        

        public static Complex_d Zero = 0.0;
        public static Complex_d One = 1.0;
        
        public static Complex_d Exp(Complex_d z)
        {
            if (z == Complex_d.Zero)
                return Complex_d.One;

            Complex_d sum = Complex_d.One + z;
            Complex_d old_sum = Complex_d.Zero;
            int n = 2;
            double tolerance = 1e-10; // Adjust the tolerance as needed
            Complex_d pow = z;

            while (Complex_d.Abs(sum - old_sum) > tolerance)
            {
                old_sum = sum;
                pow *= z;
                sum += pow * (Complex_d)Numeric.InverseFactorialTable[n];
                n++;
            }

            return sum;
        }
        public static Complex_d Log(Complex_d z)
        {
            double magnitude = Complex_d.Abs(z);
            double angle = Math.Atan2(z.I, z.R);
            Complex_d result = new Complex_d(Math.Log(magnitude), angle);
            return result;
        }
        
        public static Complex_d Sqrt(Complex_d z)
        {
            double magnitude = Math.Sqrt(Complex_d.Abs(z));
            double angle = Complex_d.Arg(z) / 2;
            Complex_d result = magnitude * Complex_d.Exp(new Complex_d(0,1) * angle);
            return result;
        }
        
        public static Complex_d Pow(Complex_d z, Complex_d w)
        {
            Complex_d result = Complex_d.Exp(w * Complex_d.Log(z));
            return result;
        }
        
        public static Complex_d Reciprocal(Complex_d z)
        {
            double denominator = z.R * z.R + z.I * z.I;
            Complex_d result = new Complex_d(z.R / denominator, -z.I / denominator);
            return result;
        }

        public static double Arg(Complex_d z)
        {
            return z.Th;
        }
        
        
        public double Th
        {
            get { return Math.Atan2(I, R); }

            set
            {
                double thd = value - Th;

                double r = this.R, i = this.I;
                double cs = Math.Cos(thd);
                double sn = Math.Sin(thd);

                this.R = r * cs - i * sn;
                this.I = i * cs + r * sn;
            }
        }

        public double D
        {
            get { return Math.Sqrt(R * R + I * I); }

            set
            {
                double d = D;

                R = R / d * value;
                I = I / d * value;

            }
        }
    }
}