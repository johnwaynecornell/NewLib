// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;

namespace Lightning
{
	public class Spline
	{

		int niin;
		double []xii;
		double []yii;

		double []y2;

		double yp1;
		double ypn;

		public double lowPos;
		public double highPos;

		public Spline(List<Pair<double,double>> Data)
		{
			//klo = khi = -1;

			niin = Data.Count;

			xii = new double[niin];//(double *)malloc((niin) * sizeof(double));
			yii = new double[niin]; //(double *)malloc((niin) * sizeof(double));

			int I = 0;

			foreach (Pair<double,double> P in Data)
			{
				xii[I] = P.a;
				yii[I] = P.b;

				if (I == 0) lowPos = P.a;
				if (I == niin-1) highPos = P.a;

				I++;
			}

			//for (int I = 0; I < niin; I++)
			//{
			//	xii[I] = Data[I * 2];
			//	yii[I] = Data[I * 2 + 1];
			//}

			y2 = new double[niin];//(double *)malloc((niin) * sizeof(double));

			double alpha = 1.0f;
			yp1 = 3e30f * alpha;
			ypn = 3e30f * alpha;

			//	error = spline(xii, yii, niin, yp1, ypn, y2);

			double []x = xii;
			double []y = yii;

			int n = niin;

			int i, k;
			double p, qn, sig, un;
			double []u;

			u = new double[n-1];//(double *)malloc((unsigned)(n - 1) * sizeof(double));
			//if (!u)
			//	return (NOMEMORY);
			if (yp1 > 0.99e30)
				y2[0] = u[0] = 0.0f;
			else
			{
				y2[0] = -0.5f;
				u[0] = (3.0f / (x[1] - x[0])) * ((y[1] - y[0]) / (x[1] - x[0]) - yp1);
			}
			for (i = 1; i <= n - 2; i++)
			{
				sig = (x[i] - x[i - 1]) / (x[i + 1] - x[i - 1]);
				p = sig * y2[i - 1] + 2.0f;
				y2[i] = (sig - 1.0f) / p;
				u[i] =
					(y[i + 1] - y[i]) / (x[i + 1] - x[i]) - (y[i] -
					                                         y[i - 1]) / (x[i] -
					             x[i - 1]);
				u[i] = (6.0f * u[i] / (x[i + 1] - x[i - 1]) - sig * u[i - 1]) / p;
			}
			if (ypn > 0.99e30)
				qn = un = 0.0f;
			else
			{
				qn = 0.5f;
				un = (3.0f / (x[n - 1] - x[n - 2])) * (ypn -
				                                       (y[n - 1] -
				 y[n - 2]) / (x[n - 1] -
				             x[n - 2]));
			}
			y2[n - 1] = (un - qn * u[n - 2]) / (qn * y2[n - 2] + 1.0f);
			for (k = n - 2; k >= 0; k--)
				y2[k] = y2[k] * y2[k + 1] + u[k];
			//free(u);
		}

		public double Interpolate(double x)
		{
			int klo;
			int khi;

			klo = -1; khi = -1;

			double []xa = xii;
			double []ya = yii;

			double []y2a = y2;

			int n = niin;

			// static int splint( double *xa , double *ya , double *y2a , int n ,
			// double x , double *y )


			int k;
			double h, b, a;

			if (klo < 0)
			{
				klo = 0;
				khi = n - 1;
			}
			else
			{
				if (x < xa[klo])
					klo = 0;
				if (x > xa[khi])
					khi = n - 1;
			}
			while (khi - klo > 1)
			{
				k = (khi + klo) >> 1;
				if (xa[k] > x)
					khi = k;
				else
					klo = k;
			}
			h = xa[khi] - xa[klo];

			{
				a = (xa[khi] - x) / h;
				b = (x - xa[klo]) / h;
				return a * ya[klo] + b * ya[khi] + ((a * a * a - a) * y2a[klo] +
				                                    (b * b * b - b) * y2a[khi]) * (h * h) / 6.0f;
			}

		}

		public double Interpolate(double x, double q)
		{
			int klo;
			int khi;

			klo = -1; khi = -1;

			double []xa = xii;
			double []ya = yii;

			double []y2a = y2;

			int n = niin;

			// static int splint( double *xa , double *ya , double *y2a , int n ,
			// double x , double *y )


			int k;
			double h, b, a;

			if (klo < 0)
			{
				klo = 0;
				khi = n - 1;
			}
			else
			{
				if (x < xa[klo])
					klo = 0;
				if (x > xa[khi])
					khi = n - 1;
			}
			while (khi - klo > 1)
			{
				k = (khi + klo) >> 1;
				if (xa[k] > x)
					khi = k;
				else
					klo = k;
			}
			h = xa[khi] - xa[klo];

			{
				a = (xa[khi] - x) / h;
				b = (x - xa[klo]) / h;

				double _y1 = ya [klo] + (ya [khi] - ya [klo]) * b;

				double _y2 = a * ya[klo] + b * ya[khi] + ((a * a * a - a) * y2a[klo] +
				                                    (b * b * b - b) * y2a[khi]) * (h * h) / 6.0f;
				return _y1 + (_y2 - _y1) * q;
			
			}

		}


	}
}

