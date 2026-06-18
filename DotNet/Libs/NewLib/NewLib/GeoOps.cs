// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
    public class GeoOps
    {
        public static void Min(ref Vec3D_d q, Vec3D_d A)
        {
            if (A.x < q.x) q.x = A.x;
            if (A.y < q.y) q.y = A.y;
            if (A.z < q.z) q.z = A.z;
        }
        public static void Max(ref Vec3D_d q, Vec3D_d A)
        {
            if (A.x > q.x) q.x = A.x;
            if (A.y > q.y) q.y = A.y;
            if (A.z > q.z) q.z = A.z;
        }
        
        public static Mat3D_d rotationToX(Vec3D_d p)
		{
			Mat3D_d Ret = Mat3D_d.rotate_xy(- p.angle_xy);

			Vec3D_d tmp = Ret * p;

			Ret = Mat3D_d.rotate_zx(Math.PI / 2.0 -tmp.angle_zx) * Ret;

			return Ret;
		}

		
		
		public static Mat3D_d rotationToZ(Vec3D_d p)
		{
			Mat3D_d Ret = Mat3D_d.rotate_yz(Math.PI / 2 - p.angle_yz);

			Vec3D_d tmp = Ret * p;

			Ret = Mat3D_d.rotate_zx(-tmp.angle_zx) * Ret;

			return Ret;
		}
		
		public static Mat3D_d rotationToY(Vec3D_d p)
		{
			Mat3D_d Ret = Mat3D_d.rotate_yz(- p.angle_yz);

			Vec3D_d tmp = Ret * p;

			Ret = Mat3D_d.rotate_xy(Math.PI / 2 -tmp.angle_xy) * Ret;

			return Ret;
		}


		
		public static Mat3D_d LookAt(Vec3D_d Position, Vec3D_d lookAt, Vec3D_d UpVector)
		{
			Mat3D_d R = new Mat3D_d ();

			Vec3D_d forward, side, up;

			forward = (lookAt- Position).normalize();

			side = forward.cross(UpVector).normalize();//Normalize (CrossProduct (forward, UpVector)));
			up = side.cross(forward).normalize();//Normalize(CrossProduct (side, forward));
			
			R = Mat3D_d.Identity;
			/*
			R._0_0 = side.x;
			R._0_1 = side.y;
			R._0_2 = side.z;
			//R [3,0] = 0;

			R._1_0 = up.x;
			R._1_1 = up.y;
			R._1_2 = up.z;
			//R [3, 2] = 0;

			R._2_0 = -forward.x;
			R._2_1 = -forward.y;
			R._2_2 = -forward.z;
			*/
			
			R._0_0 = side.x;
			R._1_0 = side.y;
			R._2_0 = side.z;
			//R [3,0] = 0;

			R._0_1 = up.x;
			R ._1_1 = up.y;
			R ._2_1 = up.z;
			//R [3, 2] = 0;

			R ._0_2 = -forward.x;
			R ._1_2 = -forward.y;
			R ._2_2 = -forward.z;

			//R [3, 3] = 1.0;

			//R [3,0] = -Position.X;
			//R [3,1] = -Position.Y;
			//R [3,2] = -Position.Z;
			R._3_3 = 1;

			//R = Transpose(R);
			
			//R =  Gl.MatrixDouble_Translate (-Position.X, -Position.Y, -Position.Z);

			R = R * Mat3D_d.translate(-Position.x, -Position.y, -Position.z);
			return R;
			/*------------------
				matrix2[0] = side[0];S
				matrix2[4] = side[1];
				matrix2[8] = side[2];
				matrix2[12] = 0.0;
				//------------------
				matrix2[1] = up[0];
				matrix2[5] = up[1];
				matrix2[9] = up[2];
				matrix2[13] = 0.0;
				//------------------
				matrix2[2] = -forward[0];
				matrix2[6] = -forward[1];
				matrix2[10] = -forward[2];
				matrix2[14] = 0.0;
				//------------------
				matrix2[3] = matrix2[7] = matrix2[11] = 0.0;
				matrix2[15] = 1.0;
			*/	//------------------
		}
		
		public static Mat3D_d Transpose(Mat3D_d mat)
		{
			Mat3D_d R = new Mat3D_d();
			R._0_0 = mat._0_0;
			R._0_1 = mat._1_0;
			R._0_2 = mat._2_0;
			R._0_3 = mat._3_0;

			R._1_0 = mat._0_1;
			R._1_1 = mat._1_1;
			R._1_2 = mat._2_1;
			R._1_3 = mat._3_1;

			R._2_0 = mat._0_2;
			R._2_1 = mat._1_2;
			R._2_2 = mat._2_2;
			R._2_3 = mat._3_2;

			R._3_0 = mat._0_3;
			R._3_1 = mat._1_3;
			R._3_2 = mat._2_3;
			R._3_3 = mat._3_3;

			return R;
		}

        public static Mat2D_d Orientate(Pnt2D_d A, Pnt2D_d B)
        {
            Mat2D_d R = Mat2D_d.translate(-A.x, -A.y);
            R = Mat2D_d.rotate_xy(- (R*B).angle_xy) * R;

            Pnt2D_d p = R * ((A+B)/2);

            return R;
        }

        public static Mat3D_d Orientate(Mat3D_d m, Vec3D_d _A, Vec3D_d _B, Vec3D_d _C)
        {
            Vec3D_d p1 = m*_B - m*_A;
            Vec3D_d p2 = m*_C - m*_A;

            Vec3D_d t = m * _A;
                            
            m = Mat3D_d.rotate_yz( - p1.angle_yz) *
                Mat3D_d.translate(-t.x, -t.y, -t.z) * m;

            Vec3D_d p = m * _B;

            m = Mat3D_d.rotate_zx(Math.PI + Math.PI / 2.0 -p.angle_zx) * m;

            p = m * _B;
            
            m = Mat3D_d.rotate_xy(-p.angle_xy) * m;
            
            
            p = m * _C;

            m = Mat3D_d.rotate_yz( Math.PI -p.angle_yz) * m;

            p = m * _C;

            Vec3D_d a, b, c;
            a = m * _A;
            b = m * _B;
            c = m * _C;
                            
            return m;

        }

        public static Mat3D_d Towards_ZPole(Vec3D_d p)
        {
            Mat3D_d R = Mat3D_d.rotate_yz(Math.PI / 2.0 - p.angle_yz);
            p = R * p;
            R = Mat3D_d.rotate_zx(-p.angle_zx) * R;

            return R;
        }
        
        public static Vec3D_d Interpolate_dir_ZPole(Vec3D_d d, double q)
        {
            d.w = 0;
            
            double th = d.angle_xy;
            Vec3D_d t = d.rotate_xy(Math.PI / 2.0 - th);

            t = t.rotate_yz((Math.PI / 2.0 - t.angle_yz) * q);

            t = t.rotate_xy(-(Math.PI / 2.0 - th));

            return t;
        }

        public static Vec3D_d Interpolate_dir(Vec3D_d a, Vec3D_d b, double q)
        {
            Vec3D_d r;
                
            r = (a + (b - a) * q).normalize();
            r.w = 0;
            return r;
        }

        public static Vec3D_d toDir(Pnt3D_d p)
        {
            Vec3D_d r = p;
            r.w = 0;
            return r;
        }
    }
}