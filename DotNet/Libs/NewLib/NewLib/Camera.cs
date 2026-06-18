// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using NewLib;

namespace NewLib
{
	/**
     * type     The method for generating stereo pairs. The toe-in method uses
     *          uses two normal camera frusta with their eye positions separated
     *          by the interoccular distance, focused on the same look at point.
     *          It is generally less desirable than the other method, parallel
     *          axis asymmetric frusta. The parallel axis methods keeps both
     *          camera eye positions looking straight forward, but creates
     *          asymmetric fustra such that the images align at the focal
     *          distance of the lens.
     *
     * eye      The eye position of the camera (the actual CurrentFrustum.left and CurrentFrustum.right eye
     *          are computed to be half the interoccular distance to the CurrentFrustum.left
     *          and CurrentFrustum.right from this position.
     *
     * look     The look at point of the camera (or point of interest).
     *
     * up       The world up direction (usually positive y <0, 1, 0>).
     *
     * focal    The focal length of the camera, in world units. Objects that are
     *          this far away from the camera will appear with zero parallax (at
     *          screen depth). Objects closer will appear with negative parallax
     *          (out of the screen) and objects farther away will appear with
     *          positive parallax (into the screen).
     *
     * fov      The field of view of the camera. Just like OpenGL, this is
     *          vertical field of view in degrees.
     *
     * iod      The interoccular distance, or distance between the generated
     *          eyes. Generally for comfortable viewing you can set this to
     *          1/30th the focal length.
     *
     * near     Distance to the near plane of the camera. To prevent extreme
     *          negative parallax (think extraordinarily cheesy special effects
     *          that fly out of the screen towards you) you can generally set
     *          this to 1/5th the focal length.
     *
     * far      Distance to the far plane of the camera.
     */
	[Serializable]
	public class Camera
	{
		/**
     * Specifies the different types of stereo cameras we know how to project.
     */
		[Serializable]
		public enum CameraType
		{
			TOE_IN,
			PARALLEL_AXIS_ASYMMETRIC
		};

		public Camera()
		{
		}

		public Vec3D_d Z;
		public Vec3D_d X;
		public Vec3D_d Y;

		public Camera(Vec3D_d Position,
			Vec3D_d look,
			Vec3D_d up,
			double FocalLength,
			double FieldOfView,
			double EyeSeperation,
			double near,
			double far)
		{
			this.Position = Position;
			this.look = look;
			this.up = up;
			this.FocalLength = FocalLength;
			this.FieldOfView = FieldOfView;
			this.EyeSeperation = EyeSeperation;
			this.near = near;
			this.far = far;
		}

		public Camera Clone()
		{
			return new Camera(Position, look, up, FocalLength, FieldOfView, EyeSeperation, near, far);
		}


		public CameraType type = CameraType.PARALLEL_AXIS_ASYMMETRIC;
		public Vec3D_d Position;
		public Vec3D_d look;
		public Vec3D_d up;
		public double FocalLength;
		public double FieldOfView;
		public double EyeSeperation;
		public double near;
		public double far;

		public Frustum CurrentFrustum;

		public Mat3D_d ViewMatrix;
		public Mat3D_d ProjectionMatrix;

		/**
     * Computes the camera transform based on the camera type and the active eye
     * and places the entire matrix on the projection stack (this means that
     * your modelview stack should just be the identity matrix before any model
     * transforms.
     *
     * Pass in the camera (defined above), the aspect ratio of the window
     * (width / height), and the current eye (1 = CurrentFrustum.left, 0 = CurrentFrustum.right).
     * 
     * After calling this function the modelview stack will be the currently
     * selected matrix stack.
     */

