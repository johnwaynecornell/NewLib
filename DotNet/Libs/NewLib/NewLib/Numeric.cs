// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
	public class Numeric
	{
		[ThreadStatic]
		public static Random _rand;

		public static Random rand
		{
			get
			{
				if (_rand == null)
					_rand = new Random ();
				return _rand;
			}
		}

		public const int InverseFactorialTableSize = 8192;
		public static double[] InverseFactorialTable = InitInverseFactorialTable();

		public static double[] InitInverseFactorialTable()
		{
			double[] r = new double[InverseFactorialTableSize];
			double v = 1.0;

			for (int i = 1; i < InverseFactorialTableSize; i++)
			{
				v /= i;
				r[i] = v;
			}

			return r;
		}
		public static int rol(int a, int shift)
		{
			uint A = (uint)a;

			shift %= 32;

			return (int)((A << shift) + (A >> (32 - shift)));

		}


		public static double Clamp(double i)
		{
			if (i < 0)
				return 0;
			if (i > 1)
				return 1;

			return i;
		}

		public static double NormClamp(double i)
		{
			if (i < -1)
				return -1;
			if (i > 1)
				return 0;

			return i;
		}

		public static float Clamp(float i)
		{
			if (i < 0)
				return 0;
			if (i > 1)
				return 1;

			return i;
		}

		public static float NormClamp(float i)
		{
			if (i < -1)
				return -1;
			if (i > 1)
				return 0;

			return i;
		}


		public static double SinI(double i)
		{
			return Math.Sin (i * Math.PI / 2);
		}

		public static double Interpolate(double a, double b, double x)
		{
			return (a + (b - a) * x);
		}

		public static double RandNorm()
		{
			return (rand.NextDouble () - .5) * 2.0;
		}
		
		public static double fmod(double a, double b)
		{
			double q = a / b;

			q -= Math.Truncate(q);
			if (q < 0) q += 1;
            
			return q * b;
		}


	} 

}

