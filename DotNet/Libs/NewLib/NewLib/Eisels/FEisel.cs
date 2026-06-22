// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using Lightning;

namespace NewLib
{
   	[Serializable]
	public class FEisel : _Eisel
	{
		public delegate rgba_f PixOp (int x, int y);

		public rgba_f[,] m;
		public Rect MyRect;

		public AlphaMode alphaMode = AlphaMode.SRC_ALPHA;
		
		public override string PixelFormat => "rgba:float32";
		public override Array Memory => m;

		public override Type PixelType => typeof(rgba_f);

		public FEisel (int width, int height)
		{
			Height = height;
			Width = width;

			MyRect =new Rect(0,0,Width,Height);
			
			m = new rgba_f[Height, Width];
		}
		
		public FEisel (rgba_f[,] m, bool clone = false)
		{
			Height = m.GetLength(0);
			Width = m.GetLength(1);

			if (clone) this.m = (rgba_f[,]) m.Clone();
			else this.m = m;
		}
		
		public FEisel (FEisel Input)
		{
			Height = Input.Height;
			Width = Input.Width;

			MyRect =new Rect(0,0,Width,Height);
			
			m = new rgba_f[Height, Width];

			progress = 0;

			_Threading.Batch.DistributeUneven ((ly, hy, entry, p) => {
				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {

						rgba_f value = Input.m [y, x];
						/*
						float da = 1.0 - value.a;
						float sa = value.a;

						rgb a = m[y,x]; */
						m [y, x] = value;//new rgb(a.r * da + value.r * sa, a.g * da + value.g * sa, a.b * da + value.b * sa, sa);
					}

					System.Threading.Interlocked.Increment (ref progress);
				}

				return null;
			}, 0, Height, null);

		}
		
		public static bool Resize(ref FEisel B, int Width, int Height)
		{
			if (B == null || B.Width != Width || B.Height != Height)
			{
				B = new FEisel(Width, Height);
				return true;
			}
			
			return false;
		}

		~FEisel()
		{
			if (bufferAddr != (IntPtr)null) {
				gc.Free ();
			}

		}

		public void Scale (FEisel Input)
		{
			Clear ((X, Y) => {
				return Input.m [Y * Input.Height / Height, X * Input.Width / Width];
			});
		}


		public FEisel Clone ()
		{
			FEisel r = new FEisel (Width, Height);

			_Threading.Batch.Distribute ((ly, hy, entry, p) => {

				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {
						r.m [y, x] = m [y, x];
					}
				}
				return null;
			}, 0, Height, null);

