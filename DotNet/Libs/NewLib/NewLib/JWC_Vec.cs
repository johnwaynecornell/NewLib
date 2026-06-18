// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Runtime.InteropServices;

namespace NewLib
{
	public class MathHelp
	{
		public static float Sinf(float th)
		{
			return (float) Math.Sin(th);
		}

		public static float Cosf(float th)
		{
			return (float) Math.Cos(th);
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Pnt2D_i
	{
		public int x;
		public int y;

		public Pnt2D_i(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		public static implicit operator Pnt2D_l(Pnt2D_i A)
		{
			return new Pnt2D_l((long) A.x, (long) A.y);
		}

		public static implicit operator Pnt2D_f(Pnt2D_i A)
		{
			return new Pnt2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Pnt2D_d(Pnt2D_i A)
		{
			return new Pnt2D_d((double) A.x, (double) A.y);
		}

		public static implicit operator Vec2D_f(Pnt2D_i A)
		{
			return new Vec2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Vec2D_d(Pnt2D_i A)
		{
			return new Vec2D_d((double) A.x, (double) A.y);
		}

		public int dot(Pnt2D_i b)
		{
			return x * b.x + y * b.y;
		}

		Pnt2D_i interpolate(Pnt2D_i b, double q)
		{
			return new Pnt2D_i(
				(int) (x + (b.x - x) * q)
				, (int) (y + (b.y - y) * q)
			);
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}", x, y) + "}";
		}

		public static Pnt2D_i operator +(Pnt2D_i A, Pnt2D_i B)
		{
			return new Pnt2D_i(A.x + B.x, A.y + B.y);
		}

		public static Pnt2D_i operator -(Pnt2D_i A, Pnt2D_i B)
		{
			return new Pnt2D_i(A.x - B.x, A.y - B.y);
		}

		public static Pnt2D_i operator *(Pnt2D_i A, Pnt2D_i B)
		{
			return new Pnt2D_i(A.x * B.x, A.y * B.y);
		}

		public static Pnt2D_i operator /(Pnt2D_i A, Pnt2D_i B)
		{
			return new Pnt2D_i(A.x / B.x, A.y / B.y);
		}

		public static Pnt2D_i operator *(Pnt2D_i A, int B)
		{
			return new Pnt2D_i(A.x * B, A.y * B);
		}

		public static Pnt2D_i operator /(Pnt2D_i A, int B)
		{
			return new Pnt2D_i(A.x / B, A.y / B);
		}

		public int length
		{
			get { return (int) Math.Sqrt(x * x + y * y); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Pnt3D_i
	{
		public int x;
		public int y;
		public int z;

		public Pnt3D_i(int x, int y, int z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public static implicit operator Pnt3D_l(Pnt3D_i A)
		{
			return new Pnt3D_l((long) A.x, (long) A.y, (long) A.z);
		}

		public static implicit operator Pnt3D_f(Pnt3D_i A)
		{
			return new Pnt3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Pnt3D_d(Pnt3D_i A)
		{
			return new Pnt3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public static implicit operator Vec3D_f(Pnt3D_i A)
		{
			return new Vec3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Vec3D_d(Pnt3D_i A)
		{
			return new Vec3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public int dot(Pnt3D_i b)
		{
			return x * b.x + y * b.y + z * b.z;
		}

		Pnt3D_i interpolate(Pnt3D_i b, double q)
		{
			return new Pnt3D_i(
				(int) (x + (b.x - x) * q)
				, (int) (y + (b.y - y) * q)
				, (int) (z + (b.z - z) * q)
			);
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}, {2}", x, y, z) + "}";
		}

		public static Pnt3D_i operator +(Pnt3D_i A, Pnt3D_i B)
		{
			return new Pnt3D_i(A.x + B.x, A.y + B.y, A.z + B.z);
		}

		public static Pnt3D_i operator -(Pnt3D_i A, Pnt3D_i B)
		{
			return new Pnt3D_i(A.x - B.x, A.y - B.y, A.z - B.z);
		}

		public static Pnt3D_i operator *(Pnt3D_i A, Pnt3D_i B)
		{
			return new Pnt3D_i(A.x * B.x, A.y * B.y, A.z * B.z);
		}

		public static Pnt3D_i operator /(Pnt3D_i A, Pnt3D_i B)
		{
			return new Pnt3D_i(A.x / B.x, A.y / B.y, A.z / B.z);
		}

		public static Pnt3D_i operator *(Pnt3D_i A, int B)
		{
			return new Pnt3D_i(A.x * B, A.y * B, A.z * B);
		}

		public static Pnt3D_i operator /(Pnt3D_i A, int B)
		{
			return new Pnt3D_i(A.x / B, A.y / B, A.z / B);
		}

		public int length
		{
			get { return (int) Math.Sqrt(x * x + y * y + z * z); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Pnt2D_l
	{
		public long x;
		public long y;

		public Pnt2D_l(long x, long y)
		{
			this.x = x;
			this.y = y;
		}

		public static implicit operator Pnt2D_i(Pnt2D_l A)
		{
			return new Pnt2D_i((int) A.x, (int) A.y);
		}

		public static implicit operator Pnt2D_f(Pnt2D_l A)
		{
			return new Pnt2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Pnt2D_d(Pnt2D_l A)
		{
			return new Pnt2D_d((double) A.x, (double) A.y);
		}

		public static implicit operator Vec2D_f(Pnt2D_l A)
		{
			return new Vec2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Vec2D_d(Pnt2D_l A)
		{
			return new Vec2D_d((double) A.x, (double) A.y);
		}

		public long dot(Pnt2D_l b)
		{
			return x * b.x + y * b.y;
		}

		Pnt2D_l interpolate(Pnt2D_l b, double q)
		{
			return new Pnt2D_l(
				(long) (x + (b.x - x) * q)
				, (long) (y + (b.y - y) * q)
			);
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}", x, y) + "}";
		}

		public static Pnt2D_l operator +(Pnt2D_l A, Pnt2D_l B)
		{
			return new Pnt2D_l(A.x + B.x, A.y + B.y);
		}

		public static Pnt2D_l operator -(Pnt2D_l A, Pnt2D_l B)
		{
			return new Pnt2D_l(A.x - B.x, A.y - B.y);
		}

		public static Pnt2D_l operator *(Pnt2D_l A, Pnt2D_l B)
		{
			return new Pnt2D_l(A.x * B.x, A.y * B.y);
		}

		public static Pnt2D_l operator /(Pnt2D_l A, Pnt2D_l B)
		{
			return new Pnt2D_l(A.x / B.x, A.y / B.y);
		}

		public static Pnt2D_l operator *(Pnt2D_l A, long B)
		{
			return new Pnt2D_l(A.x * B, A.y * B);
		}

		public static Pnt2D_l operator /(Pnt2D_l A, long B)
		{
			return new Pnt2D_l(A.x / B, A.y / B);
		}

		public long length
		{
			get { return (long) Math.Sqrt(x * x + y * y); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Pnt3D_l
	{
		public long x;
		public long y;
		public long z;

		public Pnt3D_l(long x, long y, long z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public static implicit operator Pnt3D_i(Pnt3D_l A)
		{
			return new Pnt3D_i((int) A.x, (int) A.y, (int) A.z);
		}

		public static implicit operator Pnt3D_f(Pnt3D_l A)
		{
			return new Pnt3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Pnt3D_d(Pnt3D_l A)
		{
			return new Pnt3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public static implicit operator Vec3D_f(Pnt3D_l A)
		{
			return new Vec3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Vec3D_d(Pnt3D_l A)
		{
			return new Vec3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public long dot(Pnt3D_l b)
		{
			return x * b.x + y * b.y + z * b.z;
		}

		Pnt3D_l interpolate(Pnt3D_l b, double q)
		{
			return new Pnt3D_l(
				(long) (x + (b.x - x) * q)
				, (long) (y + (b.y - y) * q)
				, (long) (z + (b.z - z) * q)
			);
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}, {2}", x, y, z) + "}";
		}

		public static Pnt3D_l operator +(Pnt3D_l A, Pnt3D_l B)
		{
			return new Pnt3D_l(A.x + B.x, A.y + B.y, A.z + B.z);
		}

		public static Pnt3D_l operator -(Pnt3D_l A, Pnt3D_l B)
		{
			return new Pnt3D_l(A.x - B.x, A.y - B.y, A.z - B.z);
		}

		public static Pnt3D_l operator *(Pnt3D_l A, Pnt3D_l B)
		{
			return new Pnt3D_l(A.x * B.x, A.y * B.y, A.z * B.z);
		}

		public static Pnt3D_l operator /(Pnt3D_l A, Pnt3D_l B)
		{
			return new Pnt3D_l(A.x / B.x, A.y / B.y, A.z / B.z);
		}

		public static Pnt3D_l operator *(Pnt3D_l A, long B)
		{
			return new Pnt3D_l(A.x * B, A.y * B, A.z * B);
		}

		public static Pnt3D_l operator /(Pnt3D_l A, long B)
		{
			return new Pnt3D_l(A.x / B, A.y / B, A.z / B);
		}

		public long length
		{
			get { return (long) Math.Sqrt(x * x + y * y + z * z); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Pnt2D_f
	{
		public float x;
		public float y;

		public Pnt2D_f(float x, float y)
		{
			this.x = x;
			this.y = y;
		}

		public static implicit operator Pnt2D_i(Pnt2D_f A)
		{
			return new Pnt2D_i((int) A.x, (int) A.y);
		}

		public static implicit operator Pnt2D_l(Pnt2D_f A)
		{
			return new Pnt2D_l((long) A.x, (long) A.y);
		}

		public static implicit operator Pnt2D_d(Pnt2D_f A)
		{
			return new Pnt2D_d((double) A.x, (double) A.y);
		}

		public static implicit operator Vec2D_f(Pnt2D_f A)
		{
			return new Vec2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Vec2D_d(Pnt2D_f A)
		{
			return new Vec2D_d((double) A.x, (double) A.y);
		}

		public float dot(Pnt2D_f b)
		{
			return x * b.x + y * b.y;
		}

		Pnt2D_f interpolate(Pnt2D_f b, double q)
		{
			return new Pnt2D_f(
				(float) (x + (b.x - x) * q)
				, (float) (y + (b.y - y) * q)
			);
		}

		public static Pnt2D_f bezier(Pnt2D_f p1, Pnt2D_f p2, Pnt2D_f p3, float mu)
		{
			float mum1, mum12, mu2;
			Pnt2D_f p;
			mu2 = mu * mu;
			mum1 = 1 - mu;
			mum12 = mum1 * mum1;
			p.x = p1.x * mum12 + 2 * p2.x * mum1 * mu + p3.x * mu2;
			p.y = p1.y * mum12 + 2 * p2.y * mum1 * mu + p3.y * mu2;
			return p;
		}

		public static Pnt2D_f bezier(Pnt2D_f p1, Pnt2D_f p2, Pnt2D_f p3, Pnt2D_f p4, float mu)
		{
			float mum1, mum13, mu3;
			Pnt2D_f p;
			mum1 = 1 - mu;
			mum13 = mum1 * mum1 * mum1;
			mu3 = mu * mu * mu;
			p.x = mum13 * p1.x + 3 * mu * mum1 * mum1 * p2.x + 3 * mu * mu * mum1 * p3.x + mu3 * p4.x;
			p.y = mum13 * p1.y + 3 * mu * mum1 * mum1 * p2.y + 3 * mu * mu * mum1 * p3.y + mu3 * p4.y;
			return p;
		}

		public static Pnt2D_f bezier(Pnt2D_f[] p, float mu)
		{
			int n = p.Length - 1;
			if (mu == 1) return p[n];
			if (n == 3) return bezier(p[0], p[1], p[2], p[3], mu);
			else if (n == 2) return bezier(p[0], p[1], p[2], mu);

			int k, kn, nn, nkn;
			float blend, muk, munk;
			Pnt2D_f b = new Pnt2D_f();
			muk = 1;
			munk = (float) Math.Pow(1 - mu, (float) n);
			for (k = 0; k <= n; k++)
			{
				nn = n;
				kn = k;
				nkn = n - k;
				blend = muk * munk;
				muk *= mu;
				munk /= (1 - mu);
				while (nn >= 1)
				{
					blend *= nn;
					nn--;
					if (kn > 1)
					{
						blend /= kn;
						kn--;
					}

					if (nkn > 1)
					{
						blend /= nkn;
						nkn--;
					}
				}

				b.x += p[k].x * blend;
				b.y += p[k].y * blend;
			}

			return b;
		}

		public Pnt2D_f normalize()
		{
			return this / (float) length;
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}", x, y) + "}";
		}

		public static Pnt2D_f operator +(Pnt2D_f A, Pnt2D_f B)
		{
			return new Pnt2D_f(A.x + B.x, A.y + B.y);
		}

		public static Pnt2D_f operator -(Pnt2D_f A, Pnt2D_f B)
		{
			return new Pnt2D_f(A.x - B.x, A.y - B.y);
		}

		public static Pnt2D_f operator *(Pnt2D_f A, Pnt2D_f B)
		{
			return new Pnt2D_f(A.x * B.x, A.y * B.y);
		}

		public static Pnt2D_f operator /(Pnt2D_f A, Pnt2D_f B)
		{
			return new Pnt2D_f(A.x / B.x, A.y / B.y);
		}

		public static Pnt2D_f operator *(Pnt2D_f A, float B)
		{
			return new Pnt2D_f(A.x * B, A.y * B);
		}

		public static Pnt2D_f operator /(Pnt2D_f A, float B)
		{
			return new Pnt2D_f(A.x / B, A.y / B);
		}

		public Pnt2D_f rotate_xy(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Pnt2D_f(x * cs - y * sn, y * cs + x * sn);
		}

		public float angle_xy
		{
			get { return (float) Math.Atan2(y, x); }
		}

		public Pnt2D_f rotate_yx(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Pnt2D_f(x * cs + y * sn, y * cs - x * sn);
		}

		public float angle_yx
		{
			get { return (float) Math.Atan2(x, y); }
		}

		public float length
		{
			get { return (float) Math.Sqrt(x * x + y * y); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Pnt3D_f
	{
		public float x;
		public float y;
		public float z;

		public Pnt3D_f(float x, float y, float z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public static implicit operator Pnt3D_i(Pnt3D_f A)
		{
			return new Pnt3D_i((int) A.x, (int) A.y, (int) A.z);
		}

		public static implicit operator Pnt3D_l(Pnt3D_f A)
		{
			return new Pnt3D_l((long) A.x, (long) A.y, (long) A.z);
		}

		public static implicit operator Pnt3D_d(Pnt3D_f A)
		{
			return new Pnt3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public static implicit operator Vec3D_f(Pnt3D_f A)
		{
			return new Vec3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Vec3D_d(Pnt3D_f A)
		{
			return new Vec3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public float dot(Pnt3D_f b)
		{
			return x * b.x + y * b.y + z * b.z;
		}

		Pnt3D_f interpolate(Pnt3D_f b, double q)
		{
			return new Pnt3D_f(
				(float) (x + (b.x - x) * q)
				, (float) (y + (b.y - y) * q)
				, (float) (z + (b.z - z) * q)
			);
		}

		public static Pnt3D_f bezier(Pnt3D_f p1, Pnt3D_f p2, Pnt3D_f p3, float mu)
		{
			float mum1, mum12, mu2;
			Pnt3D_f p;
			mu2 = mu * mu;
			mum1 = 1 - mu;
			mum12 = mum1 * mum1;
			p.x = p1.x * mum12 + 2 * p2.x * mum1 * mu + p3.x * mu2;
			p.y = p1.y * mum12 + 2 * p2.y * mum1 * mu + p3.y * mu2;
			p.z = p1.z * mum12 + 2 * p2.z * mum1 * mu + p3.z * mu2;
			return p;
		}

		public static Pnt3D_f bezier(Pnt3D_f p1, Pnt3D_f p2, Pnt3D_f p3, Pnt3D_f p4, float mu)
		{
			float mum1, mum13, mu3;
			Pnt3D_f p;
			mum1 = 1 - mu;
			mum13 = mum1 * mum1 * mum1;
			mu3 = mu * mu * mu;
			p.x = mum13 * p1.x + 3 * mu * mum1 * mum1 * p2.x + 3 * mu * mu * mum1 * p3.x + mu3 * p4.x;
			p.y = mum13 * p1.y + 3 * mu * mum1 * mum1 * p2.y + 3 * mu * mu * mum1 * p3.y + mu3 * p4.y;
			p.z = mum13 * p1.z + 3 * mu * mum1 * mum1 * p2.z + 3 * mu * mu * mum1 * p3.z + mu3 * p4.z;
			return p;
		}

		public static Pnt3D_f bezier(Pnt3D_f[] p, float mu)
		{
			int n = p.Length - 1;
			if (mu == 1) return p[n];
			if (n == 3) return bezier(p[0], p[1], p[2], p[3], mu);
			else if (n == 2) return bezier(p[0], p[1], p[2], mu);

			int k, kn, nn, nkn;
			float blend, muk, munk;
			Pnt3D_f b = new Pnt3D_f();
			muk = 1;
			munk = (float) Math.Pow(1 - mu, (float) n);
			for (k = 0; k <= n; k++)
			{
				nn = n;
				kn = k;
				nkn = n - k;
				blend = muk * munk;
				muk *= mu;
				munk /= (1 - mu);
				while (nn >= 1)
				{
					blend *= nn;
					nn--;
					if (kn > 1)
					{
						blend /= kn;
						kn--;
					}

					if (nkn > 1)
					{
						blend /= nkn;
						nkn--;
					}
				}

				b.x += p[k].x * blend;
				b.y += p[k].y * blend;
				b.z += p[k].z * blend;
			}

			return b;
		}

		public Pnt3D_f normalize()
		{
			return this / (float) length;
		}

		public static Pnt3D_f normal(Pnt3D_f a, Pnt3D_f b, Pnt3D_f c)
		{
			return (c - b).normalize().cross((b - a).normalize());
		}

		public Pnt3D_f cross(Pnt3D_f b)
		{
			return new Pnt3D_f(y * b.z - b.y * z, z * b.x - b.z * x, x * b.y - b.x * y);
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}, {2}", x, y, z) + "}";
		}

		public static Pnt3D_f operator +(Pnt3D_f A, Pnt3D_f B)
		{
			return new Pnt3D_f(A.x + B.x, A.y + B.y, A.z + B.z);
		}

		public static Pnt3D_f operator -(Pnt3D_f A, Pnt3D_f B)
		{
			return new Pnt3D_f(A.x - B.x, A.y - B.y, A.z - B.z);
		}

		public static Pnt3D_f operator *(Pnt3D_f A, Pnt3D_f B)
		{
			return new Pnt3D_f(A.x * B.x, A.y * B.y, A.z * B.z);
		}

		public static Pnt3D_f operator /(Pnt3D_f A, Pnt3D_f B)
		{
			return new Pnt3D_f(A.x / B.x, A.y / B.y, A.z / B.z);
		}

		public static Pnt3D_f operator *(Pnt3D_f A, float B)
		{
			return new Pnt3D_f(A.x * B, A.y * B, A.z * B);
		}

		public static Pnt3D_f operator /(Pnt3D_f A, float B)
		{
			return new Pnt3D_f(A.x / B, A.y / B, A.z / B);
		}

		public Pnt3D_f rotate_xy(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Pnt3D_f(x * cs - y * sn, y * cs + x * sn, z);
		}

		public float angle_xy
		{
			get { return (float) Math.Atan2(y, x); }
		}

		public Pnt3D_f rotate_yz(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Pnt3D_f(x, y * cs - z * sn, z * cs + y * sn);
		}

		public float angle_yz
		{
			get { return (float) Math.Atan2(z, y); }
		}

		public Pnt3D_f rotate_zx(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Pnt3D_f(x * cs + z * sn, y, z * cs - x * sn);
		}

		public float angle_zx
		{
			get { return (float) Math.Atan2(x, z); }
		}

		public float length
		{
			get { return (float) Math.Sqrt(x * x + y * y + z * z); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Pnt2D_d
	{
		public double x;
		public double y;

		public Pnt2D_d(double x, double y)
		{
			this.x = x;
			this.y = y;
		}

		public static implicit operator Pnt2D_i(Pnt2D_d A)
		{
			return new Pnt2D_i((int) A.x, (int) A.y);
		}

		public static implicit operator Pnt2D_l(Pnt2D_d A)
		{
			return new Pnt2D_l((long) A.x, (long) A.y);
		}

		public static implicit operator Pnt2D_f(Pnt2D_d A)
		{
			return new Pnt2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Vec2D_f(Pnt2D_d A)
		{
			return new Vec2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Vec2D_d(Pnt2D_d A)
		{
			return new Vec2D_d((double) A.x, (double) A.y);
		}

		public double dot(Pnt2D_d b)
		{
			return x * b.x + y * b.y;
		}

		Pnt2D_d interpolate(Pnt2D_d b, double q)
		{
			return new Pnt2D_d(
				(double) (x + (b.x - x) * q)
				, (double) (y + (b.y - y) * q)
			);
		}

		public static Pnt2D_d bezier(Pnt2D_d p1, Pnt2D_d p2, Pnt2D_d p3, double mu)
		{
			double mum1, mum12, mu2;
			Pnt2D_d p;
			mu2 = mu * mu;
			mum1 = 1 - mu;
			mum12 = mum1 * mum1;
			p.x = p1.x * mum12 + 2 * p2.x * mum1 * mu + p3.x * mu2;
			p.y = p1.y * mum12 + 2 * p2.y * mum1 * mu + p3.y * mu2;
			return p;
		}

		public static Pnt2D_d bezier(Pnt2D_d p1, Pnt2D_d p2, Pnt2D_d p3, Pnt2D_d p4, double mu)
		{
			double mum1, mum13, mu3;
			Pnt2D_d p;
			mum1 = 1 - mu;
			mum13 = mum1 * mum1 * mum1;
			mu3 = mu * mu * mu;
			p.x = mum13 * p1.x + 3 * mu * mum1 * mum1 * p2.x + 3 * mu * mu * mum1 * p3.x + mu3 * p4.x;
			p.y = mum13 * p1.y + 3 * mu * mum1 * mum1 * p2.y + 3 * mu * mu * mum1 * p3.y + mu3 * p4.y;
			return p;
		}

		public static Pnt2D_d bezier(Pnt2D_d[] p, double mu)
		{
			int n = p.Length - 1;
			if (mu == 1) return p[n];
			if (n == 3) return bezier(p[0], p[1], p[2], p[3], mu);
			else if (n == 2) return bezier(p[0], p[1], p[2], mu);

			int k, kn, nn, nkn;
			double blend, muk, munk;
			Pnt2D_d b = new Pnt2D_d();
			muk = 1;
			munk = (double) Math.Pow(1 - mu, (double) n);
			for (k = 0; k <= n; k++)
			{
				nn = n;
				kn = k;
				nkn = n - k;
				blend = muk * munk;
				muk *= mu;
				munk /= (1 - mu);
				while (nn >= 1)
				{
					blend *= nn;
					nn--;
					if (kn > 1)
					{
						blend /= kn;
						kn--;
					}

					if (nkn > 1)
					{
						blend /= nkn;
						nkn--;
					}
				}

				b.x += p[k].x * blend;
				b.y += p[k].y * blend;
			}

			return b;
		}

		public Pnt2D_d normalize()
		{
			return this / (double) length;
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}", x, y) + "}";
		}

		public static Pnt2D_d operator +(Pnt2D_d A, Pnt2D_d B)
		{
			return new Pnt2D_d(A.x + B.x, A.y + B.y);
		}

		public static Pnt2D_d operator -(Pnt2D_d A, Pnt2D_d B)
		{
			return new Pnt2D_d(A.x - B.x, A.y - B.y);
		}

		public static Pnt2D_d operator *(Pnt2D_d A, Pnt2D_d B)
		{
			return new Pnt2D_d(A.x * B.x, A.y * B.y);
		}

		public static Pnt2D_d operator /(Pnt2D_d A, Pnt2D_d B)
		{
			return new Pnt2D_d(A.x / B.x, A.y / B.y);
		}

		public static Pnt2D_d operator *(Pnt2D_d A, double B)
		{
			return new Pnt2D_d(A.x * B, A.y * B);
		}

		public static Pnt2D_d operator /(Pnt2D_d A, double B)
		{
			return new Pnt2D_d(A.x / B, A.y / B);
		}

		public Pnt2D_d rotate_xy(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Pnt2D_d(x * cs - y * sn, y * cs + x * sn);
		}

		public double angle_xy
		{
			get { return (double) Math.Atan2(y, x); }
		}

		public Pnt2D_d rotate_yx(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Pnt2D_d(x * cs + y * sn, y * cs - x * sn);
		}

		public double angle_yx
		{
			get { return (double) Math.Atan2(x, y); }
		}

		public double length
		{
			get { return (double) Math.Sqrt(x * x + y * y); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Pnt3D_d
	{
		public double x;
		public double y;
		public double z;

		public Pnt3D_d(double x, double y, double z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public static implicit operator Pnt3D_i(Pnt3D_d A)
		{
			return new Pnt3D_i((int) A.x, (int) A.y, (int) A.z);
		}

		public static implicit operator Pnt3D_l(Pnt3D_d A)
		{
			return new Pnt3D_l((long) A.x, (long) A.y, (long) A.z);
		}

		public static implicit operator Pnt3D_f(Pnt3D_d A)
		{
			return new Pnt3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Vec3D_f(Pnt3D_d A)
		{
			return new Vec3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Vec3D_d(Pnt3D_d A)
		{
			return new Vec3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public double dot(Pnt3D_d b)
		{
			return x * b.x + y * b.y + z * b.z;
		}

		Pnt3D_d interpolate(Pnt3D_d b, double q)
		{
			return new Pnt3D_d(
				(double) (x + (b.x - x) * q)
				, (double) (y + (b.y - y) * q)
				, (double) (z + (b.z - z) * q)
			);
		}

		public static Pnt3D_d bezier(Pnt3D_d p1, Pnt3D_d p2, Pnt3D_d p3, double mu)
		{
			double mum1, mum12, mu2;
			Pnt3D_d p;
			mu2 = mu * mu;
			mum1 = 1 - mu;
			mum12 = mum1 * mum1;
			p.x = p1.x * mum12 + 2 * p2.x * mum1 * mu + p3.x * mu2;
			p.y = p1.y * mum12 + 2 * p2.y * mum1 * mu + p3.y * mu2;
			p.z = p1.z * mum12 + 2 * p2.z * mum1 * mu + p3.z * mu2;
			return p;
		}

		public static Pnt3D_d bezier(Pnt3D_d p1, Pnt3D_d p2, Pnt3D_d p3, Pnt3D_d p4, double mu)
		{
			double mum1, mum13, mu3;
			Pnt3D_d p;
			mum1 = 1 - mu;
			mum13 = mum1 * mum1 * mum1;
			mu3 = mu * mu * mu;
			p.x = mum13 * p1.x + 3 * mu * mum1 * mum1 * p2.x + 3 * mu * mu * mum1 * p3.x + mu3 * p4.x;
			p.y = mum13 * p1.y + 3 * mu * mum1 * mum1 * p2.y + 3 * mu * mu * mum1 * p3.y + mu3 * p4.y;
			p.z = mum13 * p1.z + 3 * mu * mum1 * mum1 * p2.z + 3 * mu * mu * mum1 * p3.z + mu3 * p4.z;
			return p;
		}

		public static Pnt3D_d bezier(Pnt3D_d[] p, double mu)
		{
			int n = p.Length - 1;
			if (mu == 1) return p[n];
			if (n == 3) return bezier(p[0], p[1], p[2], p[3], mu);
			else if (n == 2) return bezier(p[0], p[1], p[2], mu);

			int k, kn, nn, nkn;
			double blend, muk, munk;
			Pnt3D_d b = new Pnt3D_d();
			muk = 1;
			munk = (double) Math.Pow(1 - mu, (double) n);
			for (k = 0; k <= n; k++)
			{
				nn = n;
				kn = k;
				nkn = n - k;
				blend = muk * munk;
				muk *= mu;
				munk /= (1 - mu);
				while (nn >= 1)
				{
					blend *= nn;
					nn--;
					if (kn > 1)
					{
						blend /= kn;
						kn--;
					}

					if (nkn > 1)
					{
						blend /= nkn;
						nkn--;
					}
				}

				b.x += p[k].x * blend;
				b.y += p[k].y * blend;
				b.z += p[k].z * blend;
			}

			return b;
		}

		public Pnt3D_d normalize()
		{
			return this / (double) length;
		}

		public static Pnt3D_d normal(Pnt3D_d a, Pnt3D_d b, Pnt3D_d c)
		{
			return (c - b).normalize().cross((b - a).normalize());
		}

		public Pnt3D_d cross(Pnt3D_d b)
		{
			return new Pnt3D_d(y * b.z - b.y * z, z * b.x - b.z * x, x * b.y - b.x * y);
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}, {2}", x, y, z) + "}";
		}

		public static Pnt3D_d operator +(Pnt3D_d A, Pnt3D_d B)
		{
			return new Pnt3D_d(A.x + B.x, A.y + B.y, A.z + B.z);
		}

		public static Pnt3D_d operator -(Pnt3D_d A, Pnt3D_d B)
		{
			return new Pnt3D_d(A.x - B.x, A.y - B.y, A.z - B.z);
		}

		public static Pnt3D_d operator *(Pnt3D_d A, Pnt3D_d B)
		{
			return new Pnt3D_d(A.x * B.x, A.y * B.y, A.z * B.z);
		}

		public static Pnt3D_d operator /(Pnt3D_d A, Pnt3D_d B)
		{
			return new Pnt3D_d(A.x / B.x, A.y / B.y, A.z / B.z);
		}

		public static Pnt3D_d operator *(Pnt3D_d A, double B)
		{
			return new Pnt3D_d(A.x * B, A.y * B, A.z * B);
		}

		public static Pnt3D_d operator /(Pnt3D_d A, double B)
		{
			return new Pnt3D_d(A.x / B, A.y / B, A.z / B);
		}

		public Pnt3D_d rotate_xy(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Pnt3D_d(x * cs - y * sn, y * cs + x * sn, z);
		}

		public double angle_xy
		{
			get { return (double) Math.Atan2(y, x); }
		}

		public Pnt3D_d rotate_yz(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Pnt3D_d(x, y * cs - z * sn, z * cs + y * sn);
		}

		public double angle_yz
		{
			get { return (double) Math.Atan2(z, y); }
		}

		public Pnt3D_d rotate_zx(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Pnt3D_d(x * cs + z * sn, y, z * cs - x * sn);
		}

		public double angle_zx
		{
			get { return (double) Math.Atan2(x, z); }
		}

		public double length
		{
			get { return (double) Math.Sqrt(x * x + y * y + z * z); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Vec2D_f
	{
		public float x;
		public float y;
		public float w;

		public Vec2D_f(float x, float y)
		{
			this.x = x;
			this.y = y;
			this.w = 1;
		}

		public Vec2D_f(float x, float y, float w)
		{
			this.x = x;
			this.y = y;
			this.w = w;
		}

		public static implicit operator Pnt2D_i(Vec2D_f A)
		{
			return new Pnt2D_i((int) A.x, (int) A.y);
		}

		public static implicit operator Pnt2D_l(Vec2D_f A)
		{
			return new Pnt2D_l((long) A.x, (long) A.y);
		}

		public static implicit operator Pnt2D_f(Vec2D_f A)
		{
			return new Pnt2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Pnt2D_d(Vec2D_f A)
		{
			return new Pnt2D_d((double) A.x, (double) A.y);
		}

		public static implicit operator Vec2D_d(Vec2D_f A)
		{
			return new Vec2D_d((double) A.x, (double) A.y, (double) A.w);
		}

		public float dot(Vec2D_f b)
		{
			return x * b.x + y * b.y;
		}

		Vec2D_f interpolate(Vec2D_f b, double q)
		{
			return new Vec2D_f(
				(float) (x + (b.x - x) * q)
				, (float) (y + (b.y - y) * q)
				, w
			);
		}

		public static Vec2D_f bezier(Vec2D_f p1, Vec2D_f p2, Vec2D_f p3, float mu)
		{
			float mum1, mum12, mu2;
			Vec2D_f p;
			mu2 = mu * mu;
			mum1 = 1 - mu;
			mum12 = mum1 * mum1;
			p.x = p1.x * mum12 + 2 * p2.x * mum1 * mu + p3.x * mu2;
			p.y = p1.y * mum12 + 2 * p2.y * mum1 * mu + p3.y * mu2;
			p.w = p1.w;
			return p;
		}

		public static Vec2D_f bezier(Vec2D_f p1, Vec2D_f p2, Vec2D_f p3, Vec2D_f p4, float mu)
		{
			float mum1, mum13, mu3;
			Vec2D_f p;
			mum1 = 1 - mu;
			mum13 = mum1 * mum1 * mum1;
			mu3 = mu * mu * mu;
			p.x = mum13 * p1.x + 3 * mu * mum1 * mum1 * p2.x + 3 * mu * mu * mum1 * p3.x + mu3 * p4.x;
			p.y = mum13 * p1.y + 3 * mu * mum1 * mum1 * p2.y + 3 * mu * mu * mum1 * p3.y + mu3 * p4.y;
			p.w = p1.w;
			return p;
		}

		public static Vec2D_f bezier(Vec2D_f[] p, float mu)
		{
			int n = p.Length - 1;
			if (mu == 1) return p[n];
			if (n == 3) return bezier(p[0], p[1], p[2], p[3], mu);
			else if (n == 2) return bezier(p[0], p[1], p[2], mu);

			int k, kn, nn, nkn;
			float blend, muk, munk;
			Vec2D_f b = new Vec2D_f();
			muk = 1;
			munk = (float) Math.Pow(1 - mu, (float) n);
			for (k = 0; k <= n; k++)
			{
				nn = n;
				kn = k;
				nkn = n - k;
				blend = muk * munk;
				muk *= mu;
				munk /= (1 - mu);
				while (nn >= 1)
				{
					blend *= nn;
					nn--;
					if (kn > 1)
					{
						blend /= kn;
						kn--;
					}

					if (nkn > 1)
					{
						blend /= nkn;
						nkn--;
					}
				}

				b.x += p[k].x * blend;
				b.y += p[k].y * blend;
			}

			return b;
		}

		public Vec2D_f normalize()
		{
			return this / (float) length;
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}, {2}", x, y, w) + "}";
		}

		public static Vec2D_f operator +(Vec2D_f A, Vec2D_f B)
		{
			return new Vec2D_f(A.x + B.x, A.y + B.y, A.w);
		}

		public static Vec2D_f operator -(Vec2D_f A, Vec2D_f B)
		{
			return new Vec2D_f(A.x - B.x, A.y - B.y, A.w);
		}

		public static Vec2D_f operator *(Vec2D_f A, Vec2D_f B)
		{
			return new Vec2D_f(A.x * B.x, A.y * B.y, A.w);
		}

		public static Vec2D_f operator /(Vec2D_f A, Vec2D_f B)
		{
			return new Vec2D_f(A.x / B.x, A.y / B.y, A.w);
		}

		public static Vec2D_f operator *(Vec2D_f A, float B)
		{
			return new Vec2D_f(A.x * B, A.y * B, A.w);
		}

		public static Vec2D_f operator /(Vec2D_f A, float B)
		{
			return new Vec2D_f(A.x / B, A.y / B, A.w);
		}

		public Vec2D_f rotate_xy(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Vec2D_f(x * cs - y * sn, y * cs + x * sn, w);
		}

		public float angle_xy
		{
			get { return (float) Math.Atan2(y, x); }
		}

		public Vec2D_f rotate_yx(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Vec2D_f(x * cs + y * sn, y * cs - x * sn, w);
		}

		public float angle_yx
		{
			get { return (float) Math.Atan2(x, y); }
		}

		public float length
		{
			get { return (float) Math.Sqrt(x * x + y * y); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Vec3D_f
	{
		public float x;
		public float y;
		public float z;
		public float w;

		public Vec3D_f(float x, float y, float z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = 1;
		}

		public Vec3D_f(float x, float y, float z, float w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public static implicit operator Pnt3D_i(Vec3D_f A)
		{
			return new Pnt3D_i((int) A.x, (int) A.y, (int) A.z);
		}

		public static implicit operator Pnt3D_l(Vec3D_f A)
		{
			return new Pnt3D_l((long) A.x, (long) A.y, (long) A.z);
		}

		public static implicit operator Pnt3D_f(Vec3D_f A)
		{
			return new Pnt3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Pnt3D_d(Vec3D_f A)
		{
			return new Pnt3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public static implicit operator Vec3D_d(Vec3D_f A)
		{
			return new Vec3D_d((double) A.x, (double) A.y, (double) A.z, (double) A.w);
		}

		public float dot(Vec3D_f b)
		{
			return x * b.x + y * b.y + z * b.z;
		}

		Vec3D_f interpolate(Vec3D_f b, double q)
		{
			return new Vec3D_f(
				(float) (x + (b.x - x) * q)
				, (float) (y + (b.y - y) * q)
				, (float) (z + (b.z - z) * q)
				, w
			);
		}

		public static Vec3D_f bezier(Vec3D_f p1, Vec3D_f p2, Vec3D_f p3, float mu)
		{
			float mum1, mum12, mu2;
			Vec3D_f p;
			mu2 = mu * mu;
			mum1 = 1 - mu;
			mum12 = mum1 * mum1;
			p.x = p1.x * mum12 + 2 * p2.x * mum1 * mu + p3.x * mu2;
			p.y = p1.y * mum12 + 2 * p2.y * mum1 * mu + p3.y * mu2;
			p.z = p1.z * mum12 + 2 * p2.z * mum1 * mu + p3.z * mu2;
			p.w = p1.w;
			return p;
		}

		public static Vec3D_f bezier(Vec3D_f p1, Vec3D_f p2, Vec3D_f p3, Vec3D_f p4, float mu)
		{
			float mum1, mum13, mu3;
			Vec3D_f p;
			mum1 = 1 - mu;
			mum13 = mum1 * mum1 * mum1;
			mu3 = mu * mu * mu;
			p.x = mum13 * p1.x + 3 * mu * mum1 * mum1 * p2.x + 3 * mu * mu * mum1 * p3.x + mu3 * p4.x;
			p.y = mum13 * p1.y + 3 * mu * mum1 * mum1 * p2.y + 3 * mu * mu * mum1 * p3.y + mu3 * p4.y;
			p.z = mum13 * p1.z + 3 * mu * mum1 * mum1 * p2.z + 3 * mu * mu * mum1 * p3.z + mu3 * p4.z;
			p.w = p1.w;
			return p;
		}

		public static Vec3D_f bezier(Vec3D_f[] p, float mu)
		{
			int n = p.Length - 1;
			if (mu == 1) return p[n];
			if (n == 3) return bezier(p[0], p[1], p[2], p[3], mu);
			else if (n == 2) return bezier(p[0], p[1], p[2], mu);

			int k, kn, nn, nkn;
			float blend, muk, munk;
			Vec3D_f b = new Vec3D_f();
			muk = 1;
			munk = (float) Math.Pow(1 - mu, (float) n);
			for (k = 0; k <= n; k++)
			{
				nn = n;
				kn = k;
				nkn = n - k;
				blend = muk * munk;
				muk *= mu;
				munk /= (1 - mu);
				while (nn >= 1)
				{
					blend *= nn;
					nn--;
					if (kn > 1)
					{
						blend /= kn;
						kn--;
					}

					if (nkn > 1)
					{
						blend /= nkn;
						nkn--;
					}
				}

				b.x += p[k].x * blend;
				b.y += p[k].y * blend;
				b.z += p[k].z * blend;
			}

			return b;
		}

		public Vec3D_f normalize()
		{
			return this / (float) length;
		}

		public static Vec3D_f normal(Vec3D_f a, Vec3D_f b, Vec3D_f c)
		{
			return (c - b).normalize().cross((b - a).normalize());
		}

		public Vec3D_f cross(Vec3D_f b)
		{
			return new Vec3D_f(y * b.z - b.y * z, z * b.x - b.z * x, x * b.y - b.x * y, w);
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}, {2}, {3}", x, y, z, w) + "}";
		}

		public static Vec3D_f operator +(Vec3D_f A, Vec3D_f B)
		{
			return new Vec3D_f(A.x + B.x, A.y + B.y, A.z + B.z, A.w);
		}

		public static Vec3D_f operator -(Vec3D_f A, Vec3D_f B)
		{
			return new Vec3D_f(A.x - B.x, A.y - B.y, A.z - B.z, A.w);
		}

		public static Vec3D_f operator *(Vec3D_f A, Vec3D_f B)
		{
			return new Vec3D_f(A.x * B.x, A.y * B.y, A.z * B.z, A.w);
		}

		public static Vec3D_f operator /(Vec3D_f A, Vec3D_f B)
		{
			return new Vec3D_f(A.x / B.x, A.y / B.y, A.z / B.z, A.w);
		}

		public static Vec3D_f operator *(Vec3D_f A, float B)
		{
			return new Vec3D_f(A.x * B, A.y * B, A.z * B, A.w);
		}

		public static Vec3D_f operator /(Vec3D_f A, float B)
		{
			return new Vec3D_f(A.x / B, A.y / B, A.z / B, A.w);
		}

		public Vec3D_f rotate_xy(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Vec3D_f(x * cs - y * sn, y * cs + x * sn, z, w);
		}

		public float angle_xy
		{
			get { return (float) Math.Atan2(y, x); }
		}

		public Vec3D_f rotate_yz(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Vec3D_f(x, y * cs - z * sn, z * cs + y * sn, w);
		}

		public float angle_yz
		{
			get { return (float) Math.Atan2(z, y); }
		}

		public Vec3D_f rotate_zx(float th)
		{
			float sn = (float) Math.Sin(th);
			float cs = (float) Math.Cos(th);
			return new Vec3D_f(x * cs + z * sn, y, z * cs - x * sn, w);
		}

		public float angle_zx
		{
			get { return (float) Math.Atan2(x, z); }
		}

		public float length
		{
			get { return (float) Math.Sqrt(x * x + y * y + z * z); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Vec2D_d
	{
		public double x;
		public double y;
		public double w;

		public Vec2D_d(double x, double y)
		{
			this.x = x;
			this.y = y;
			this.w = 1;
		}

		public Vec2D_d(double x, double y, double w)
		{
			this.x = x;
			this.y = y;
			this.w = w;
		}

		public static implicit operator Pnt2D_i(Vec2D_d A)
		{
			return new Pnt2D_i((int) A.x, (int) A.y);
		}

		public static implicit operator Pnt2D_l(Vec2D_d A)
		{
			return new Pnt2D_l((long) A.x, (long) A.y);
		}

		public static implicit operator Pnt2D_f(Vec2D_d A)
		{
			return new Pnt2D_f((float) A.x, (float) A.y);
		}

		public static implicit operator Pnt2D_d(Vec2D_d A)
		{
			return new Pnt2D_d((double) A.x, (double) A.y);
		}

		public static implicit operator Vec2D_f(Vec2D_d A)
		{
			return new Vec2D_f((float) A.x, (float) A.y, (float) A.w);
		}

		public double dot(Vec2D_d b)
		{
			return x * b.x + y * b.y;
		}

		Vec2D_d interpolate(Vec2D_d b, double q)
		{
			return new Vec2D_d(
				(double) (x + (b.x - x) * q)
				, (double) (y + (b.y - y) * q)
				, w
			);
		}

		public static Vec2D_d bezier(Vec2D_d p1, Vec2D_d p2, Vec2D_d p3, double mu)
		{
			double mum1, mum12, mu2;
			Vec2D_d p;
			mu2 = mu * mu;
			mum1 = 1 - mu;
			mum12 = mum1 * mum1;
			p.x = p1.x * mum12 + 2 * p2.x * mum1 * mu + p3.x * mu2;
			p.y = p1.y * mum12 + 2 * p2.y * mum1 * mu + p3.y * mu2;
			p.w = p1.w;
			return p;
		}

		public static Vec2D_d bezier(Vec2D_d p1, Vec2D_d p2, Vec2D_d p3, Vec2D_d p4, double mu)
		{
			double mum1, mum13, mu3;
			Vec2D_d p;
			mum1 = 1 - mu;
			mum13 = mum1 * mum1 * mum1;
			mu3 = mu * mu * mu;
			p.x = mum13 * p1.x + 3 * mu * mum1 * mum1 * p2.x + 3 * mu * mu * mum1 * p3.x + mu3 * p4.x;
			p.y = mum13 * p1.y + 3 * mu * mum1 * mum1 * p2.y + 3 * mu * mu * mum1 * p3.y + mu3 * p4.y;
			p.w = p1.w;
			return p;
		}

		public static Vec2D_d bezier(Vec2D_d[] p, double mu)
		{
			int n = p.Length - 1;
			if (mu == 1) return p[n];
			if (n == 3) return bezier(p[0], p[1], p[2], p[3], mu);
			else if (n == 2) return bezier(p[0], p[1], p[2], mu);

			int k, kn, nn, nkn;
			double blend, muk, munk;
			Vec2D_d b = new Vec2D_d();
			muk = 1;
			munk = (double) Math.Pow(1 - mu, (double) n);
			for (k = 0; k <= n; k++)
			{
				nn = n;
				kn = k;
				nkn = n - k;
				blend = muk * munk;
				muk *= mu;
				munk /= (1 - mu);
				while (nn >= 1)
				{
					blend *= nn;
					nn--;
					if (kn > 1)
					{
						blend /= kn;
						kn--;
					}

					if (nkn > 1)
					{
						blend /= nkn;
						nkn--;
					}
				}

				b.x += p[k].x * blend;
				b.y += p[k].y * blend;
			}

			return b;
		}

		public Vec2D_d normalize()
		{
			return this / (double) length;
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}, {2}", x, y, w) + "}";
		}

		public static Vec2D_d operator +(Vec2D_d A, Vec2D_d B)
		{
			return new Vec2D_d(A.x + B.x, A.y + B.y, A.w);
		}

		public static Vec2D_d operator -(Vec2D_d A, Vec2D_d B)
		{
			return new Vec2D_d(A.x - B.x, A.y - B.y, A.w);
		}

		public static Vec2D_d operator *(Vec2D_d A, Vec2D_d B)
		{
			return new Vec2D_d(A.x * B.x, A.y * B.y, A.w);
		}

		public static Vec2D_d operator /(Vec2D_d A, Vec2D_d B)
		{
			return new Vec2D_d(A.x / B.x, A.y / B.y, A.w);
		}

		public static Vec2D_d operator *(Vec2D_d A, double B)
		{
			return new Vec2D_d(A.x * B, A.y * B, A.w);
		}

		public static Vec2D_d operator /(Vec2D_d A, double B)
		{
			return new Vec2D_d(A.x / B, A.y / B, A.w);
		}

		public Vec2D_d rotate_xy(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Vec2D_d(x * cs - y * sn, y * cs + x * sn, w);
		}

		public double angle_xy
		{
			get { return (double) Math.Atan2(y, x); }
		}

		public Vec2D_d rotate_yx(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Vec2D_d(x * cs + y * sn, y * cs - x * sn, w);
		}

		public double angle_yx
		{
			get { return (double) Math.Atan2(x, y); }
		}

		public double length
		{
			get { return (double) Math.Sqrt(x * x + y * y); }
		}
	}

	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Vec3D_d
	{
		public double x;
		public double y;
		public double z;
		public double w;

		public Vec3D_d(double x, double y, double z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = 1;
		}

		public Vec3D_d(double x, double y, double z, double w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public static implicit operator Pnt3D_i(Vec3D_d A)
		{
			return new Pnt3D_i((int) A.x, (int) A.y, (int) A.z);
		}

		public static implicit operator Pnt3D_l(Vec3D_d A)
		{
			return new Pnt3D_l((long) A.x, (long) A.y, (long) A.z);
		}

		public static implicit operator Pnt3D_f(Vec3D_d A)
		{
			return new Pnt3D_f((float) A.x, (float) A.y, (float) A.z);
		}

		public static implicit operator Pnt3D_d(Vec3D_d A)
		{
			return new Pnt3D_d((double) A.x, (double) A.y, (double) A.z);
		}

		public static implicit operator Vec3D_f(Vec3D_d A)
		{
			return new Vec3D_f((float) A.x, (float) A.y, (float) A.z, (float) A.w);
		}

		public double dot(Vec3D_d b)
		{
			return x * b.x + y * b.y + z * b.z;
		}

		Vec3D_d interpolate(Vec3D_d b, double q)
		{
			return new Vec3D_d(
				(double) (x + (b.x - x) * q)
				, (double) (y + (b.y - y) * q)
				, (double) (z + (b.z - z) * q)
				, w
			);
		}

		public static Vec3D_d bezier(Vec3D_d p1, Vec3D_d p2, Vec3D_d p3, double mu)
		{
			double mum1, mum12, mu2;
			Vec3D_d p;
			mu2 = mu * mu;
			mum1 = 1 - mu;
			mum12 = mum1 * mum1;
			p.x = p1.x * mum12 + 2 * p2.x * mum1 * mu + p3.x * mu2;
			p.y = p1.y * mum12 + 2 * p2.y * mum1 * mu + p3.y * mu2;
			p.z = p1.z * mum12 + 2 * p2.z * mum1 * mu + p3.z * mu2;
			p.w = p1.w;
			return p;
		}

		public static Vec3D_d bezier(Vec3D_d p1, Vec3D_d p2, Vec3D_d p3, Vec3D_d p4, double mu)
		{
			double mum1, mum13, mu3;
			Vec3D_d p;
			mum1 = 1 - mu;
			mum13 = mum1 * mum1 * mum1;
			mu3 = mu * mu * mu;
			p.x = mum13 * p1.x + 3 * mu * mum1 * mum1 * p2.x + 3 * mu * mu * mum1 * p3.x + mu3 * p4.x;
			p.y = mum13 * p1.y + 3 * mu * mum1 * mum1 * p2.y + 3 * mu * mu * mum1 * p3.y + mu3 * p4.y;
			p.z = mum13 * p1.z + 3 * mu * mum1 * mum1 * p2.z + 3 * mu * mu * mum1 * p3.z + mu3 * p4.z;
			p.w = p1.w;
			return p;
		}

		public static Vec3D_d bezier(Vec3D_d[] p, double mu)
		{
			int n = p.Length - 1;
			if (mu == 1) return p[n];
			if (n == 3) return bezier(p[0], p[1], p[2], p[3], mu);
			else if (n == 2) return bezier(p[0], p[1], p[2], mu);

			int k, kn, nn, nkn;
			double blend, muk, munk;
			Vec3D_d b = new Vec3D_d();
			muk = 1;
			munk = (double) Math.Pow(1 - mu, (double) n);
			for (k = 0; k <= n; k++)
			{
				nn = n;
				kn = k;
				nkn = n - k;
				blend = muk * munk;
				muk *= mu;
				munk /= (1 - mu);
				while (nn >= 1)
				{
					blend *= nn;
					nn--;
					if (kn > 1)
					{
						blend /= kn;
						kn--;
					}

					if (nkn > 1)
					{
						blend /= nkn;
						nkn--;
					}
				}

				b.x += p[k].x * blend;
				b.y += p[k].y * blend;
				b.z += p[k].z * blend;
			}

			return b;
		}

		public Vec3D_d normalize()
		{
			return this / (double) length;
		}

		public static Vec3D_d normal(Vec3D_d a, Vec3D_d b, Vec3D_d c)
		{
			return (c - b).normalize().cross((b - a).normalize());
		}

		public Vec3D_d cross(Vec3D_d b)
		{
			return new Vec3D_d(y * b.z - b.y * z, z * b.x - b.z * x, x * b.y - b.x * y, w);
		}

		public override String ToString()
		{
			return "{" + String.Format("{0}, {1}, {2}, {3}", x, y, z, w) + "}";
		}

		public static Vec3D_d operator +(Vec3D_d A, Vec3D_d B)
		{
			return new Vec3D_d(A.x + B.x, A.y + B.y, A.z + B.z, A.w);
		}

		public static Vec3D_d operator -(Vec3D_d A, Vec3D_d B)
		{
			return new Vec3D_d(A.x - B.x, A.y - B.y, A.z - B.z, A.w);
		}

		public static Vec3D_d operator *(Vec3D_d A, Vec3D_d B)
		{
			return new Vec3D_d(A.x * B.x, A.y * B.y, A.z * B.z, A.w);
		}

		public static Vec3D_d operator /(Vec3D_d A, Vec3D_d B)
		{
			return new Vec3D_d(A.x / B.x, A.y / B.y, A.z / B.z, A.w);
		}

		public static Vec3D_d operator *(Vec3D_d A, double B)
		{
			return new Vec3D_d(A.x * B, A.y * B, A.z * B, A.w);
		}

		public static Vec3D_d operator /(Vec3D_d A, double B)
		{
			return new Vec3D_d(A.x / B, A.y / B, A.z / B, A.w);
		}

		public Vec3D_d rotate_xy(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Vec3D_d(x * cs - y * sn, y * cs + x * sn, z, w);
		}

		public double angle_xy
		{
			get { return (double) Math.Atan2(y, x); }
		}

		public Vec3D_d rotate_yz(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Vec3D_d(x, y * cs - z * sn, z * cs + y * sn, w);
		}

		public double angle_yz
		{
			get { return (double) Math.Atan2(z, y); }
		}

		public Vec3D_d rotate_zx(double th)
		{
			double sn = (double) Math.Sin(th);
			double cs = (double) Math.Cos(th);
			return new Vec3D_d(x * cs + z * sn, y, z * cs - x * sn, w);
		}

		public double angle_zx
		{
			get { return (double) Math.Atan2(x, z); }
		}

		public double length
		{
			get { return (double) Math.Sqrt(x * x + y * y + z * z); }
		}
	}
}