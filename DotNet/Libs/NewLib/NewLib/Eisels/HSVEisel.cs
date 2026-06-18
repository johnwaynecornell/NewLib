// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using Lightning;

namespace NewLib
{
	public delegate hsv HSVOp(int x, int y);

	public class HSVEisel
	{
		public hsv[,] m;
		public int Height;
		public int Width;

		public Rect MyRect;

		public HSVEisel(int width, int height)
		{
			Height = height;
			Width = width;
			
			MyRect =new Rect(0,0,Width,Height);

			m = new hsv[Height,Width];
		}

		public HSVEisel(HSVEisel Input)
		{
			Height = Input.Height;
			Width = Input.Width;
			
			MyRect =new Rect(0,0,Width,Height);

			m = new hsv[Height,Width];

			Clear ((X, Y) => {
				return Input.m[Y,X];
			});
		}

		public void Scale(HSVEisel Input)
		{
			Clear ((X, Y) => {
				return Input.m[Y * Input.Height / Height, X * Input.Width / Width];
			});
		}


		public HSVEisel Clone()
		{
			HSVEisel r = new HSVEisel (Width, Height);

			_Threading.Batch.Distribute ((ly,hy,entry, p) => {

				for (int y = (int) ly; y < (int) hy; y++) {
					for (int x = 0; x < Width; x++) {
						r.m [y, x] = m [y, x];
					}
				}
				return null;
			}, 0, Height, null);

			return r;
		}

		public bool Bound(int x, int y)
		{
			if (x < 0 || x >= Width)
				return false;
			if (y < 0 || y >= Height)
				return false;

			return true;
		}

		public long progress = 0;

		public void Clear(hsv value)
		{
			progress = 0;

			//if (value.a >= 1.0) {
				_Threading.Batch.DistributeUneven ((ly, hy, entry, p) => {

					for (int y = (int)ly; y < (int)hy; y++) {
						for (int x = 0; x < Width; x++) {
							m [y, x] = value;
						}
						System.Threading.Interlocked.Increment(ref progress);
					}
					return null;
				}, 0, Height, null);
			/*} else {
				double da = 1.0 - value.a;
				double sa = value.a;

				_Threading.Batch.DistributeUneven ((ly, hy, p) => {

					for (int y = (int)ly; y < (int)hy; y++) {
						for (int x = 0; x < Width; x++) {
							rgb a = m[y,x];
							m [y, x] = new rgb(a.r * da + value.r * sa, a.g * da + value.g * sa, a.b * da + value.b * sa, sa);
						}
						System.Threading.Interlocked.Increment(ref progress);
					}

				}, 0, Height, null);
			}*/
		}

		public void Clear(HSVOp op)
		{
			progress = 0;

			_Threading.Batch.DistributeUneven ((ly, hy,entry,  p) => {
				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {

						hsv value = op(x,y);
						/*
						double da = 1.0 - value.a;
						double sa = value.a;

						rgb a = m[y,x];
*/
						m [y, x] = value;//new rgb(a.r * da + value.r * sa, a.g * da + value.g * sa, a.b * da + value.b * sa, sa);
					}

					System.Threading.Interlocked.Increment(ref progress);
				}
				return null;
			}, 0, Height, null);

		}


		public void Line(int x1, int y1, int x2, int y2, hsv c)
		{
			Differential d = new Differential (x1, x2, y1, y2);

			//if (c.a >= 1.0) {
				do {

					if (Bound(d.a,d.b))
					{

						m [d.b, d.a] = c;
					}
					d.Step ();
				} while (d);
			//} 

		}

		public void Line(int x1, int y1, int x2, int y2, HSVOp op)
		{
			Differential d = new Differential (x1, x2, y1, y2);

			do {

				if (Bound(d.a,d.b))
				{
					hsv c = op (d.a, d.b);
					hsv a = m [d.b, d.a];

					//double da = 1.0 - c.a;
					//double sa = c.a;

					m [d.b, d.a] = c;//new rgb (a.r * da + c.r * sa, a.g * da + c.g * sa, a.b * da + c.b * sa, sa);
				}
				d.Step ();
			} while (d);

		}

		/*public HSVEisel Smooth(int gridSize)
		{
			HSVEisel ret = new HSVEisel (Width, Height);
			_Threading.Batch.DistributeUneven ((ly, hy, p) => {

				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {
						hsv tot = new hsv();
						double div = 0.0;

						for (int yy=y-gridSize; yy <= y+gridSize; yy++)
						{
							for (int xx=x-gridSize; xx <= x+gridSize; xx++)
							{
								if (Bound(xx,yy))
								{
									tot += m[yy,xx]; div++;
								}
							}
						}

						ret.m[y,x] = tot / div;
					}
				}

			}, 0, Height, null);

			return ret;

		}*/


		protected byte[] interopBuffer = new byte[0];


		public static explicit operator DEisel(HSVEisel eisel)
		{
			DEisel R = new DEisel (eisel.Width, eisel.Height);
			R.Clear ((x, y) => {
				return (rgba_d) eisel.m[y,x];
			});

			return R;
		}

		public static explicit operator HSVEisel(DEisel eisel)
		{
			HSVEisel R = new HSVEisel (eisel.Width, eisel.Height);
			R.Clear ((x, y) => {
				return (hsv) eisel.m[y,x];
			});

			return R;
		}
			
	}
}

