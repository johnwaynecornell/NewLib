// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

// ─── Matrix field naming convention ─────────────────────────────────────────
//
//  Fields are named  _C_R  where C = column index, R = row index (0-based).
//  This is column-major order, matching OpenGL convention.
//
//  For a 3×3 matrix (Mat2D_*) the layout is:
//    col 0: _0_0 _0_1 _0_2
//    col 1: _1_0 _1_1 _1_2
//    col 2: _2_0 _2_1 _2_2
//
//  For a 4×4 matrix (Mat3D_*) the layout extends analogously to _3_*.
//
//  ToStringColumnMajor() (the default ToString) prints each column as a group:
//    { {col0_row0, col0_row1, col0_row2}, {col1...}, {col2...} }
//  ToStringRowMajor() prints each row as a group.
//
//  Mat2D_* operates on Vec2D_* (homogeneous 2-D vectors with w).
//  Mat3D_* operates on Vec3D_* (homogeneous 3-D vectors with w).

using System;
using System.Runtime.InteropServices;

namespace NewLib
{
	/// <summary>
	/// 3×3 single-precision matrix for 2-D homogeneous transformations.
	/// Fields are named <c>_C_R</c> (column, row) in column-major order to match OpenGL conventions.
	/// Transforms <see cref="Vec2D_f"/> via <c>matrix * vector</c>.
	/// </summary>
	/// <remarks>
	/// Factory methods: <see cref="Identity"/>, <see cref="translate"/>, <see cref="scale"/>, <see cref="rotate_xy"/>.
	/// Use <see cref="Inverse"/> to invert and <see cref="transpose"/> to transpose.
	/// <see cref="ToString"/> defaults to column-major grouping; use <see cref="ToStringRowMajor"/> for row-major.
	/// </remarks>
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Mat2D_f
	{
		public float _0_0;
		public float _0_1;
		public float _0_2;
		public float _1_0;
		public float _1_1;
		public float _1_2;
		public float _2_0;
		public float _2_1;
		public float _2_2;

		public static Mat2D_f Identity = initIdentity();

		public static Mat2D_f initIdentity()
		{
			Mat2D_f C = new Mat2D_f();
			C._0_0 = 1;
			C._1_0 = 0;
			C._2_0 = 0;
			C._0_1 = 0;
			C._1_1 = 1;
			C._2_1 = 0;
			C._0_2 = 0;
			C._1_2 = 0;
			C._2_2 = 1;
			return C;
		}

		public Mat2D_f transpose()
		{
			Mat2D_f R = new Mat2D_f();
			R._0_0 = _0_0;
			R._0_1 = _1_0;
			R._0_2 = _2_0;
			R._1_0 = _0_1;
			R._1_1 = _1_1;
			R._1_2 = _2_1;
			R._2_0 = _0_2;
			R._2_1 = _1_2;
			R._2_2 = _2_2;
			return R;
		}

		public static Mat2D_f operator *(Mat2D_f A, Mat2D_f B)
		{
			Mat2D_f C = new Mat2D_f();
			C._0_0 = A._0_0 * B._0_0 + A._1_0 * B._0_1 + A._2_0 * B._0_2;
			C._1_0 = A._0_0 * B._1_0 + A._1_0 * B._1_1 + A._2_0 * B._1_2;
			C._2_0 = A._0_0 * B._2_0 + A._1_0 * B._2_1 + A._2_0 * B._2_2;
			C._0_1 = A._0_1 * B._0_0 + A._1_1 * B._0_1 + A._2_1 * B._0_2;
			C._1_1 = A._0_1 * B._1_0 + A._1_1 * B._1_1 + A._2_1 * B._1_2;
			C._2_1 = A._0_1 * B._2_0 + A._1_1 * B._2_1 + A._2_1 * B._2_2;
			C._0_2 = A._0_2 * B._0_0 + A._1_2 * B._0_1 + A._2_2 * B._0_2;
			C._1_2 = A._0_2 * B._1_0 + A._1_2 * B._1_1 + A._2_2 * B._1_2;
			C._2_2 = A._0_2 * B._2_0 + A._1_2 * B._2_1 + A._2_2 * B._2_2;
			return C;
		}

		public static Vec2D_f operator *(Mat2D_f A, Vec2D_f B)
		{
			Vec2D_f C = new Vec2D_f();
			C.x = A._0_0 * B.x + A._1_0 * B.y + A._2_0 * B.w;
			C.y = A._0_1 * B.x + A._1_1 * B.y + A._2_1 * B.w;
			C.w = A._0_2 * B.x + A._1_2 * B.y + A._2_2 * B.w;
			return C;
		}

		public static Mat2D_f translate(float x, float y)
		{
			Mat2D_f R = new Mat2D_f();
			R._0_0 = 1;
			R._0_1 = 0;
			R._0_2 = 0;
			R._1_0 = 0;
			R._1_1 = 1;
			R._1_2 = 0;
			R._2_0 = x;
			R._2_1 = y;
			R._2_2 = 1;
			return R;
		}

		public static Mat2D_f scale(float x, float y)
		{
			Mat2D_f R = new Mat2D_f();
			R._0_0 = x;
			R._0_1 = 0;
			R._0_2 = 0;
			R._1_0 = 0;
			R._1_1 = y;
			R._1_2 = 0;
			R._2_0 = 0;
			R._2_1 = 0;
			R._2_2 = 1;
			return R;
		}

		public static Mat2D_f rotate_xy(float xy)
		{
			Mat2D_f C = new Mat2D_f();
			float V1;
			V1 = MathHelp.Cosf(xy);
			C._0_0 = V1;
			C._1_0 = -(MathHelp.Sinf(xy));
			C._2_0 = 0;
			C._0_1 = MathHelp.Sinf(xy);
			C._1_1 = V1;
			C._2_1 = 0;
			C._0_2 = 0;
			C._1_2 = 0;
			C._2_2 = 1;
			return C;
		}

		public Mat2D_f Inverse()
		{
			Mat2D_f C = new Mat2D_f();
			float V1;
			float V2;
			float V3;
			float V4;
			float V5;
			float V6;
			float V7;
			float V8;
			float V9;
			float V10;
			float V11;
			float V12;
			float V13;
			float V14;
			V3 = _1_1 * _2_2;
			V4 = _2_1 * _1_2;
			V5 = _2_2 * _1_0;
			V6 = _2_1 * _1_0;
			V7 = _1_2 * _2_0;
			V8 = _1_1 * _2_0;
			V1 = 1 / (_0_0 * V3 + _0_0 * V4 * -1 + _0_1 * V5 * -1 + _0_2 * V6 + _0_1 * V7 + _0_2 * V8 * -1);
			V2 = V1 * -1;
			V9 = _0_1 * V2;
			V10 = _0_2 * V1;
			V11 = _0_0 * V1;
			V12 = _0_2 * V2;
			V13 = _0_0 * V2;
			V14 = _0_1 * V1;
			C._0_0 = V1 * V3 + V2 * V4;
			C._1_0 = V2 * V5 + V1 * V7;
			C._2_0 = V1 * V6 + V2 * V8;
			C._0_1 = _2_2 * V9 + _2_1 * V10;
			C._1_1 = _2_2 * V11 + _2_0 * V12;
			C._2_1 = _2_1 * V13 + _2_0 * V14;
			C._0_2 = _1_2 * V14 + _1_1 * V12;
			C._1_2 = _1_2 * V13 + _1_0 * V10;
			C._2_2 = _1_1 * V11 + _1_0 * V9;
			return C;
		}

		public override string ToString() => ToStringColumnMajor();

		public string ToStringRowMajor()
		{
			return "{" +
			       $"{{{_0_0}, {_1_0}, {_2_0}}}, " +
			       $"{{{_0_1}, {_1_1}, {_2_1}}}, " +
			       $"{{{_0_2}, {_1_2}, {_2_2}}}" +
			       "}";
		}

		public string ToStringColumnMajor()
		{
			return "{" +
			       $"{{{_0_0}, {_0_1}, {_0_2}}}, " +
			       $"{{{_1_0}, {_1_1}, {_1_2}}}, " +
			       $"{{{_2_0}, {_2_1}, {_2_2}}}" +
			       "}";
		}
	}