		public virtual void Compute(double aspect, Eye eye)
		{

			// compute the camera basis
			Vec3D_d dir = (look - Position).normalize();
			Vec3D_d right = dir.cross(up).normalize();

			dir.w = 0;
			right.w = 0;
			up.w = 0;

			Z = dir;
			X = right;
			Y = up;


			// occular shift is based on which eye we're showing
			Vec3D_d shift = new Vec3D_d();
			if (eye == Eye.Left)
			{
				// CurrentFrustum.left
				shift = right * (EyeSeperation / 2.0f);
			}
			else if (eye == Eye.Right)
			{
				// CurrentFrustum.right
				shift = right * (-EyeSeperation / 2.0f);
			}
			else if (eye == Eye.Mono)
			{
				shift = new Vec3D_d(0, 0, 0, 1);
			}
			/*
			Gl.vertex4<double> shift = new Gl.vertex4<double>();
			if (eye == Eye.Left) { // CurrentFrustum.left
				shift = Operators.Mul(right , (EyeSeperation / 2.0f) * 1);
			} else if (eye == Eye.Right) { // CurrentFrustum.right
				shift = Operators.Mul(right , (EyeSeperation / 2.0f) * -1);
			} else if (eye == Eye.Mono) {
				shift = new Gl.vertex4<double> (0, 0, 0, 1);
			}*/


			// focus is the focal distance away along the camera view vector
			Vec3D_d focus = Position + (dir * FocalLength);

			if (type != CameraType.PARALLEL_AXIS_ASYMMETRIC)
				throw new NotSupportedException("This has not been implemented");

			/*
		if (cam.type == TOE_IN) {
			// compute traditional perspective frusta
			
			gluPerspective(cam.fov, aspect, cam.near, cam.far);
			gluLookAt(Position.x + shift.x, Position.y + shift.y, Position.z + shift.z,
				focus.x, focus.y, focus.z,
				cam.up.x, cam.up.y, cam.up.z);
		} else*/

			if (type == CameraType.PARALLEL_AXIS_ASYMMETRIC)
			{
				if (CurrentFrustum == null)
					CurrentFrustum = new Frustum();


				// compute the bounds of the asymmetric frustum
				CurrentFrustum.top = near * Math.Tan((FieldOfView / 2.0) * (Math.PI / 2));
				CurrentFrustum.bottom = -1.0f * CurrentFrustum.top;

				CurrentFrustum.right = aspect * CurrentFrustum.top + 1 * EyeSeperation * (near  / FocalLength);
				CurrentFrustum.left = -1.0 * CurrentFrustum.right;

				CurrentFrustum.near = near;
				CurrentFrustum.far = far;

				CurrentFrustum.SetMatrix();

				ProjectionMatrix = CurrentFrustum.Perspective;
				// note that for the parallel axis camera, we shift both the camera
				// eye and the focus point (to keep the camera direction vector axis
				// parallel between the eyes)

				//ViewMatrix = Operators.LookAt (Operators.Add (Position, shift), Operators.Add (focus, shift), up);
				//-->ViewMatrix = Mat3D_d.translate(shift.x, shift.y, shift.z)*Operators.LookAt(Position, focus, up);
				ViewMatrix = GeoOps.LookAt(Position - shift, focus, up);
				/*
				gluLookAt(Position.x + shift.x, Position.y + shift.y, Position.z + shift.z,
				focus.x + shift.x, focus.y + shift.y, focus.z + shift.z,
				cam.up.x, cam.up.y, cam.up.z);
		} else {
			fprintf(stderr, "Unknown camera type in StereoHelper::ProjectCamera!\n");
			exit(EXIT_FAILURE);
		}

		// swap back to the modelview stack
		glMatrixMode(GL_MODELVIEW);
		*/
			}
		}

		public virtual void move(double x, double y, double z, double roll, double yaw, double pitch)
		{
			Mat3D_d c;
			Mat3D_d c2;

			Compute(1.0, Eye.Mono);

			Vec3D_d p;

			c = ViewMatrix;
			c2 = c.Inverse();
/*            
            Vec3D_d v = ViewMatrix.Inverse() * new Vec3D_d(x, y, z, 1);
            v = ViewMatrix * v;
            v.w = 0;
            Position = Position+ v;
            look= look+ v;
*/
			Mat3D_d t;

			t = c2 * Mat3D_d.translate(x, y, z) * c;

			Position = t * Position;
			look = t * look;

			p = new Vec3D_d(yaw, pitch, 1, 0);

			c = ViewMatrix;
			//Mat3D_d.translate(0, 0, 0);

			c2 = c.Inverse();
			Mat3D_d rot = GeoOps.rotationToZ(p);
			t = c2 * rot * c;

			look = t * look;

			c = ViewMatrix;
			//c._3_0 = 0;
			//c._3_1 = 0;
			//c._3_2 = 0;

			c2 = c.Inverse();
			rot = Mat3D_d.rotate_xy(roll) * GeoOps.rotationToZ(p);
			t = c2 * rot * c;

			up.w = 0.0;
			up = (t * up).normalize();
		}
	}
}

