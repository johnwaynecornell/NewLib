// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgba_fixed
	{
		public int r;
		public int g;
		public int b;
		public int a;

		public rgba_fixed(rgba_fixed a)
		{
			this.r = a.r; this.g = a.g; this.b = a.b; this.a = a.a;
		}

		public rgba_fixed(int r, int g, int b, int a)
		{
			this.r = r; this.g = g; this.b = b; this.a = a;
		}

		public rgba_fixed(long r, long g, long b, long a)
		{
			this.r = (int) r; this.g = (int) g; this.b = (int) b; this.a = (int) a;
		}

		public rgba_fixed(int r, int g, int b)
		{
			this.r = r; this.g = g; this.b = b; this.a = 0xFFFF;
		}

		public static bool operator==(rgba_fixed A, rgba_fixed B)
		{
			if (A.r != B.r)
				return false;
			if (A.g != B.g)
				return false;
			if (A.b != B.b)
				return false;

			if (A.a != B.a)
				return false;

			return true;
		}

		public static bool operator!=(rgba_fixed A, rgba_fixed B)
		{

			return !(A==B);
		}

		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;

			if (GetType () != obj.GetType ())
				return false;
			return (rgba_fixed) obj == this;
		}

		public override int GetHashCode ()
		{
			int rc = (int) 234962023;

			rc ^= r.GetHashCode (); rc = Numeric.rol (rc, 13);
			rc ^= g.GetHashCode (); rc = Numeric.rol (rc, 21);
			rc ^= b.GetHashCode (); rc = Numeric.rol (rc, 7);
			rc ^= a.GetHashCode (); rc = Numeric.rol (rc, 5);

			return rc;
		}

		public rgba_fixed(Random rand)
		{
			r = rand.Next(0x10000);
			g = rand.Next(0x10000);
			b = rand.Next(0x10000);
			a = rand.Next(0x10000);
		}

		public static rgba_fixed operator +(rgba_fixed a, int b)
		{
			return new rgba_fixed (a.r + b, a.g + b, a.b + b, a.a + b);
		}

		public static rgba_fixed operator -(rgba_fixed a, int b)
		{
			return new rgba_fixed (a.r - b, a.g - b, a.b - b, a.a - b);
		}

		public static rgba_fixed operator +(rgba_fixed a, rgba_fixed b)
		{
			return new rgba_fixed (a.r + b.r, a.g + b.g, a.b + b.b, a.a + b.a);
		}

		public static rgba_fixed operator -(rgba_fixed a, rgba_fixed b)
		{
			return new rgba_fixed (a.r - b.r, a.g - b.g, a.b - b.b, a.a - b.a);
		}

		public static rgba_fixed operator *(rgba_fixed a, int b)
		{
			return new rgba_fixed (((long) a.r * b)>>16, ((long) a.g * b)>>16, ((long) a.b * b)>>16, ((long) a.a * b)>>16);
		}

		public static rgba_fixed operator /(rgba_fixed a, int b)
		{
			return new rgba_fixed (((long) a.r << 16) / b, ((long) a.g << 16) / b, ((long) a.b<<16) / b, ((long) a.a <<16) / b);
		}

		public static rgba_fixed operator *(rgba_fixed a, rgba_fixed b)
		{
			return new rgba_fixed (((long) a.r * b.r) >>16, ((long)a.g * b.g)>>16, ((long) a.b * b.b)>>16, ((long) a.a * b.a)>>16);
		}

		public static rgba_fixed operator /(rgba_fixed a, rgba_fixed b)
		{
			return new rgba_fixed (((long) a.r<<16) / b.r, ((long) a.g<<16) / b.g, ((long) a.b <<16) / b.b, ((long) a.a<<16) / b.a);
		}

		public int Clamp(int val)
		{
			if (val < 0)
				return 0;

			if (val > 0xFFFF)
				return 0xFFFF;

			return val;
		}

		public rgba_fixed Clamp()
		{
			return new rgba_fixed (Clamp (r), Clamp (g), Clamp (b), Clamp (a));
		}

		public const double HalfPI = Math.PI / 2.0;


		public rgba_fixed Interpolate (rgba_fixed b, double x)
		{
			return new rgba_fixed ((int)(r + (b.r - r) * x), (int)(g + (b.g - g) * x), (int)(this.b + (b.b - this.b) * x), (int)(a + (b.a - a) * x));
		}

		public static explicit operator rgba_d(rgba_fixed b)
		{
			return new rgba_d (b.r / (double) 0xFFFF, b.g / (double) 0xFFFF, b.b / (double) 0xFFFF, b.a / (double) 0xFFFF);
		}

		public static explicit operator rgba_b(rgba_fixed b)
		{
			return new rgba_b ((byte)(b.r >> 8), (byte)(b.g >> 8), (byte)(b.b >> 8), (byte)(b.a >> 8));
		}

		public static explicit operator rgba_s(rgba_fixed b)
		{
			return new rgba_s ((ushort)(b.r), (ushort)(b.g), (ushort)(b.b), (ushort)(b.a));
		}

		
		public double d
		{
			get {
				rgba_fixed t = this * this;

				return Math.Sqrt (t.r + t.g + t.b);
			}
		}
			
		public rgba_fixed Greyscale
		{
			get {
				rgba_d p = (rgba_d) this;
				p = p.Greyscale;

				return (rgba_fixed) p;
			}
		}

		public rgba_fixed Invert
		{
			get {
				return new rgba_fixed (0xFFFF - r, 0xFFFF - g, 0xFFFF - b, a);
			}
		}

		public static explicit operator rgba_fixed(rgba_d pix)
		{
			return new rgba_fixed ((int)(0xFFFF * pix.r), (int)(0xFFFF * pix.g), (int)(0xFFFF * pix.b), (int)(0xFFFF * pix.a));
		}
		
		public static implicit operator rgba_fixed(rgba_b pix)
		{
			return new rgba_fixed ((int)(pix.r<<8), (int)(pix.g<<8), (int)(pix.b<<8), (int)(pix.a<<8));
		}
		
		public static implicit operator rgba_fixed(rgba_s pix)
		{
			return new rgba_fixed ((int)(pix.r), (int)(pix.g), (int)(pix.b), (int)(pix.a));
		}
	}

}

