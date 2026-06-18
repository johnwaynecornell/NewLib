// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
	[Serializable]
	public struct Sz
	{
		public double Width;
		public double Height;

		public Sz (double Width, double Height)
		{
			this.Width = Width;
			this.Height = Height;
		}

		public static bool operator ==(Sz A, Sz B)
		{
			if (A.Width != B.Width)
				return false;
			if (A.Height != B.Height)
				return false;

			return true;
		}

		public static bool operator !=(Sz A, Sz B)
		{
			if (A.Width == B.Width && A.Height == B.Height)
				return false;

			return true;
		}

		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;

			if (obj is Sz == false)
				return false;


			return (Sz)obj == this;
		}

		public override int GetHashCode ()
		{
			uint i = (uint)Width.GetHashCode();
			i = (i << 13) | (i >> (32 - 13));

			i ^= (uint)Height.GetHashCode ();

			return (int)i;
		}

	}
}