	/// <summary>
	/// 3×3 double-precision matrix for 2-D homogeneous transformations.
	/// Fields are named <c>_C_R</c> (column, row) in column-major order.
	/// Transforms <see cref="Vec2D_d"/> via <c>matrix * vector</c>.
	/// </summary>
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Mat2D_d
	{
		public double _0_0;
		public double _0_1;
		public double _0_2;
		public double _1_0;
		public double _1_1;
		public double _1_2;
		public double _2_0;
		public double _2_1;
		public double _2_2;

		public static Mat2D_d Identity = initIdentity();

		public static Mat2D_d initIdentity()
		{
			Mat2D_d C = new Mat2D_d();
			C._0_0 = 1;
			C._1_0 = 0;
			C._2_0 = 0;
			C._0_1 = 0;
			C._1_1 = 1;
			C._2_1 = 0;
			C._0_2 = 0;
			C._1_2 = 0;
			C._2_2 = 1;
			return C;
		}

		public Mat2D_d transpose()
		{
			Mat2D_d R = new Mat2D_d();
			R._0_0 = _0_0;
			R._0_1 = _1_0;
			R._0_2 = _2_0;
			R._1_0 = _0_1;
			R._1_1 = _1_1;
			R._1_2 = _2_1;
			R._2_0 = _0_2;
			R._2_1 = _1_2;
			R._2_2 = _2_2;
			return R;
		}

		public static Mat2D_d operator *(Mat2D_d A, Mat2D_d B)
		{
			Mat2D_d C = new Mat2D_d();
			C._0_0 = A._0_0 * B._0_0 + A._1_0 * B._0_1 + A._2_0 * B._0_2;
			C._1_0 = A._0_0 * B._1_0 + A._1_0 * B._1_1 + A._2_0 * B._1_2;
			C._2_0 = A._0_0 * B._2_0 + A._1_0 * B._2_1 + A._2_0 * B._2_2;
			C._0_1 = A._0_1 * B._0_0 + A._1_1 * B._0_1 + A._2_1 * B._0_2;
			C._1_1 = A._0_1 * B._1_0 + A._1_1 * B._1_1 + A._2_1 * B._1_2;
			C._2_1 = A._0_1 * B._2_0 + A._1_1 * B._2_1 + A._2_1 * B._2_2;
			C._0_2 = A._0_2 * B._0_0 + A._1_2 * B._0_1 + A._2_2 * B._0_2;
			C._1_2 = A._0_2 * B._1_0 + A._1_2 * B._1_1 + A._2_2 * B._1_2;
			C._2_2 = A._0_2 * B._2_0 + A._1_2 * B._2_1 + A._2_2 * B._2_2;
			return C;
		}

		public static Vec2D_d operator *(Mat2D_d A, Vec2D_d B)
		{
			Vec2D_d C = new Vec2D_d();
			C.x = A._0_0 * B.x + A._1_0 * B.y + A._2_0 * B.w;
			C.y = A._0_1 * B.x + A._1_1 * B.y + A._2_1 * B.w;
			C.w = A._0_2 * B.x + A._1_2 * B.y + A._2_2 * B.w;
			return C;
		}

		public static Mat2D_d translate(double x, double y)
		{
			Mat2D_d R = new Mat2D_d();
			R._0_0 = 1;
			R._0_1 = 0;
			R._0_2 = 0;
			R._1_0 = 0;
			R._1_1 = 1;
			R._1_2 = 0;
			R._2_0 = x;
			R._2_1 = y;
			R._2_2 = 1;
			return R;
		}

		public static Mat2D_d scale(double x, double y)
		{
			Mat2D_d R = new Mat2D_d();
			R._0_0 = x;
			R._0_1 = 0;
			R._0_2 = 0;
			R._1_0 = 0;
			R._1_1 = y;
			R._1_2 = 0;
			R._2_0 = 0;
			R._2_1 = 0;
			R._2_2 = 1;
			return R;
		}

		public static Mat2D_d rotate_xy(double xy)
		{
			Mat2D_d C = new Mat2D_d();
			double V1;
			V1 = Math.Cos(xy);
			C._0_0 = V1;
			C._1_0 = -(Math.Sin(xy));
			C._2_0 = 0;
			C._0_1 = Math.Sin(xy);
			C._1_1 = V1;
			C._2_1 = 0;
			C._0_2 = 0;
			C._1_2 = 0;
			C._2_2 = 1;
			return C;
		}

		public Mat2D_d Inverse()
		{
			Mat2D_d C = new Mat2D_d();
			double V1;
			double V2;
			double V3;
			double V4;
			double V5;
			double V6;
			double V7;
			double V8;
			double V9;
			double V10;
			double V11;
			double V12;
			double V13;
			double V14;
			V3 = _1_1 * _2_2;
			V4 = _2_1 * _1_2;
			V5 = _2_2 * _1_0;
			V6 = _2_1 * _1_0;
			V7 = _1_2 * _2_0;
			V8 = _1_1 * _2_0;
			V1 = 1 / (_0_0 * V3 + _0_0 * V4 * -1 + _0_1 * V5 * -1 + _0_2 * V6 + _0_1 * V7 + _0_2 * V8 * -1);
			V2 = V1 * -1;
			V9 = _0_1 * V2;
			V10 = _0_2 * V1;
			V11 = _0_0 * V1;
			V12 = _0_2 * V2;
			V13 = _0_0 * V2;
			V14 = _0_1 * V1;
			C._0_0 = V1 * V3 + V2 * V4;
			C._1_0 = V2 * V5 + V1 * V7;
			C._2_0 = V1 * V6 + V2 * V8;
			C._0_1 = _2_2 * V9 + _2_1 * V10;
			C._1_1 = _2_2 * V11 + _2_0 * V12;
			C._2_1 = _2_1 * V13 + _2_0 * V14;
			C._0_2 = _1_2 * V14 + _1_1 * V12;
			C._1_2 = _1_2 * V13 + _1_0 * V10;
			C._2_2 = _1_1 * V11 + _1_0 * V9;
			return C;
		}

		public override string ToString() => ToStringColumnMajor();

		public string ToStringRowMajor()
		{
			return "{" +
			       $"{{{_0_0}, {_1_0}, {_2_0}}}, " +
			       $"{{{_0_1}, {_1_1}, {_2_1}}}, " +
			       $"{{{_0_2}, {_1_2}, {_2_2}}}" +
			       "}";
		}

		public string ToStringColumnMajor()
		{
			return "{" +
			       $"{{{_0_0}, {_0_1}, {_0_2}}}, " +
			       $"{{{_1_0}, {_1_1}, {_1_2}}}, " +
			       $"{{{_2_0}, {_2_1}, {_2_2}}}" +
			       "}";
		}
	}

