// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace Lightning
{
	public struct Complex
	{
		public double R;
		public double I;

		public override string ToString ()
		{
			return $"({R}+{I}i)";
		}

		public static implicit operator Complex(double X)
		{
			Complex Q;
			Q.R = X; Q.I = 0.0;

			return Q;
		}

		public static Complex operator+(Complex A, Complex B)
		{
			Complex Q;
			Q.R = A.R + B.R;
			Q.I = A.I + B.I;

			return Q;
		}

		public static Complex operator-(Complex A, Complex B)
		{
			Complex Q;
			Q.R = A.R - B.R;
			Q.I = A.I - B.I;

			return Q;
		}
		public static Complex operator*(Complex A, Complex B)
		{
			Complex Q;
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
		public static Complex operator/(Complex A, Complex B)
		{
			Complex Q;
			//Q.r = A.r / B.r;
			//Q.i = A.i / B.i;

			Q.R = (A.R * B.R + A.I * B.I) / (B.R * B.R + B.I * B.I);
			Q.I = (A.I * B.R - A.R * B.I) / (B.R * B.R + B.I * B.I);                                               
		
			return Q;
		}


		public double Th
		{
			get {
				return Math.Atan2 (I, R);
			}

			set {
				double thd = value - Th;

				double r = this.R, i = this.I;
				double cs = Math.Cos (thd);
				double sn = Math.Sin (thd);

				this.R = r * cs - i * sn;
				this.I = i * cs + r * sn;
			}
		}

		public double D
		{
			get {
				return Math.Sqrt (R * R + I * I);
			}

			set {
				double d = D;

				R = R / d * value;
				I = I / d * value;

			}
		}
	}


}

