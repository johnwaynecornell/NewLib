// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace Lightning
{
	public partial class Fourier
	{
		public static void swap(ref double A, ref double B)
		{
			double K = A;
			A = B;
			B = K;
		}

		/*
Direct fourier transform
*/
		public static void DFT(int dir,int m,Complex [] A1)
		{
			long i,k;
			double arg;
			double cosarg,sinarg;
			Complex[] A2 = new Complex[A1.Length];


			for (i=0;i<m;i++) {
				A2[i].R = 0;
				A2[i].I = 0;
				arg = - dir * 2.0 * Math.PI * (double)i / (double)m;
				for (k=0;k<m;k++) {
					cosarg = Math.Cos(k * arg);
					sinarg = Math.Sin(k * arg);
					A2[i].R += (A1[k].R * cosarg - A1[k].I * sinarg);
					A2[i].I += (A1[k].R * sinarg + A1[k].I * cosarg);
				}
			}

			/* Copy the data back */
			if (dir == 1) {
				for (i=0;i<m;i++) {
					A1[i].R = A2[i].R / (double)m;
					A1[i].I = A2[i].I / (double)m;
				}
			} else {
				for (i=0;i<m;i++) {
					A1[i].R = A2[i].R;
					A1[i].I = A2[i].I;
				}
			}
		}

		/*
This computes an in-place complex-to-complex FFT 
x and y are the real and imaginary arrays of 2^m points.
dir =  1 gives forward transform
dir = -1 gives reverse transform 
*/
		public static void FFT(int dir,long _m,Complex [] A)
		{
			long m = 0;

			{
				long _n = _m;


				while (_n != 1) {
					m++;
					_n >>= 1;
				}
			}

			FFT (dir, _m, m, A);
		}

		public static void FFT(int dir,long _m,long m, Complex [] A)
		{
			long n,i,i1,j,k,i2,l,l1,l2;
			double c1,c2,tx,ty,t1,t2,u1,u2,z;

			/* Calculate the number of points */
			n = _m;
			//for (i=0;i<m;i++) 
			//	n *= 2;

			/* Do the bit reversal */
			i2 = n >> 1;
			j = 0;
			for (i=0;i<n-1;i++) {
				if (i < j) {
					tx = A[i].R;
					ty = A[i].I;
					A[i] = A[j];
					A[j].R = tx;
					A[j].I = ty;
				}
				k = i2;
				while (k <= j) {
					j -= k;
					k >>= 1;
				}
				j += k;
			}

			/* Compute the FFT */
			c1 = -1.0; 
			c2 = 0.0;
			l2 = 1;
			for (l=0;l<m;l++) {
				l1 = l2;
				l2 <<= 1;
				u1 = 1.0; 
				u2 = 0.0;
				for (j=0;j<l1;j++) {
					for (i=j;i<n;i+=l2) {
						i1 = i + l1;
						t1 = u1 * A[i1].R - u2 * A[i1].I;
						t2 = u1 * A[i1].I + u2 * A[i1].R;
						A[i1].R = A[i].R - t1; 
						A[i1].I = A[i].I - t2;
						A[i].R += t1;
						A[i].I += t2;
					}
					z =  u1 * c1 - u2 * c2;
					u2 = u1 * c2 + u2 * c1;
					u1 = z;
				}
				c2 = Math.Sqrt((1.0 - c1) / 2.0);
				if (dir == 1) 
					c2 = -c2;
				c1 = Math.Sqrt((1.0 + c1) / 2.0);
			}

			/* Scaling for forward transform */
			if (dir == 1) {
				for (i=0;i<n;i++) {
					A[i].R /= n;
					A[i].I /= n;
				}
			}
		}
	}



}

