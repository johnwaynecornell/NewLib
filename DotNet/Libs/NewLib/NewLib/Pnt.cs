// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
	[Serializable]
	public struct Pnt
	{
		public double X;
		public double Y;

		public Pnt(Random rand)
		{
			X = rand.NextDouble ();
			Y = rand.NextDouble ();
		}

		public Pnt (double x, double y)
		{
			this.X = x;
			this.Y = y;
		}

		public static Pnt LineRelative(Pnt A, Pnt B, Pnt O)
		{
			Pnt D = B - A;

			Pnt Q = O.Rotate(-D.Th) + A;

			return Q;

		}

		public static Pnt AsLineRelative(Pnt A, Pnt B, Pnt O)
		{
			Pnt D = B - A;

			Pnt Q = (O-A).Rotate(-D.Th);

			return Q;

		}

		public double Th
		{
			get {
				return Math.Atan2 (Y, X);
			}
		}

		public double d
		{
			get {
				return Math.Sqrt (X * X + Y * Y);
			}
		}

		public Pnt Rotate(double th)
		{
			double c = Math.Cos (th);
			double s = Math.Sin (th);

			return new Pnt (X * c - Y * s, Y * c + X * s);
		}

		public Pnt Offset(double Xd, double Yd)
		{
			X += Xd;
			Y += Yd;

			return this;
		}

		public static Pnt operator +(Pnt a, Pnt b)
		{
			return new Pnt (a.X + b.X, a.Y + b.Y);
		}

		public static Pnt operator -(Pnt a, Pnt b)
		{
			return new Pnt (a.X - b.X, a.Y - b.Y);
		}

		public static Pnt operator *(Pnt a, Pnt b)
		{
			return new Pnt (a.X * b.X, a.Y * b.Y);
		}

		public static Pnt operator /(Pnt a, Pnt b)
		{
			return new Pnt (a.X / b.X, a.Y / b.Y);
		}

		public static Pnt operator *(Pnt a, double b)
		{
			return new Pnt (a.X * b, a.Y * b);
		}

		public static Pnt operator /(Pnt a, double b)
		{
			return new Pnt (a.X / b, a.Y / b);
		}


		public Pnt Interpolate(Pnt b, double x)
		{
			Pnt d = b - this;

			return this + d * x;
		}
		
		public static bool operator ==(Pnt A, Pnt B)
		{
			if (A.X != B.X)
				return false;
			if (A.Y != B.Y)
				return false;

			return true;
		}

		public static bool operator !=(Pnt A, Pnt B)
		{
			if (A.X == B.X && A.Y == B.Y)
				return false;

			return true;
		}

		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;

			if (obj is Pnt == false)
				return false;


			return (Pnt)obj == this;
		}

		public override int GetHashCode ()
		{
			uint i = (uint)X.GetHashCode ();
			i = (i << 13) | (i >> (32 - 13));

			i ^= (uint)Y.GetHashCode ();

			return (int)i;
		}

		public override string ToString ()
		{
			return string.Format ("[Pnt: x={0}, y={1}]", X, Y);
		}
	}
}

