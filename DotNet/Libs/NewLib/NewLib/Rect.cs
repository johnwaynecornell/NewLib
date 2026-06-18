// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
	[Serializable]
	public struct Rect
	{
		public double X;
		public double Y;

		public double Width;
		public double Height;

		public Rect FitRect(Rect toFit)
		{
			double a1 = this.Width / this.Height;
			double a2 = toFit.Width / toFit.Height;

			double w, h, x, y;
			
			if (a2 < a1)
			{
				h = this.Height;
				w = h * a2;
			}
			else
			{
				w = this.Width;
				h = w / a2;
			}

			x = this.X + (this.Width - w) / 2.0;// - (toFit.X / toFit.Width * This.Width);
			y = this.Y + (this.Height - h) / 2.0;// - (toFit.Y / toFit.Height * This.Height);
			
			return new Rect(x,y,w,h);
		}       
		
		public bool Contains(Pnt P)
		{
			if (P.X < Left || P.X >= Right)
				return false;
			if (P.Y < Top || P.Y >= Bottom)
				return false;

			return true;
		}

		public bool Contains(double X, double Y)
		{
			return Contains (new Pnt (X, Y));
		}

		public Rect(Rect other)
		{
			X = other.X;
			Y = other.Y;
			Width = other.Width;
			Height = other.Height;
		}
		public Rect(double X, double Y, double Width, double Height)
		{
			this.X = X;
			this.Y = Y;

			this.Width = Width;
			this.Height = Height;
		}

		public Rect(Pnt Location, double Width, double Height)
		{
			this.X = Location.X;
			this.Y = Location.Y;

			this.Width = Width;
			this.Height = Height;
		}

		public Rect(double X, double Y, Sz Size)
		{
			this.X = X;
			this.Y = Y;

			this.Width = Size.Width;
			this.Height = Size.Height;
		}

		public Rect(Pnt Location, Sz Size)
		{
			this.X = Location.X;
			this.Y = Location.Y;

			this.Width = Size.Width;
			this.Height = Size.Height;
		}

		public Rect offset(double Xd, double Yd)
		{
			
			return new Rect(X + Xd, Y+Yd, Width, Height);
		}

		public Rect inflate(double Xd, double Yd)
		{
			return new Rect(X - Xd, Y - Yd, Width + Xd * 2, Height + Yd * 2);
		}

		public static Rect Empty = new Rect(0,0,0,0);

		public static Rect Intersect(Rect A, Rect B)
		{
			double X = A.X > B.X ? A.X : B.X;
			double Y = A.Y > B.Y ? A.Y : B.Y;

			double X2 = A.Right < B.Right ? A.Right : B.Right;
			double Y2 = A.Bottom < B.Bottom ? A.Bottom : B.Bottom;

			if (X >= X2)
				return Empty;
			if (Y >= Y2)
				return Empty;

			return new Rect (X, Y, X2 - X, Y2 - Y);
		}
		
		public Sz Size
		{
			get {
				return new Sz (Width, Height);
			}

			set {
				Width = value.Width;
				Height = value.Height;
			}
		}

		public Pnt Location
		{
			get {
				return new Pnt (X, Y);
			}

			set {
				X = value.X;
				Y = value.Y;
			}
		}

		public double Left
		{
			get {
				return X;
			}

			set {
				X = value;
			}
		}

		public double Right
		{
			get {
				return X + Width;
			}

			set {
				Width = value - X;
			}
		}

		public double Top
		{
			get {
				return Y;
			}

			set {
				Y = value;
			}
		}

		public double Bottom
		{
			get {
				return Y + Height;
			}

			set {
				Height = value - Y;
			}
		}

		public static bool operator ==(Rect A, Rect B)
		{
			if (A.X != B.X)
				return false;
			if (A.Y != B.Y)
				return false;

			if (A.Width != B.Width)
				return false;
			if (A.Height != B.Height)
				return false;
			
			return true;
		}

		public static bool operator !=(Rect A, Rect B)
		{
			if (A.X == B.X && A.Y == B.Y && A.Width == B.Width && A.Height == B.Height)
				return false;

			return true;
		}

		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;

			if (obj is Rect == false)
				return false;


			return (Rect)obj == this;
		}

		public override int GetHashCode ()
		{
			uint i = (uint)Location.GetHashCode ();
			i = (i << 13) | (i >> (32 - 13));

			i ^= (uint)Size.GetHashCode ();

			return (int)i;
		}

	}
}

