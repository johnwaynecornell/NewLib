// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using NewLib;

namespace NewLib
{
	public class Rectangle
	{
		public int Width;
		public int Height;
	}

	[Serializable]
	public class Frustum
	{

		public double left;
		public double right;

		public double bottom;
		public double top;

		public double near;
		public double far;

		public Mat3D_d Perspective;
		public Mat3D_d PerspectiveInverse;

		public Frustum(double left, double right, double bottom, double top, double near, double far)
		{
			this.left = left; this.right = right;
			this.bottom = bottom; this.top = top;
			this.near = near; this.far = far;

			SetMatrix();
		}

		public Frustum()
		{
		}

		public void SetMatrix()
		{
			Perspective = Mat3D_d.Identity;
/*
			Perspective._0_0 = (2 * near) / (right - left);
			Perspective._1_1 = (2 * near) / (top - bottom);

			Perspective._2_0 = (right + left) / (right - left);
			Perspective._2_1 = (top + bottom) / (top - bottom);

			Perspective._2_2 = (far + near) / (far - near);
			Perspective._2_3 = -1;

			Perspective._3_2 = -(2.0 * far * near) / (far - near);
*/			
//			projMatrix[0] = (2.0f * fNear)/(xmax - xmin);
//			projMatrix[5] = (2.0f * fNear)/(ymax - ymin);
			//projMatrix[8] = (xmax + xmin) / (xmax - xmin);
			//projMatrix[9] = (ymax + ymin) / (ymax - ymin);
			//projMatrix[10] = -((fFar + fNear)/(fFar - fNear));
			//projMatrix[11] = -1.0f;
			//projMatrix[14] = -((2.0f * fFar * fNear)/(fFar - fNear));
			//projMatrix[15] = 0.0f;

			
			Perspective._0_0 = (2 * near) / (right - left);
			Perspective._0_1 = 0.0f;
			Perspective._0_2 = (right + left) / (right - left);
			Perspective._0_3 = 0.0f;

			Perspective._1_0 = 0.0f;
			Perspective._1_1 = (2 * near) / (top - bottom);
			Perspective._1_2 = (top + bottom) / (top - bottom);
			Perspective._1_3 = 0.0f;

			Perspective._2_0 = 0.0f;
			Perspective._2_1 = 0.0f;
			Perspective._2_2 = -(far + near) / (far - near);
			Perspective._2_3 = -(2.0f * near * far) / (far - near);

			Perspective._3_0 = 0.0f;
			Perspective._3_1 = 0.0f;
			Perspective._3_2 = -1.0f;
			Perspective._3_3 = 0.0f;
			
			Perspective =  GeoOps.Transpose(Perspective);
			
			PerspectiveInverse = Perspective.Inverse();
		}
		
		
		/*
	public void Load(App.Window.Main window)
	{
		window.MyApp._Gl.MatrixMode(Gl.e_MatrixMode.PROJECTION);
		IntPtr p = window.toPointer (Perspective);

		window.MyApp._Gl.gl._Native.LoadMatrixd (p);
	}
*/
		public Vec3D_d Unproject(Vec3D_d Coords, Rectangle Viewport)
		{
			/*
			double x = left + (Coords.X / (Viewport.Width-1)) * (right - left);

			double y = bottom + ((Viewport.Height - 1 - Coords.Y) / (Viewport.Height-1)) * (top - bottom);
*/

			double x = -1 + (Coords.x / (Viewport.Width - 1)) * (2);
			double y = -1 + ((Viewport.Height - 1 - Coords.y) / (Viewport.Height - 1)) * (2);


			double z = -1 + ((-Coords.z - near) / (far - near)) * 2.0;

			Vec3D_d Return = new Vec3D_d(x, y, z, Coords.w);

			Return = PerspectiveInverse * Return;


			Return.x /= Return.w;
			Return.y /= Return.w;
			Return.z /= Return.w;
			//Return.Z = Coords.Z;
			Return.w = 1.0f;

			return Return;
		}

		public Vec3D_d _Unproject(Vec3D_d Coords, Rectangle Viewport)
		{
			Vec3D_d test = new Vec3D_d(23,23,-50, 1);

			//Coords = Perspective * test;
			

			double x = -1 + (Coords.x / (Viewport.Width - 1)) * (2);
			double y = -1 + ((Viewport.Height - 1 - Coords.y) / (Viewport.Height - 1)) * (2);
			double z;// = 0;// -(Coords.z + near);// / ((Coords.z) - near);// / (far - near)); 
			Vec3D_d r;

			z = 0;//- ((-Coords.z) - near) / (far - near) * 2;

			//z *= -1;

			Mat3D_d m = Perspective.Inverse();
			m._3_3 = 1.0;
			
			r = m * new Vec3D_d(x, y, z, 1.0);
			r.w = 1.0 / r.w;
			r.x *= r.w;
			r.y *= r.w;
			r.z *= r.w;

			r.w = 1.0;

			r = r / r.z * Coords.z;

			//r.z = Coords.z;

			return r;


		}

		/*
		 * 		public Vec3D_d _Unproject(Vec3D_d Coords, Rectangle Viewport)
		{

		double x = -1 + (Coords.x / (Viewport.Width - 1)) * (2);
		double y = -1 + ((Viewport.Height - 1 - Coords.y) / (Viewport.Height - 1)) * (2);


		double z;
		//z = -1    + (((-Coords.Z) - near) / (far - near)) * 2.0;

		z = -Coords.z;
			
		double w = -1 - ((-Coords.z - near) / (far - near)) * 2.0;

		z = w;
		w = 1;

		Vec3D_d Return, Temp, Temp2;

		Temp = new Vec3D_d(x, y, z, w);// -Coords.Z);//Coords.W);

		Temp2 = PerspectiveInverse * Temp;

		Return = Temp2;

		//Return *= 12.25;
		//Return.w = 1.0;
		//Return.z = -Return.z;
			
		Return.z = Return.w - Return.z;

		double Mul = Coords.z / Return.z;

		//Return.Z *= near;

		Return.x = Return.x * Return.z * near * 2 * Mul;
		Return.y = Return.y * Return.z * near * 2 * Mul;
			
		Return.z *= -1;
		//Return.Z = Coords.Z;
		Return.w = 1.0f;

		return Return;
	}

		 */
		
	}
}