	/// <summary>
	/// 4×4 single-precision matrix for 3-D homogeneous transformations.
	/// Fields are named <c>_C_R</c> (column, row) in column-major order to match OpenGL conventions.
	/// Transforms <see cref="Vec3D_f"/> via <c>matrix * vector</c>.
	/// </summary>
	/// <remarks>
	/// Factory methods: <see cref="Identity"/>, <see cref="translate"/>, <see cref="scale"/>,
	/// <see cref="rotate_xy"/>, <see cref="rotate_yz"/>, <see cref="rotate_zx"/>, <see cref="rotate_xyz"/>.
	/// The combined rotation factory <c>rotate_xyz(xy, yz, zx)</c> applies XY → ZX → YZ order.
	/// </remarks>
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Mat3D_f
	{
		public float _0_0;
		public float _0_1;
		public float _0_2;
		public float _0_3;
		public float _1_0;
		public float _1_1;
		public float _1_2;
		public float _1_3;
		public float _2_0;
		public float _2_1;
		public float _2_2;
		public float _2_3;
		public float _3_0;
		public float _3_1;
		public float _3_2;
		public float _3_3;

		public static Mat3D_f Identity = initIdentity();

		public static Mat3D_f initIdentity()
		{
			Mat3D_f C = new Mat3D_f();
			C._0_0 = 1;
			C._1_0 = 0;
			C._2_0 = 0;
			C._3_0 = 0;
			C._0_1 = 0;
			C._1_1 = 1;
			C._2_1 = 0;
			C._3_1 = 0;
			C._0_2 = 0;
			C._1_2 = 0;
			C._2_2 = 1;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public Mat3D_f transpose()
		{
			Mat3D_f R = new Mat3D_f();
			R._0_0 = _0_0;
			R._0_1 = _1_0;
			R._0_2 = _2_0;
			R._0_3 = _3_0;
			R._1_0 = _0_1;
			R._1_1 = _1_1;
			R._1_2 = _2_1;
			R._1_3 = _3_1;
			R._2_0 = _0_2;
			R._2_1 = _1_2;
			R._2_2 = _2_2;
			R._2_3 = _3_2;
			R._3_0 = _0_3;
			R._3_1 = _1_3;
			R._3_2 = _2_3;
			R._3_3 = _3_3;
			return R;
		}

		public static Mat3D_f operator *(Mat3D_f A, Mat3D_f B)
		{
			Mat3D_f C = new Mat3D_f();
			C._0_0 = A._0_0 * B._0_0 + A._1_0 * B._0_1 + A._2_0 * B._0_2 + A._3_0 * B._0_3;
			C._1_0 = A._0_0 * B._1_0 + A._1_0 * B._1_1 + A._2_0 * B._1_2 + A._3_0 * B._1_3;
			C._2_0 = A._0_0 * B._2_0 + A._1_0 * B._2_1 + A._2_0 * B._2_2 + A._3_0 * B._2_3;
			C._3_0 = A._0_0 * B._3_0 + A._1_0 * B._3_1 + A._2_0 * B._3_2 + A._3_0 * B._3_3;
			C._0_1 = A._0_1 * B._0_0 + A._1_1 * B._0_1 + A._2_1 * B._0_2 + A._3_1 * B._0_3;
			C._1_1 = A._0_1 * B._1_0 + A._1_1 * B._1_1 + A._2_1 * B._1_2 + A._3_1 * B._1_3;
			C._2_1 = A._0_1 * B._2_0 + A._1_1 * B._2_1 + A._2_1 * B._2_2 + A._3_1 * B._2_3;
			C._3_1 = A._0_1 * B._3_0 + A._1_1 * B._3_1 + A._2_1 * B._3_2 + A._3_1 * B._3_3;
			C._0_2 = A._0_2 * B._0_0 + A._1_2 * B._0_1 + A._2_2 * B._0_2 + A._3_2 * B._0_3;
			C._1_2 = A._0_2 * B._1_0 + A._1_2 * B._1_1 + A._2_2 * B._1_2 + A._3_2 * B._1_3;
			C._2_2 = A._0_2 * B._2_0 + A._1_2 * B._2_1 + A._2_2 * B._2_2 + A._3_2 * B._2_3;
			C._3_2 = A._0_2 * B._3_0 + A._1_2 * B._3_1 + A._2_2 * B._3_2 + A._3_2 * B._3_3;
			C._0_3 = A._0_3 * B._0_0 + A._1_3 * B._0_1 + A._2_3 * B._0_2 + A._3_3 * B._0_3;
			C._1_3 = A._0_3 * B._1_0 + A._1_3 * B._1_1 + A._2_3 * B._1_2 + A._3_3 * B._1_3;
			C._2_3 = A._0_3 * B._2_0 + A._1_3 * B._2_1 + A._2_3 * B._2_2 + A._3_3 * B._2_3;
			C._3_3 = A._0_3 * B._3_0 + A._1_3 * B._3_1 + A._2_3 * B._3_2 + A._3_3 * B._3_3;
			return C;
		}

		public static Vec3D_f operator *(Mat3D_f A, Vec3D_f B)
		{
			Vec3D_f C = new Vec3D_f();
			C.x = A._0_0 * B.x + A._1_0 * B.y + A._2_0 * B.z + A._3_0 * B.w;
			C.y = A._0_1 * B.x + A._1_1 * B.y + A._2_1 * B.z + A._3_1 * B.w;
			C.z = A._0_2 * B.x + A._1_2 * B.y + A._2_2 * B.z + A._3_2 * B.w;
			C.w = A._0_3 * B.x + A._1_3 * B.y + A._2_3 * B.z + A._3_3 * B.w;
			return C;
		}

		public static Mat3D_f translate(float x, float y, float z)
		{
			Mat3D_f R = new Mat3D_f();
			R._0_0 = 1;
			R._0_1 = 0;
			R._0_2 = 0;
			R._0_3 = 0;
			R._1_0 = 0;
			R._1_1 = 1;
			R._1_2 = 0;
			R._1_3 = 0;
			R._2_0 = 0;
			R._2_1 = 0;
			R._2_2 = 1;
			R._2_3 = 0;
			R._3_0 = x;
			R._3_1 = y;
			R._3_2 = z;
			R._3_3 = 1;
			return R;
		}

		public static Mat3D_f scale(float x, float y, float z)
		{
			Mat3D_f R = new Mat3D_f();
			R._0_0 = x;
			R._0_1 = 0;
			R._0_2 = 0;
			R._0_3 = 0;
			R._1_0 = 0;
			R._1_1 = y;
			R._1_2 = 0;
			R._1_3 = 0;
			R._2_0 = 0;
			R._2_1 = 0;
			R._2_2 = z;
			R._2_3 = 0;
			R._3_0 = 0;
			R._3_1 = 0;
			R._3_2 = 0;
			R._3_3 = 1;
			return R;
		}

		public static Mat3D_f rotate_xy(float xy)
		{
			Mat3D_f C = new Mat3D_f();
			float V1;
			V1 = MathHelp.Cosf(xy);
			C._0_0 = V1;
			C._1_0 = -(MathHelp.Sinf(xy));
			C._2_0 = 0;
			C._3_0 = 0;
			C._0_1 = MathHelp.Sinf(xy);
			C._1_1 = V1;
			C._2_1 = 0;
			C._3_1 = 0;
			C._0_2 = 0;
			C._1_2 = 0;
			C._2_2 = 1;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public static Mat3D_f rotate_yz(float yz)
		{
			Mat3D_f C = new Mat3D_f();
			float V1;
			V1 = MathHelp.Cosf(yz);
			C._0_0 = 1;
			C._1_0 = 0;
			C._2_0 = 0;
			C._3_0 = 0;
			C._0_1 = 0;
			C._1_1 = V1;
			C._2_1 = -(MathHelp.Sinf(yz));
			C._3_1 = 0;
			C._0_2 = 0;
			C._1_2 = MathHelp.Sinf(yz);
			C._2_2 = V1;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public static Mat3D_f rotate_zx(float zx)
		{
			Mat3D_f C = new Mat3D_f();
			float V1;
			V1 = MathHelp.Cosf(zx);
			C._0_0 = V1;
			C._1_0 = 0;
			C._2_0 = MathHelp.Sinf(zx);
			C._3_0 = 0;
			C._0_1 = 0;
			C._1_1 = 1;
			C._2_1 = 0;
			C._3_1 = 0;
			C._0_2 = -(MathHelp.Sinf(zx));
			C._1_2 = 0;
			C._2_2 = V1;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public static Mat3D_f rotate_xyz(float xy, float yz, float zx)
		{
			Mat3D_f C = new Mat3D_f();
			float V1;
			float V2;
			float V3;
			float V4;
			float V5;
			float V6;
			float V7;
			float V8;
			float V9;
			float V10;
			V1 = MathHelp.Cosf(xy);
			V2 = MathHelp.Cosf(zx);
			V3 = -(MathHelp.Sinf(xy));
			V4 = -(MathHelp.Sinf(yz));
			V5 = -(MathHelp.Sinf(zx));
			V6 = MathHelp.Cosf(yz);
			V7 = MathHelp.Sinf(zx);
			V8 = MathHelp.Sinf(xy);
			V9 = V1 * V2;
			V10 = V3 * V4;
			C._0_0 = V9 + V5 * V10;
			C._1_0 = V3 * V6;
			C._2_0 = V1 * V7 + V2 * V10;
			C._3_0 = 0;
			C._0_1 = V8 * V2 + V1 * V4 * V5;
			C._1_1 = V1 * V6;
			C._2_1 = V8 * V7 + V4 * V9;
			C._3_1 = 0;
			C._0_2 = V6 * V5;
			C._1_2 = MathHelp.Sinf(yz);
			C._2_2 = V6 * V2;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public Mat3D_f Inverse()
		{
			Mat3D_f C = new Mat3D_f();
			float V1;
			float V2;
			float V3;
			float V4;
			float V5;
			float V6;
			float V7;
			float V8;
			float V9;
			float V10;
			float V11;
			float V12;
			float V13;
			float V14;
			float V15;
			float V16;
			float V17;
			float V18;
			float V19;
			float V20;
			float V21;
			float V22;
			float V23;
			float V24;
			float V25;
			float V26;
			float V27;
			float V28;
			float V29;
			float V30;
			float V31;
			float V32;
			float V33;
			float V34;
			float V35;
			float V36;
			float V37;
			float V38;
			float V39;
			float V40;
			float V41;
			float V42;
			float V43;
			float V44;
			float V45;
			float V46;
			float V47;
			float V48;
			float V49;
			float V50;
			float V51;
			float V52;
			float V53;
			float V54;
			float V55;
			float V56;
			float V57;
			float V58;
			float V59;
			float V60;
			float V61;
			float V62;
			float V63;
			float V64;
			float V65;
			float V66;
			float V67;
			float V68;
			float V69;
			float V70;
			float V71;
			float V72;
			float V73;
			float V74;
			V23 = _3_2 * -1;
			V24 = _3_3 * -1;
			V25 = _3_1 * -1;
			V26 = _3_0 * -1;
			V11 = _1_1 * _0_0;
			V28 = _2_3 * V11;
			V12 = _2_1 * _0_0;
			V30 = _1_3 * V12;
			V13 = _1_2 * _2_3;
			V14 = _2_2 * _1_3;
			V27 = _2_2 * V11;
			V29 = _1_2 * V12;
			V31 = _0_0 * V13;
			V32 = _0_0 * V14;
			V15 = _0_1 * _1_0;
			V16 = _2_1 * _1_0;
			V17 = _0_2 * _2_3;
			V18 = _2_2 * _0_3;
			V19 = _0_1 * _2_0;
			V20 = _1_1 * _2_0;
			V21 = _0_2 * _1_3;
			V22 = _1_2 * _0_3;
			V33 = _2_2 * V15;
			V34 = _2_3 * V15;
			V35 = _0_2 * V16;
			V36 = _0_3 * V16;
			V37 = _1_0 * V17;
			V38 = _1_0 * V18;
			V39 = _1_2 * V19;
			V40 = _1_3 * V19;
			V41 = _0_2 * V20;
			V42 = _0_3 * V20;
			V43 = _2_0 * V21;
			V44 = _2_0 * V22;
			V45 = _0_1 * V13;
			V46 = _0_1 * V14;
			V47 = _1_1 * V17;
			V48 = _1_1 * V18;
			V49 = _2_1 * V21;
			V50 = _2_1 * V22;
			V1 = 1 / (_3_3 * V27 + V23 * V28 + V24 * V29 + _3_2 * V30 + _3_1 * V31 + V25 * V32 + V24 * V33 +
			          _3_2 * V34 + _3_3 * V35 + V23 * V36 + V25 * V37 + _3_1 * V38 + _3_3 * V39 + V23 * V40 +
			          V24 * V41 + _3_2 * V42 + _3_1 * V43 + V25 * V44 + V26 * V45 + _3_0 * V46 + _3_0 * V47 +
			          V26 * V48 + V26 * V49 + _3_0 * V50);
			V3 = _3_3 * V1;
			V2 = V1 * -1;
			V4 = _3_2 * V2;
			V6 = _3_2 * V1;
			V7 = _3_1 * V1;
			V5 = _3_3 * V2;
			V8 = _3_1 * V2;
			V10 = _3_0 * V1;
			V9 = _3_0 * V2;
			V51 = _2_2 * _1_1;
			V52 = _2_3 * _1_1;
			V53 = _1_2 * _2_1;
			V54 = _1_3 * _2_1;
			V55 = _2_2 * _1_0;
			V56 = _2_3 * _1_0;
			V57 = _1_2 * _2_0;
			V58 = _1_3 * _2_0;
			V59 = _2_2 * _0_1;
			V60 = _2_3 * _0_1;
			V61 = _0_2 * _2_1;
			V62 = _0_3 * _2_1;
			V63 = _2_2 * _0_0;
			V64 = _2_3 * _0_0;
			V65 = _0_2 * _2_0;
			V66 = _0_3 * _2_0;
			V67 = _1_2 * _0_1;
			V68 = _1_3 * _0_1;
			V69 = _0_2 * _1_1;
			V70 = _0_3 * _1_1;
			V71 = _1_2 * _0_0;
			V72 = _1_3 * _0_0;
			V73 = _0_2 * _1_0;
			V74 = _0_3 * _1_0;
			C._0_0 = V3 * V51 + V4 * V52 + V5 * V53 + V6 * V54 + V7 * V13 + V8 * V14;
			C._1_0 = V5 * V55 + V6 * V56 + V3 * V57 + V4 * V58 + V9 * V13 + V10 * V14;
			C._2_0 = V3 * V16 + V8 * V56 + V5 * V20 + V7 * V58 + V10 * V52 + V9 * V54;
			C._3_0 = V4 * V16 + V7 * V55 + V6 * V20 + V8 * V57 + V9 * V51 + V10 * V53;
			C._0_1 = V5 * V59 + V6 * V60 + V3 * V61 + V4 * V62 + V8 * V17 + V7 * V18;
			C._1_1 = V3 * V63 + V4 * V64 + V5 * V65 + V6 * V66 + V10 * V17 + V9 * V18;
			C._2_1 = V5 * V12 + V7 * V64 + V3 * V19 + V8 * V66 + V9 * V60 + V10 * V62;
			C._3_1 = V6 * V12 + V8 * V63 + V4 * V19 + V7 * V65 + V10 * V59 + V9 * V61;
			C._0_2 = V3 * V67 + V4 * V68 + V5 * V69 + V6 * V70 + V7 * V21 + V8 * V22;
			C._1_2 = V5 * V71 + V6 * V72 + V3 * V73 + V4 * V74 + V9 * V21 + V10 * V22;
			C._2_2 = V3 * V11 + V8 * V72 + V5 * V15 + V7 * V74 + V10 * V68 + V9 * V70;
			C._3_2 = V4 * V11 + V7 * V71 + V6 * V15 + V8 * V73 + V9 * V67 + V10 * V69;
			C._0_3 = V2 * V45 + V1 * V46 + V1 * V47 + V2 * V48 + V2 * V49 + V1 * V50;
			C._1_3 = V1 * V31 + V2 * V32 + V2 * V37 + V1 * V38 + V1 * V43 + V2 * V44;
			C._2_3 = V2 * V28 + V1 * V30 + V1 * V34 + V2 * V36 + V2 * V40 + V1 * V42;
			C._3_3 = V1 * V27 + V2 * V29 + V2 * V33 + V1 * V35 + V1 * V39 + V2 * V41;
			return C;
		}

		public override string ToString() => ToStringColumnMajor();

		public string ToStringRowMajor()
		{
			return "{" +
			       $"{{{_0_0}, {_1_0}, {_2_0}, {_3_0}}}, " +
			       $"{{{_0_1}, {_1_1}, {_2_1}, {_3_1}}}, " +
			       $"{{{_0_2}, {_1_2}, {_2_2}, {_3_2}}}, " +
			       $"{{{_0_3}, {_1_3}, {_2_3}, {_3_3}}}" +
			       "}";
		}

		public string ToStringColumnMajor()
		{
			return "{" +
			       $"{{{_0_0}, {_0_1}, {_0_2}, {_0_3}}}, " +
			       $"{{{_1_0}, {_1_1}, {_1_2}, {_1_3}}}, " +
			       $"{{{_2_0}, {_2_1}, {_2_2}, {_2_3}}}, " +
			       $"{{{_3_0}, {_3_1}, {_3_2}, {_3_3}}}" +
			       "}";
		}
	}

	/// <summary>
	/// 4×4 double-precision matrix for 3-D homogeneous transformations.
	/// Fields are named <c>_C_R</c> (column, row) in column-major order.
	/// Transforms <see cref="Vec3D_d"/> via <c>matrix * vector</c>.
	/// </summary>
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct Mat3D_d
	{
		public double _0_0;
		public double _0_1;
		public double _0_2;
		public double _0_3;
		public double _1_0;
		public double _1_1;
		public double _1_2;
		public double _1_3;
		public double _2_0;
		public double _2_1;
		public double _2_2;
		public double _2_3;
		public double _3_0;
		public double _3_1;
		public double _3_2;
		public double _3_3;

		public static Mat3D_d Identity = initIdentity();

		public static Mat3D_d initIdentity()
		{
			Mat3D_d C = new Mat3D_d();
			C._0_0 = 1;
			C._1_0 = 0;
			C._2_0 = 0;
			C._3_0 = 0;
			C._0_1 = 0;
			C._1_1 = 1;
			C._2_1 = 0;
			C._3_1 = 0;
			C._0_2 = 0;
			C._1_2 = 0;
			C._2_2 = 1;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public Mat3D_d transpose()
		{
			Mat3D_d R = new Mat3D_d();
			R._0_0 = _0_0;
			R._0_1 = _1_0;
			R._0_2 = _2_0;
			R._0_3 = _3_0;
			R._1_0 = _0_1;
			R._1_1 = _1_1;
			R._1_2 = _2_1;
			R._1_3 = _3_1;
			R._2_0 = _0_2;
			R._2_1 = _1_2;
			R._2_2 = _2_2;
			R._2_3 = _3_2;
			R._3_0 = _0_3;
			R._3_1 = _1_3;
			R._3_2 = _2_3;
			R._3_3 = _3_3;
			return R;
		}

		public static Mat3D_d operator *(Mat3D_d A, Mat3D_d B)
		{
			Mat3D_d C = new Mat3D_d();
			C._0_0 = A._0_0 * B._0_0 + A._1_0 * B._0_1 + A._2_0 * B._0_2 + A._3_0 * B._0_3;
			C._1_0 = A._0_0 * B._1_0 + A._1_0 * B._1_1 + A._2_0 * B._1_2 + A._3_0 * B._1_3;
			C._2_0 = A._0_0 * B._2_0 + A._1_0 * B._2_1 + A._2_0 * B._2_2 + A._3_0 * B._2_3;
			C._3_0 = A._0_0 * B._3_0 + A._1_0 * B._3_1 + A._2_0 * B._3_2 + A._3_0 * B._3_3;
			C._0_1 = A._0_1 * B._0_0 + A._1_1 * B._0_1 + A._2_1 * B._0_2 + A._3_1 * B._0_3;
			C._1_1 = A._0_1 * B._1_0 + A._1_1 * B._1_1 + A._2_1 * B._1_2 + A._3_1 * B._1_3;
			C._2_1 = A._0_1 * B._2_0 + A._1_1 * B._2_1 + A._2_1 * B._2_2 + A._3_1 * B._2_3;
			C._3_1 = A._0_1 * B._3_0 + A._1_1 * B._3_1 + A._2_1 * B._3_2 + A._3_1 * B._3_3;
			C._0_2 = A._0_2 * B._0_0 + A._1_2 * B._0_1 + A._2_2 * B._0_2 + A._3_2 * B._0_3;
			C._1_2 = A._0_2 * B._1_0 + A._1_2 * B._1_1 + A._2_2 * B._1_2 + A._3_2 * B._1_3;
			C._2_2 = A._0_2 * B._2_0 + A._1_2 * B._2_1 + A._2_2 * B._2_2 + A._3_2 * B._2_3;
			C._3_2 = A._0_2 * B._3_0 + A._1_2 * B._3_1 + A._2_2 * B._3_2 + A._3_2 * B._3_3;
			C._0_3 = A._0_3 * B._0_0 + A._1_3 * B._0_1 + A._2_3 * B._0_2 + A._3_3 * B._0_3;
			C._1_3 = A._0_3 * B._1_0 + A._1_3 * B._1_1 + A._2_3 * B._1_2 + A._3_3 * B._1_3;
			C._2_3 = A._0_3 * B._2_0 + A._1_3 * B._2_1 + A._2_3 * B._2_2 + A._3_3 * B._2_3;
			C._3_3 = A._0_3 * B._3_0 + A._1_3 * B._3_1 + A._2_3 * B._3_2 + A._3_3 * B._3_3;
			return C;
		}

		public static Vec3D_d operator *(Mat3D_d A, Vec3D_d B)
		{
			Vec3D_d C = new Vec3D_d();
			C.x = A._0_0 * B.x + A._1_0 * B.y + A._2_0 * B.z + A._3_0 * B.w;
			C.y = A._0_1 * B.x + A._1_1 * B.y + A._2_1 * B.z + A._3_1 * B.w;
			C.z = A._0_2 * B.x + A._1_2 * B.y + A._2_2 * B.z + A._3_2 * B.w;
			C.w = A._0_3 * B.x + A._1_3 * B.y + A._2_3 * B.z + A._3_3 * B.w;
			return C;
		}

		public static Mat3D_d translate(double x, double y, double z)
		{
			Mat3D_d R = new Mat3D_d();
			R._0_0 = 1;
			R._0_1 = 0;
			R._0_2 = 0;
			R._0_3 = 0;
			R._1_0 = 0;
			R._1_1 = 1;
			R._1_2 = 0;
			R._1_3 = 0;
			R._2_0 = 0;
			R._2_1 = 0;
			R._2_2 = 1;
			R._2_3 = 0;
			R._3_0 = x;
			R._3_1 = y;
			R._3_2 = z;
			R._3_3 = 1;
			return R;
		}

		public static Mat3D_d scale(double x, double y, double z)
		{
			Mat3D_d R = new Mat3D_d();
			R._0_0 = x;
			R._0_1 = 0;
			R._0_2 = 0;
			R._0_3 = 0;
			R._1_0 = 0;
			R._1_1 = y;
			R._1_2 = 0;
			R._1_3 = 0;
			R._2_0 = 0;
			R._2_1 = 0;
			R._2_2 = z;
			R._2_3 = 0;
			R._3_0 = 0;
			R._3_1 = 0;
			R._3_2 = 0;
			R._3_3 = 1;
			return R;
		}

		public static Mat3D_d rotate_xy(double xy)
		{
			Mat3D_d C = new Mat3D_d();
			double V1;
			V1 = Math.Cos(xy);
			C._0_0 = V1;
			C._1_0 = -(Math.Sin(xy));
			C._2_0 = 0;
			C._3_0 = 0;
			C._0_1 = Math.Sin(xy);
			C._1_1 = V1;
			C._2_1 = 0;
			C._3_1 = 0;
			C._0_2 = 0;
			C._1_2 = 0;
			C._2_2 = 1;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public static Mat3D_d rotate_yz(double yz)
		{
			Mat3D_d C = new Mat3D_d();
			double V1;
			V1 = Math.Cos(yz);
			C._0_0 = 1;
			C._1_0 = 0;
			C._2_0 = 0;
			C._3_0 = 0;
			C._0_1 = 0;
			C._1_1 = V1;
			C._2_1 = -(Math.Sin(yz));
			C._3_1 = 0;
			C._0_2 = 0;
			C._1_2 = Math.Sin(yz);
			C._2_2 = V1;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public static Mat3D_d rotate_zx(double zx)
		{
			Mat3D_d C = new Mat3D_d();
			double V1;
			V1 = Math.Cos(zx);
			C._0_0 = V1;
			C._1_0 = 0;
			C._2_0 = Math.Sin(zx);
			C._3_0 = 0;
			C._0_1 = 0;
			C._1_1 = 1;
			C._2_1 = 0;
			C._3_1 = 0;
			C._0_2 = -(Math.Sin(zx));
			C._1_2 = 0;
			C._2_2 = V1;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public static Mat3D_d rotate_xyz(double xy, double yz, double zx)
		{
			Mat3D_d C = new Mat3D_d();
			double V1;
			double V2;
			double V3;
			double V4;
			double V5;
			double V6;
			double V7;
			double V8;
			double V9;
			double V10;
			V1 = Math.Cos(xy);
			V2 = Math.Cos(zx);
			V3 = -(Math.Sin(xy));
			V4 = -(Math.Sin(yz));
			V5 = -(Math.Sin(zx));
			V6 = Math.Cos(yz);
			V7 = Math.Sin(zx);
			V8 = Math.Sin(xy);
			V9 = V1 * V2;
			V10 = V3 * V4;
			C._0_0 = V9 + V5 * V10;
			C._1_0 = V3 * V6;
			C._2_0 = V1 * V7 + V2 * V10;
			C._3_0 = 0;
			C._0_1 = V8 * V2 + V1 * V4 * V5;
			C._1_1 = V1 * V6;
			C._2_1 = V8 * V7 + V4 * V9;
			C._3_1 = 0;
			C._0_2 = V6 * V5;
			C._1_2 = Math.Sin(yz);
			C._2_2 = V6 * V2;
			C._3_2 = 0;
			C._0_3 = 0;
			C._1_3 = 0;
			C._2_3 = 0;
			C._3_3 = 1;
			return C;
		}

		public Mat3D_d Inverse()
		{
			Mat3D_d C = new Mat3D_d();
			double V1;
			double V2;
			double V3;
			double V4;
			double V5;
			double V6;
			double V7;
			double V8;
			double V9;
			double V10;
			double V11;
			double V12;
			double V13;
			double V14;
			double V15;
			double V16;
			double V17;
			double V18;
			double V19;
			double V20;
			double V21;
			double V22;
			double V23;
			double V24;
			double V25;
			double V26;
			double V27;
			double V28;
			double V29;
			double V30;
			double V31;
			double V32;
			double V33;
			double V34;
			double V35;
			double V36;
			double V37;
			double V38;
			double V39;
			double V40;
			double V41;
			double V42;
			double V43;
			double V44;
			double V45;
			double V46;
			double V47;
			double V48;
			double V49;
			double V50;
			double V51;
			double V52;
			double V53;
			double V54;
			double V55;
			double V56;
			double V57;
			double V58;
			double V59;
			double V60;
			double V61;
			double V62;
			double V63;
			double V64;
			double V65;
			double V66;
			double V67;
			double V68;
			double V69;
			double V70;
			double V71;
			double V72;
			double V73;
			double V74;
			V23 = _3_2 * -1;
			V24 = _3_3 * -1;
			V25 = _3_1 * -1;
			V26 = _3_0 * -1;
			V11 = _1_1 * _0_0;
			V28 = _2_3 * V11;
			V12 = _2_1 * _0_0;
			V30 = _1_3 * V12;
			V13 = _1_2 * _2_3;
			V14 = _2_2 * _1_3;
			V27 = _2_2 * V11;
			V29 = _1_2 * V12;
			V31 = _0_0 * V13;
			V32 = _0_0 * V14;
			V15 = _0_1 * _1_0;
			V16 = _2_1 * _1_0;
			V17 = _0_2 * _2_3;
			V18 = _2_2 * _0_3;
			V19 = _0_1 * _2_0;
			V20 = _1_1 * _2_0;
			V21 = _0_2 * _1_3;
			V22 = _1_2 * _0_3;
			V33 = _2_2 * V15;
			V34 = _2_3 * V15;
			V35 = _0_2 * V16;
			V36 = _0_3 * V16;
			V37 = _1_0 * V17;
			V38 = _1_0 * V18;
			V39 = _1_2 * V19;
			V40 = _1_3 * V19;
			V41 = _0_2 * V20;
			V42 = _0_3 * V20;
			V43 = _2_0 * V21;
			V44 = _2_0 * V22;
			V45 = _0_1 * V13;
			V46 = _0_1 * V14;
			V47 = _1_1 * V17;
			V48 = _1_1 * V18;
			V49 = _2_1 * V21;
			V50 = _2_1 * V22;
			V1 = 1 / (_3_3 * V27 + V23 * V28 + V24 * V29 + _3_2 * V30 + _3_1 * V31 + V25 * V32 + V24 * V33 +
			          _3_2 * V34 + _3_3 * V35 + V23 * V36 + V25 * V37 + _3_1 * V38 + _3_3 * V39 + V23 * V40 +
			          V24 * V41 + _3_2 * V42 + _3_1 * V43 + V25 * V44 + V26 * V45 + _3_0 * V46 + _3_0 * V47 +
			          V26 * V48 + V26 * V49 + _3_0 * V50);
			V3 = _3_3 * V1;
			V2 = V1 * -1;
			V4 = _3_2 * V2;
			V6 = _3_2 * V1;
			V7 = _3_1 * V1;
			V5 = _3_3 * V2;
			V8 = _3_1 * V2;
			V10 = _3_0 * V1;
			V9 = _3_0 * V2;
			V51 = _2_2 * _1_1;
			V52 = _2_3 * _1_1;
			V53 = _1_2 * _2_1;
			V54 = _1_3 * _2_1;
			V55 = _2_2 * _1_0;
			V56 = _2_3 * _1_0;
			V57 = _1_2 * _2_0;
			V58 = _1_3 * _2_0;
			V59 = _2_2 * _0_1;
			V60 = _2_3 * _0_1;
			V61 = _0_2 * _2_1;
			V62 = _0_3 * _2_1;
			V63 = _2_2 * _0_0;
			V64 = _2_3 * _0_0;
			V65 = _0_2 * _2_0;
			V66 = _0_3 * _2_0;
			V67 = _1_2 * _0_1;
			V68 = _1_3 * _0_1;
			V69 = _0_2 * _1_1;
			V70 = _0_3 * _1_1;
			V71 = _1_2 * _0_0;
			V72 = _1_3 * _0_0;
			V73 = _0_2 * _1_0;
			V74 = _0_3 * _1_0;
			C._0_0 = V3 * V51 + V4 * V52 + V5 * V53 + V6 * V54 + V7 * V13 + V8 * V14;
			C._1_0 = V5 * V55 + V6 * V56 + V3 * V57 + V4 * V58 + V9 * V13 + V10 * V14;
			C._2_0 = V3 * V16 + V8 * V56 + V5 * V20 + V7 * V58 + V10 * V52 + V9 * V54;
			C._3_0 = V4 * V16 + V7 * V55 + V6 * V20 + V8 * V57 + V9 * V51 + V10 * V53;
			C._0_1 = V5 * V59 + V6 * V60 + V3 * V61 + V4 * V62 + V8 * V17 + V7 * V18;
			C._1_1 = V3 * V63 + V4 * V64 + V5 * V65 + V6 * V66 + V10 * V17 + V9 * V18;
			C._2_1 = V5 * V12 + V7 * V64 + V3 * V19 + V8 * V66 + V9 * V60 + V10 * V62;
			C._3_1 = V6 * V12 + V8 * V63 + V4 * V19 + V7 * V65 + V10 * V59 + V9 * V61;
			C._0_2 = V3 * V67 + V4 * V68 + V5 * V69 + V6 * V70 + V7 * V21 + V8 * V22;
			C._1_2 = V5 * V71 + V6 * V72 + V3 * V73 + V4 * V74 + V9 * V21 + V10 * V22;
			C._2_2 = V3 * V11 + V8 * V72 + V5 * V15 + V7 * V74 + V10 * V68 + V9 * V70;
			C._3_2 = V4 * V11 + V7 * V71 + V6 * V15 + V8 * V73 + V9 * V67 + V10 * V69;
			C._0_3 = V2 * V45 + V1 * V46 + V1 * V47 + V2 * V48 + V2 * V49 + V1 * V50;
			C._1_3 = V1 * V31 + V2 * V32 + V2 * V37 + V1 * V38 + V1 * V43 + V2 * V44;
			C._2_3 = V2 * V28 + V1 * V30 + V1 * V34 + V2 * V36 + V2 * V40 + V1 * V42;
			C._3_3 = V1 * V27 + V2 * V29 + V2 * V33 + V1 * V35 + V1 * V39 + V2 * V41;
			return C;
		}

		public override string ToString() => ToStringColumnMajor();

		public string ToStringRowMajor()
		{
			return "{" +
			       $"{{{_0_0}, {_1_0}, {_2_0}, {_3_0}}}, " +
			       $"{{{_0_1}, {_1_1}, {_2_1}, {_3_1}}}, " +
			       $"{{{_0_2}, {_1_2}, {_2_2}, {_3_2}}}, " +
			       $"{{{_0_3}, {_1_3}, {_2_3}, {_3_3}}}" +
			       "}";
		}

		public string ToStringColumnMajor()
		{
			return "{" +
			       $"{{{_0_0}, {_0_1}, {_0_2}, {_0_3}}}, " +
			       $"{{{_1_0}, {_1_1}, {_1_2}, {_1_3}}}, " +
			       $"{{{_2_0}, {_2_1}, {_2_2}, {_2_3}}}, " +
			       $"{{{_3_0}, {_3_1}, {_3_2}, {_3_3}}}" +
			       "}";
		}
	}

}