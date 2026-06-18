// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;

namespace NewLib
{
	public class Palette
	{
		public class Entry
		{
			public double X;
			public rgba_d Color;
		}

		public List<Entry> Source = new List<Entry>();

		public Palette ()
		{
		}

		public void Add(double X, rgba_d Color)
		{
			Entry E = new Entry ();
			E.X = X;
			E.Color = Color;

			Source.Add (E);
		}

		public void Sort()
		{
			Source.Sort ((A, B) => {
				if (A.X < B.X) return -1;
				if (B.X < A.X) return 1;
				return 0;
			});
		}

		public rgba_d this[double X]
		{
			get {
				int i = 0;

				while (i + 1 < Source.Count && Source [i+1].X <= X)
					i++;

				if (i >= Source.Count)
					throw new ArgumentException ();

				Entry A = Source [i];

				if (A.X == X)
					return A.Color;

				if (i + 1 >= Source.Count)
					throw new ArgumentException ();

				Entry B = Source [i + 1];

				X -= A.X; X /= (B.X - A.X);

				return A.Color.Interpolate (B.Color, X);

			}

			set {
				Add (X, value);
			}
		}
	}
}