			return r;
		}

		public void Blt(int x, int y, int w, int h, FEisel src, int sx, int sy, int sw, int sh, bool Alpha = true)
		{
			_Threading.Batch.Distribute((start, end, entry, param) =>
			{
				int ye = sh * (int) start;
				int y1 = y + (int) start;
				int y2 = sy + (ye / h);
				ye %= h;
				
				for (int row = (int) start; row < end; row++)
				{
					int xe = 0;
					int x1 = x;
					int x2 = sx;

					for (int column = 0; column < w; column++)
					{
						if (Bound(x1, y1) && src.Bound(x2, y2))
						{
							if (!Alpha)
							{
								m[y1, x1] = src.m[y2, x2];
							}
							else
							{
								rgba_f A = m[y1, x1];
								rgba_f B = src.m[y2, x2];

								float a = A.a;
								A.r = (byte)(A.r + ((B.r - A.r) * B.a));
								A.g = (byte)(A.g + ((B.g - A.g) * B.a));
								A.b = (byte)(A.b + ((B.b - A.b) * B.a));
								//A.a = (byte)(A.a + ((B.a - A.a) * B.a / 255));

								A.a = a;
								m[y1, x1] = A;

							}
						}

						x1++;

						xe += sw;
						while (xe >= w)
						{
							x2++;
							xe -= w;
						}
					}

					y1++;
					
					ye += sh;
					while (ye >= h)
					{
						y2++;
						ye -= h;
					}
				}
				
				return null;
			}, 0, h, null);
		}

		public bool Bound (int x, int y)
		{
			if (x < 0 || x >= Width)
				return false;
			if (y < 0 || y >= Height)
				return false;

			return true;
		}
		
		[NonSerialized]
		public long progress = 0;

		public void Fill(rgba_f value)
		{
			AlphaMode old = alphaMode;
			alphaMode = AlphaMode.SRC;
			Clear(value);
			alphaMode = old;
		}

		
		public void Clear (rgba_f value)
		{
			progress = 0;

			if (value.a >= 1.0 || alphaMode == AlphaMode.SRC) {
				_Threading.Batch.DistributeUneven ((ly, hy, entry, p) => {

					for (int y = (int)ly; y < (int)hy; y++) {
						for (int x = 0; x < Width; x++) {
							m [y, x] = value;
						}
						System.Threading.Interlocked.Increment (ref progress);
					}
					return null;
				}, 0, Height, null);
			} else {
				float da = 1 - value.a;
				float sa = value.a;

				_Threading.Batch.DistributeUneven ((ly, hy, entry, p) => {

					for (int y = (int)ly; y < (int)hy; y++) {
						for (int x = 0; x < Width; x++) {
							rgba_f a = m [y, x];
							m [y, x] = new rgba_f (a.r * da + value.r * sa, a.g * da + value.g * sa, a.b * da + value.b * sa, sa);
						}
						System.Threading.Interlocked.Increment (ref progress);
					}
					return null;
				}, 0, Height, null);
			}
		}

		public void Fill(PixOp op)
		{
			AlphaMode old = alphaMode;
			alphaMode = AlphaMode.SRC;
			Clear(op);
			alphaMode = old;
		}

		
		public void Clear (PixOp op)
		{
			progress = 0;

			if (alphaMode == AlphaMode.SRC)
			{
				_Threading.Batch.DistributeUneven((ly, hy, entry, p) =>
				{
					for (int y = (int) ly; y < (int) hy; y++)
					{
						for (int x = 0; x < Width; x++)
						{

							rgba_f value = op(x, y);

							m[y, x] = value;
						}

						System.Threading.Interlocked.Increment(ref progress);
					}
					return null;
				}, 0, Height, null);
			}
			else
			{

				_Threading.Batch.DistributeUneven((ly, hy, entry, p) =>
				{
					for (int y = (int) ly; y < (int) hy; y++)
					{
						for (int x = 0; x < Width; x++)
						{

							rgba_f value = op(x, y);

							float da = 1 - value.a;
							float sa = value.a;

							rgba_f a = m[y, x];
							m[y, x] = new rgba_f(a.r * da + value.r * sa, a.g * da + value.g * sa, a.b * da + value.b * sa,
								sa);
						}

						System.Threading.Interlocked.Increment(ref progress);
					}
					return null;
				}, 0, Height, null);
			}

		}


		public void Line (int x1, int y1, int x2, int y2, rgba_f c)
		{
			Differential d = new Differential (x1, x2, y1, y2);

			if (c.a >= 1.0 || alphaMode == AlphaMode.SRC) {
				do {

					if (Bound (d.a, d.b)) {

						m [d.b, d.a] = c;
					}
					d.Step ();
				} while (d);
			} else {
				float da = 1 - c.a;
				float sa = c.a;

				do {
					if (Bound (d.a, d.b)) {
						rgba_f a = m [d.b, d.a];
						m [d.b, d.a] = new rgba_f (a.r * da + c.r * sa, a.g * da + c.g * sa, a.b * da + c.b * sa, sa);
					}
					d.Step ();
				} while (d);
			}

		}

		public void Line (int x1, int y1, int x2, int y2, PixOp op)
		{
			Differential d = new Differential (x1, x2, y1, y2);

			if (alphaMode == AlphaMode.SRC)
			{
				do
				{

					if (Bound(d.a, d.b))
					{
						rgba_f c = op(d.a, d.b);
						m[d.b, d.a] = c;
					}

					d.Step();
				} while (d);
				
			}
			else
			{

				do
				{

					if (Bound(d.a, d.b))
					{
						rgba_f c = op(d.a, d.b);
						rgba_f a = m[d.b, d.a];

						float da = 1 - c.a;
						float sa = c.a;

						m[d.b, d.a] = new rgba_f(a.r * da + c.r * sa, a.g * da + c.g * sa, a.b * da + c.b * sa, sa);
					}

					d.Step();
				} while (d);
			}

		}

		public void Rect (int x1, int y1, int x2, int y2, PixOp op)
		{
			Line (x1, y1, x2, y1, op);
			Line (x2, y1, x2, y2, op);
			Line (x2, y2, x1, y2, op);
			Line (x1, y2, x1, y1, op);
		}


		public void Rect (int x1, int y1, int x2, int y2, rgba_f op)
		{
			Line (x1, y1, x2, y1, op);
			Line (x2, y1, x2, y2, op);
			Line (x2, y2, x1, y2, op);
			Line (x1, y2, x1, y1, op);
		}

		public FEisel Smooth (int gridSize)
		{
			return Smooth (new FEisel (Width, Height), gridSize);
		}

		public FEisel Smooth2 (FEisel targ, int gridSize)
		{
			FEisel o = targ;

			_Threading.Batch.Distribute ((ly, hy, entry, param) => {

				rgba_f[,] buffer = new rgba_f[gridSize * 2 + 1, Width];
				int[,] weight = new int[gridSize * 2 + 1, Width];

				rgba_f[] sum = new rgba_f[Width];
				int[] sum_weight = new int[Width];

				int bpos = 0;

				rgba_f q;
				int d;
				int y, x;

				if (gridSize != 0) {
					for (y = (int)ly - gridSize; y < ly + gridSize; y++) {
						q.r = q.g = q.b = q.a = 0;
						d = 0;

						if (y >= 0 && y < Height) {

							for (x = 0; x < gridSize; x++) {
								q += m [y, x];
								d++;
							}

							for (x = 0; x < Width; x++) {
								if (x + gridSize < Width) {
									q += m [y, x + gridSize];
									d++;
								}

								sum [x] += q;
								sum_weight [x] += d;
							
								buffer [bpos, x] = q;
								weight [bpos, x] = d;

								if (x - gridSize >= 0) {
									q -= m [y, x - gridSize];
									d--;
								}
							}
						}
					
						bpos = (bpos + 1) % (gridSize * 2 + 1);
					}
				}
				
				for (y = (int)ly; y < hy; y++) {
					q.r = q.g = q.b = q.a = 0;

					d = 0;

					if (y + gridSize < Height) {
						for (x = 0; x < gridSize; x++) {
							q += m [y + gridSize, x];
							d++;

						}
					}

					for (x = 0; x < Width; x++) {
						if ((y + gridSize < Height) && (x + gridSize < Width)) {
							q += m [y + gridSize, x + gridSize];
							d++;
						}
							
						sum [x] += q;
						sum_weight [x] += d;

					
						sum [x] -= buffer [bpos, x];
						sum_weight [x] -= weight [bpos, x];

						buffer [bpos, x] = q;
						weight [bpos, x] = d;

						o.m [y, x] = sum [x] / sum_weight [x];


						if ((y + gridSize < Height) && (x - gridSize >= 0)) {
							q -= m [y + gridSize, x - gridSize];
							d--;
						}
					}

					bpos = (bpos + 1) % (gridSize * 2 + 1);
				}
				return null;
			}, 0, Height, null);
			return o;
		}

		
		public FEisel Smooth (FEisel targ, int gridSize)
		{
			FEisel ret = targ;
			_Threading.Batch.DistributeUneven ((ly, hy, entry, p) => {

				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {
						rgba_f tot = new rgba_f (0, 0, 0, 0);
						float div = 0;

						for (int yy = y - gridSize; yy <= y + gridSize; yy++) {
							for (int xx = x - gridSize; xx <= x + gridSize; xx++) {
								if (Bound (xx, yy)) {
									tot += m [yy, xx];
									div++;
								}
							}
						}
					
						ret.m [y, x] = tot / div;
					}
				}
				return null;
			}, 0, Height, null);

			return ret;

		}
		
		public rgba_f filter(Filter<rgba_f> filter, Mat2D_d orientation, Pnt2D_d pnt)
		{
			rgba_f counter = new rgba_f();
			rgba_f d = new rgba_f();

			for (int ty = 0; ty < filter.m.GetLength(0); ty++)
			{
				for (int tx = 0; tx < filter.m.GetLength(1); tx++)
				{
					Pnt2D_d p = orientation * new Pnt2D_d((tx - filter.cx), (ty - filter.cy));

					int xx = (int)(pnt.x  + p.x);
					int yy = (int)(pnt.y  + p.y);

					if (Bound(xx, yy))
					{
						rgba_f q = filter.m[ty, tx];
						counter += m[yy, xx] * q;
						d += q;
					}
				}

			}

			if (d.r == 0) d.r = 1.0f;
			if (d.g == 0) d.g = 1.0f;
			if (d.b == 0) d.b = 1.0f;
			if (d.a == 0) d.a = 1.0f;

			return counter / d;
		}
		
		public void filter(Filter<rgba_f> filter, Mat2D_d orientation, FEisel O, Pnt2D_d pnt)
		{
			O.m[(int) pnt.y, (int) pnt.x] = this.filter(filter, orientation, pnt);
		}
		
		public void filter(Filter<rgba_f> filter, Mat2D_d orientation, FEisel O)
		{
			O.Fill((x, y) =>
			{
				return this.filter(filter, orientation, new Pnt2D_d(x,y));
			});
		}
		

		public FEisel Filter (FEisel filter, bool Normalize)
		{
			FEisel r = new FEisel (Width, Height);

			int filtOffX = filter.Width / 2;
			int filtOffY = filter.Height / 2;

			//rgb White = new rgb (1, 1, 1, 1);

			r.Clear ((x, y) => {
				rgba_f d = new rgba_f ();
				rgba_f p = new rgba_f ();

				for (int _y = 0; _y < filter.Height; _y++) {
					int yy = y + _y - filtOffY;

					if (yy >= 0 && yy < Height) {
						for (int _x = 0; _x < filter.Width; _x++) {
							int xx = x + _x - filtOffX;

							if (xx >= 0 && xx < Width) {
								p += m [yy, xx] * filter.m [_y, _x];
								d += filter.m [_y, _x];
							}

						}
					}
				}

				if (Normalize)
					p /= d;

				return p;

			});

			return r;

		}

		[NonSerialized]
		public byte[] interopBuffer = new byte[0];

		[NonSerialized]
		System.Runtime.InteropServices.GCHandle gc;
		
		[NonSerialized]
		public IntPtr bufferAddr = (IntPtr) 0;

		public int PrepDataRgba ()
		{
			FEisel eisel = this;

			byte[] data;

			int l = eisel.Width * eisel.Height * 4;

			if (eisel.interopBuffer.Length < l) {
				eisel.interopBuffer = new byte[l];

				if (bufferAddr != (IntPtr)null) {
					gc.Free ();
				}

				eisel.gc = System.Runtime.InteropServices.GCHandle.Alloc (eisel.interopBuffer, System.Runtime.InteropServices.GCHandleType.Pinned);

				bufferAddr = gc.AddrOfPinnedObject ();
			}
			data = eisel.interopBuffer;

			_Threading.Batch.DistributeUneven ((ly, hy, entry, p) => {

				int c = (int)(ly * (eisel.Width << 2));

				for (int y = (int)ly; y < (int)hy; y++) {

					for (int x = 0; x < eisel.Width; x++) {
						rgba_f b = eisel.m [y, x];//.Clamp();

						byte _r, _g, _b, _a;

						if (b.r <= 0)
							_r = 0;
						else if (b.r >= 1)
							_r = 0xFF;
						else
							_r = (byte)(b.r * 0xFF);
						if (b.g <= 0)
							_g = 0;
						else if (b.g >= 1)
							_g = 0xFF;
						else
							_g = (byte)(b.g * 0xFF);
						if (b.b <= 0)
							_b = 0;
						else if (b.b >= 1)
							_b = 0xFF;
						else
							_b = (byte)(b.b * 0xFF);
						if (b.a <= 0)
							_a = 0;
						else if (b.a >= 1)
							_a = 0xFF;
						else
							_a = (byte)(b.a * 0xFF);

						data [c++] = _r;
						data [c++] = _g;
						data [c++] = _b;
						data [c++] = _a;


						/*
						data[c++] = (byte) (b.r * 0xFF);
						data[c++] = (byte) (b.g * 0xFF);
						data[c++] = (byte) (b.b * 0xFF);
						data[c++] = (byte) (b.a * 0xFF);
						*/

					}
				}
				return null;
			}, 0, eisel.Height, null);

			return l;
		}
		
		[NonSerialized]
		static float[] lev = null;

		public static FEisel operator + (FEisel a, float b)
		{
			FEisel r = new FEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] + b;
			});


			return r;
		}


		public static FEisel operator - (FEisel a, float b)
		{
			FEisel r = new FEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] - b;
			});


			return r;
		}

		public static FEisel operator + (FEisel a, FEisel b)
		{
			FEisel r = new FEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] + b.m [y, x];
			});


			return r;
		}


		public static FEisel operator - (FEisel a, FEisel b)
		{
			FEisel r = new FEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] - b.m [y, x];
			});


			return r;
		}


		public static FEisel operator * (FEisel a, float b)
		{
			FEisel r = new FEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] * b;
			});


			return r;
		}


		public static FEisel operator / (FEisel a, float b)
		{
			FEisel r = new FEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] / b;
			});


			return r;
		}

		public static FEisel operator * (FEisel a, FEisel b)
		{
			FEisel r = new FEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] * b.m [y, x];
			});


			return r;
		}


		public static FEisel operator / (FEisel a, FEisel b)
		{
			FEisel r = new FEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] / b.m [y, x];
			});

			return r;
		}



		public FEisel Invert ()
		{
			FEisel ret = new FEisel (Width, Height);

			ret.Clear ((x, y) => {
				return m [y, x].Invert;
			});

			return ret;
		}


		public FEisel SobelHorz ()
		{
			float[,] lens = new float[,]{ { 1, 2, 1 }, { 0, 0, 0 }, { -1, -2, -1 } };

			FEisel ret = new FEisel (Width, Height);

			for (int y=0; y<ret.Height; y++)
			{
				for (int x = 0; x < ret.Width; x++)
				{

					float r = 0, g = 0, b = 0, a = 0, d = 0;

					for (int yp = -1; yp <= 1; yp++)
					{
						int yy = y + yp;

						if (yy >= 0 && yy < ret.Height)
						{
							for (int xp = -1; xp <= 1; xp++)
							{
								int xx = x + xp;

								if (xx >= 0 && xx < ret.Width)
								{
									r += lens[yp + 1, xp + 1] * m[yy, xx].r;
									g += lens[yp + 1, xp + 1] * m[yy, xx].g;
									b += lens[yp + 1, xp + 1] * m[yy, xx].b;
									a += lens[yp + 1, xp + 1] * m[yy, xx].a;
									d++;

								}
							}
						}
					}

					ret.m[y,x] = new rgba_f(r, g, b, a);
				}
			};

			return ret;
		}


		public FEisel SobelVert ()
		{
			float[,] lens = new float[,]{ { 1, 0, -1 }, { 2, 0, -2 }, { 1, 0, -1 } };

			FEisel ret = new FEisel (Width, Height);

			for (int y = 0; y < ret.Height; y++)
			{
				for (int x = 0; x < ret.Width; x++)
				{

					float r = 0, g = 0, b = 0, a = 0, d = 0;

					for (int yp = -1; yp <= 1; yp++)
					{
						int yy = y + yp;

						if (yy >= 0 && yy < ret.Height)
						{
							for (int xp = -1; xp <= 1; xp++)
							{
								int xx = x + xp;

								if (xx >= 0 && xx < ret.Width)
								{
									r += lens[yp + 1, xp + 1] * m[yy, xx].r;
									g += lens[yp + 1, xp + 1] * m[yy, xx].g;
									b += lens[yp + 1, xp + 1] * m[yy, xx].b;
									a += lens[yp + 1, xp + 1] * m[yy, xx].a;
									d++;

								}
							}
						}
					}

					ret.m[y,x] = new rgba_f(r, g, b, a);

				}
			}

			return ret;
		}

		public static FEisel SobelCombine(FEisel sobelHorz, FEisel sobelVert)
		{
			FEisel Ret = new FEisel(sobelHorz.Width, sobelVert.Height);

			
			
			for (int y = 0; y < Ret.Height; y++)
			{
				for (int x = 0; x < Ret.Width; x++)
					//Ret.Clear((x, y) =>
				{
					rgba_f h = sobelHorz.m[y, x];
					rgba_f v = sobelVert.m[y, x];

					rgba_f r = new rgba_f((float) Math.Sqrt(h.r * h.r + v.r * v.r), (float) Math.Sqrt(h.g * h.g + v.g * v.g),
						(float) Math.Sqrt(h.b * h.b + v.b * v.b), (float) Math.Sqrt(h.a * h.a + v.a * v.a));

					Ret.m[y,x] = r;

				}
			}

			;

			return Ret;
		}

		public FEisel SinFilter ()
		{
			FEisel ret = new FEisel (Width, Height);

			ret.Fill ((x, y) => {
				return m [y, x].SinFilter ();

			});

			return ret;
		}

		public FEisel Interpolate (FEisel b, float q)
		{
			FEisel r = new FEisel (Width, Height);
			r.Fill ((x, y) => {
				return m [y, x].Interpolate (b.m [y, x], q);
			});

			return r;
		}


		public FEisel GreyScale ()
		{
			FEisel r = new FEisel (Width, Height);
			r.Fill ((x, y) => {
				return m [y, x].Greyscale;
			});

			return r;
		}

		public FEisel Clamp ()
		{
			FEisel r = new FEisel (Width, Height);
			r.Fill ((x, y) => {
				return m [y, x].Clamp;
			});

			return r;
		}

		public rgba_f InterpolPoint (float x, float y)
		{
			int X = (int)x;
			int Y = (int)y;

			float Xp = x - X;
			float Yp = y - Y;

			if (Xp == 0) {
				if (Yp == 0) {
					return m [Y, X];
				} else
					return m [Y, X].Interpolate (m [Y + 1, X], Yp);
			} else {
				if (Yp == 0) {
					return m [Y, X].Interpolate (m [Y, X + 1], Xp);
				} else {
					rgba_f a = m [Y, X].Interpolate (m [Y, X + 1], Xp);
					rgba_f b = m [Y + 1, X].Interpolate (m [Y + 1, X + 1], Xp);

					return a.Interpolate (b, Yp);
				}
			}


		}

		protected static void drawline(int xp, int x1, int x2, int y, rgba_f pixa, rgba_f pixb, float z1, float z2, FEisel targ, float [] zbuf)
		{
			int d = x1 - x2;
			if (d<0) d = -d;

			rgba_f pixo = pixb - pixa;

			float dp = 1 / (float) d;

			int x2_1 = x2 - x1;
			float z2_1 = z2 - z1;

			for (int q=0; q<d; q++)
			{
				float _q = q * dp;

				int x = x1 + (x2_1) * q / d;
				float z = z1 + (z2_1) * _q;

				if (z>zbuf[x])
				{
					zbuf[x] = z;

					rgba_f pix;// = pixa.Interpolate (pixb, q / (float)d);

					pix.r = pixa.r + pixo.r * _q;
					pix.g = pixa.g + pixo.g * _q;
					pix.b = pixa.b + pixo.b * _q;
					pix.a = pixa.a + pixo.a * _q;

					targ.m [y, x + xp] = pix;

				}
			}
		}

		public delegate bool PixPred(int x, int y);

		protected class _Utils
		{
			public delegate void scan(int x, int y);

			public class scanEntry
			{
				public int cur;
				public int low;
				public int high;
				public bool up = true;

				public int y;
			}
		}

		public void FloodFill(int x, int y, PixPred mask, PixOp set)
        {
            bool[,] m = new bool[Height, Width];

            List<_Utils.scanEntry> se = new List<_Utils.scanEntry>();

            int _x = x;
            int _y = y;

            do
            {
                int sx = _x;
                int sy = _y;

                bool f;

                f = true;

                while (_x >= 0 && f && !m[_y,_x])
                {
                    f = mask(_x, _y);
                    if (f)
                    {
                        this.m[_y,_x] = set(_x, _y);                        
                    }
                    m[_y, _x] = true;
                    _x--;
                }

                //_x++;

                int lx = _x;

                _x = sx + 1;
                f = true;

                while (_x < Width && f && !m[_y,_x])
                {
                    f = mask(_x, _y);
                    if (f)
                    {
                        this.m[_y,_x] = set(_x, _y);
                    }

                    m[_y, _x] = true;
                    _x++;
                }

                //_x++;

                int hx = _x;

                if (lx+1 < hx)
                {
                    _Utils.scanEntry s = new _Utils.scanEntry();
                    s.low = lx;
                    s.high = hx;
                    s.cur = lx;
                    s.y = _y;

                    se.Add(s);
                }

                bool r;
                do
                {
                                    
                    se[0].cur++;
                    _x = se[0].cur;
                    _y = se[0].y + (se[0].up ? -1 : 1);

                    r = (_y >=0 && _y<Height) && _x < se[0].high;

                    if (!r)
                    {
                        if (!se[0].up) se.RemoveAt(0);
                        else
                        {
                            se[0].up = false;
                            se[0].cur = se[0].low;
                        }
                    }
                    else r = (Bound(_x, _y) && !m[_y, _x]);
                } while (!r && se.Count > 0);

            } while (se.Count != 0);
        }

		
		public static float[,] Artif3d(FEisel inp, FEisel outp)
		{
			float[,] depth = new float[inp.Height, inp.Width];

			float WLength = (float) Math.Sqrt (3);

			_Threading.Batch.Distribute ((ly, hy,entry, p) => {
				for (int y=(int)ly; y < hy; y++)
				{
					for (int x=0; x < inp.Width; x++)
					{
						rgba_f pix = inp.m[y,x];
						depth[y,x] = (float) Math.Sqrt(pix.r * pix.r + pix.g * pix.g + pix.b * pix.b) / WLength;
					}
				}
				return null;
			}, 0, inp.Height, null);

			Artif3d(inp, outp, depth);

			return depth;
		}

		public static void Artif3d(FEisel inp, FEisel outp, float[,] _depth)
		{
			int height = inp.Height;

			rgba_f q = new rgba_f(0,0,0,0);

			int w = inp.Width;
			int sep = w / 25;

			_Threading.Batch.Distribute((ly,hy,entry, param)=>{
				
				int start = (int) ly;
				int end   = (int) hy;

				if (end > inp.Height) end = inp.Height;

				float [] depth = new float[8192];

				int [] loff = new int[8192];
				int [] roff = new int[8192];

				float [] lzbuf = new float[8192];
				float [] rzbuf = new float[8192];

				int x;

				for (int y=start; y < end; y++)
				{
					/*
					for (x=0; x < w; x++)
					{
						depth2[x] = _depth[y,x];

					}*/

					int p = 3;
					float _s = 0;
					int d = 0;

					for (x=0; x < p; x++)
					{	_s += _depth[y, x];
						d++;
					}

					for (x=0; x < w; x++)
					{
						if (x-p-1>=0) {_s -= _depth[y, x-p-1]; d--; }

						depth[x] = _s / d;

						if (x+p < w) { _s += _depth[y, x+p]; d ++; }

						loff[x] =  (int) (sep / 2-depth[x]* sep);
						roff[x] = -loff[x];

						lzbuf[x] = rzbuf[x]= float.MinValue;
					}
						
					for (int i=0; i < outp.Width; i++)
					{
						outp.m[y,i] = q;
					}


					int x1_1,x2_1=0;
					float z1_1,z2_1=0;

					rgba_f pixa_1, pixb_1 = q;

					int x1_2,x2_2=0;
					float z1_2,z2_2=0;

					rgba_f pixa_2, pixb_2 = q;


					for (x=0; x < w; x++)
					{
						x1_1 = x + loff[x];//lookup_x(x, inp.Width, sep, depth, loff);
						if (x1_1<0) x1_1 = 0; else if (x1_1>=w) x1_1 = w-1;

						z1_1 = depth[x];

						pixa_1 = inp.m[y,x];
						pixa_1.a = 1;

						x1_2 = x + roff[x];//lookup_x(x, w, sep, depth, roff);
						if (x1_2<0) x1_2 = 0; else if (x1_2>=w) x1_2 = w-1;

						z1_2 = depth[x];

						pixa_2 = inp.m[y,x];
						pixa_2.a = 1;

						if (x != 0)
						{
							drawline(0, x1_1, x2_1, y, pixa_1, pixb_1, z1_1, z2_1, outp, lzbuf);
							drawline(w, x1_2, x2_2, y, pixa_2, pixb_2, z1_2, z2_2, outp, rzbuf);
						}

						z2_1 = z1_1; x2_1 = x1_1;

						pixb_1 = pixa_1;

						z2_2 = z1_2; x2_2 = x1_2;

						pixb_2 = pixa_2;
					}
				}
				return null;
			}, 0, height, null);
		}

	}

}