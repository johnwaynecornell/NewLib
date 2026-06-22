// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using Lightning;

namespace NewLib
{
	[Serializable]
	public class SEisel : _Eisel
	{
		public override string PixelFormat => "rgba:int16";
		public override Array Memory => m;
		
		public delegate rgba_s PixOp (int x, int y);
		public delegate void Rgba_iToRgba_s(int r, int g, int b, int a, out rgba_s pix);

		public override Type PixelType => typeof(rgba_s);
		
		[ThreadStatic]
		public static Rgba_iToRgba_s DefaultClampMode = ConvRgba_iToRgba_s;

		public Rgba_iToRgba_s ClampMode = DefaultClampMode;

		public static void ConvRgba_iToRgba_s(int r, int g, int b, int a, out rgba_s pix)
		{
			if (r < 0)
				r = 0;
			else if (r > 0xFFFF)
				r = 0xFFFF;

			if (g < 0)
				g = 0;
			else if (g > 0xFFFF)
				g = 0xFFFF;

			if (b < 0)
				b = 0;
			else if (b > 0xFFFF)
				b = 0xFFFF;

			pix.r = (ushort) r;
			pix.g = (ushort) g;
			pix.b = (ushort) b;
			pix.a = (ushort) a;
		}

		public static void ConvRgba_iToRgba_sNoClamp(int r, int g, int b, int a, out rgba_s pix)
		{
			pix.r = (ushort)(r);
			pix.g = (ushort)(g);
			pix.b = (ushort)(b);
			pix.a = (ushort)(a);
		}

		public rgba_s[,] m;
		
		public rgba_s[,] _m
		{
			set {
				m = value;
			}
		}
		
		public SEisel (int width, int height)
		{
			Height = height;
			Width = width;

			_m = new rgba_s[Height, Width];
		}
		
		public SEisel (rgba_s[,] m, bool clone = false)
		{
			Height = m.GetLength(0);
			Width = m.GetLength(1);

			if (clone) _m = (rgba_s[,]) m.Clone();
			else _m = m;
		}
		
		public SEisel (SEisel Input)
		{
			Height = Input.Height;
			Width = Input.Width;

			_m = new rgba_s[Height, Width];

			progress = 0;

			_Threading.Batch.DistributeUneven ((ly, hy, e, p) => {
				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {

						rgba_s value = Input.m [y, x];
						/*
						double da = 1.0 - value.a;
						double sa = value.a;

						rgb a = m[y,x]; */
						m [y, x] = value;//new rgb(a.r * da + value.r * sa, a.g * da + value.g * sa, a.b * da + value.b * sa, sa);
					}

					System.Threading.Interlocked.Increment (ref progress);
				}
				return null;

			}, 0, Height, null);

		}
		
		~SEisel()
		{
			
		}

		public void Scale (SEisel Input)
		{
			Clear ((X, Y) => {
				return Input.m [Y * Input.Height / Height, X * Input.Width / Width];
			});
		}

		public void Blt(int x, int y, int w, int h, SEisel src, int sx, int sy, int sw, int sh, bool Alpha = true)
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
								rgba_s A = m[y1, x1];
								rgba_s B = src.m[y2, x2];

								A.r = (ushort)(A.r + ((B.r - A.r) * B.a / 0xFFFF));
								A.g = (ushort)(A.g + ((B.g - A.g) * B.a / 0xFFFF));
								A.b = (ushort)(A.b + ((B.b - A.b) * B.a / 0xFFFF));
								//A.a = (ushort)(A.a + ((B.a - A.a) * B.a / 0xFFFF));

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
		
		public static bool Resize(ref SEisel B, int Width, int Height)
		{
			if (B == null || B.Width != Width || B.Height != Height)
			{
				B = new SEisel(Width, Height);
				return true;
			}
			
			return false;
		}
		

		public SEisel Clone ()
		{
			SEisel r = new SEisel (Width, Height);

			_Threading.Batch.Distribute ((ly, hy, e, p) => {

				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {
						r.m [y, x] = m [y, x];
					}
				}

				return null;

			}, 0, Height, null);

			return r;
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

		public void Clear (SEisel value)
		{
			
			_Threading.Batch.Distribute ((ly, hy,entry, p) => {
				//JWC_Media.Fill((IntPtr)((long) b + ly * Stride), Width, (int)(hy=ly), Stride, ref value, 4);

				for (int y = (int)ly; y < (int)hy; y++)
				{
					for (int x = 0; x < Width; x++)
					{
						m[y, x] = value.m[y, x];
					}
				}

				return null;
			}, 0, Height, null);

		}

		public void Clear (rgba_s value)
		{
			progress = 0;

			//System.Runtime.InteropServices.GCHandle gc = System.Runtime.InteropServices.GCHandle.Alloc (value, System.Runtime.InteropServices.GCHandleType.Pinned);

			//IntPtr p = gc.AddrOfPinnedObject ();

			//JWC_Media.Fill((IntPtr)((long) b + 0 * Stride), Width, (int)(Height), Stride, ref value, 4);


			//if (value.a >= 0xFFFF) {
				_Threading.Batch.Distribute ((ly, hy, entry, param) =>
				{
					for (int y = (int)ly; y < (int)hy; y++)
					{
						for (int x = 0; x < Width; x++)
						{
							m[y, x] = value;
						}
					}

					return null;
				}, 0, Height, null);

			//gc.Free();
			/*} else {
				int da = 0xFFFF - value.a;
				int sa = value.a;

				da <<= 8;
				sa <<= 8;

				_Threading.Batch.DistributeUneven ((ly, hy, p) => {

					for (int y = (int)ly; y < (int)hy; y++) {
						for (int x = 0; x < Width; x++) {
							rgba_i a = (rgba_i) m [y, x];
							rgba_i b = (rgba_i) value;

							rgba_i r = a * da + b * sa;
							r.a = 0xFFFF00;

							m [y, x] = (rgba_s) r.Clamp();
						}
						System.Threading.Interlocked.Increment (ref progress);
					}

				}, 0, Height, null);
			}
			*/
		}

		public void Clear (PixOp op)
		{
			progress = 0;

			_Threading.Batch.DistributeUneven ((ly, hy, entry, p) => {
				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {

						rgba_s value = op (x, y);
						/*
						int da = (0xFFFF - value.a)<<8;
						int sa = value.a << 8;

						rgba_i a = (rgba_i) m [y, x];
						rgba_i b = (rgba_i) value;

						rgba_i r = a * da + b * sa;
						r.a = 0xFFFF00;

						m [y, x] = (rgba_s) r.Clamp();
						*/

						m[y,x] = value;
					}

					System.Threading.Interlocked.Increment (ref progress);
				}
				return null;
			}, 0, Height, null);

		}

		public void Fill(PixOp op)
		{
			progress = 0;

			_Threading.Batch.DistributeUneven ((ly, hy,entry, p) => {
				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {

						rgba_s value = op (x, y);
						/*
						int da = (0xFFFF - value.a)<<8;
						int sa = value.a << 8;

						rgba_i a = (rgba_i) m [y, x];
						rgba_i b = (rgba_i) value;

						rgba_i r = a * da + b * sa;
						r.a = 0xFFFF00;

						m [y, x] = (rgba_s) r.Clamp();
						*/

						m[y,x] = value;
					}

					System.Threading.Interlocked.Increment (ref progress);
				}
				return null;

			}, 0, Height, null);

		}


		public void Line (int x1, int y1, int x2, int y2, rgba_s c)
		{
			Differential d = new Differential (x1, x2, y1, y2);

			if (c.a >= 0xFFFF) {
				do {

					if (Bound (d.a, d.b)) {

						m [d.b, d.a] = c;
					}
					d.Step ();
				} while (d);
			} else {
				int da = (0xFFFF - c.a)<<8;
				int sa = c.a << 8;

				do {
					if (Bound (d.a, d.b)) {
						rgba_fixed a = (rgba_fixed) m [d.b, d.a];
						rgba_fixed b = (rgba_fixed) c;

						rgba_fixed r = a * da + b * sa;
						r.a = sa;

						ClampMode(r.r,r.g,r.b, r.a, out m [d.b, d.a]);
					}
					d.Step ();
				} while (d);
			}

		}

		public void Line (int x1, int y1, int x2, int y2, PixOp op)
		{
			Differential d = new Differential (x1, x2, y1, y2);

			do {

				if (Bound (d.a, d.b)) {
					rgba_fixed c = (rgba_fixed) op (d.a, d.b);
					rgba_fixed a = (rgba_fixed) m [d.b, d.a];

					int da = (0xFFFF - a.a)<<8;
					int sa = a.a << 8;

					rgba_fixed r = a * da + c * sa;
					r.a = sa;

					ClampMode(r.r,r.g,r.b,r.a, out m [d.b, d.a]);
				}
				d.Step ();
			} while (d);

		}

		public void Rect (int x1, int y1, int x2, int y2, PixOp op)
		{
			Line (x1, y1, x2, y1, op);
			Line (x2, y1, x2, y2, op);
			Line (x2, y2, x1, y2, op);
			Line (x1, y2, x1, y1, op);
		}


		public void Rect (int x1, int y1, int x2, int y2, rgba_s op)
		{
			Line (x1, y1, x2, y1, op);
			Line (x2, y1, x2, y2, op);
			Line (x2, y2, x1, y2, op);
			Line (x1, y2, x1, y1, op);
		}
		/*
		public SEisel Smooth (int gridSize)
		{
			return Smooth (new SEisel (Width, Height), gridSize);
		}
*/
		public SEisel Smooth (SEisel targ, int gridSize)
		{
			SEisel o = targ;

			_Threading.Batch.Distribute ((ly, hy, entry, param) => {

				rgba_fixed[,] buffer = new rgba_fixed[gridSize * 2 + 1, Width];
				int[,] weight = new int[gridSize * 2 + 1, Width];

				rgba_fixed[] sum = new rgba_fixed[Width];
				int[] sum_weight = new int[Width];

				int bpos = 0;

				rgba_fixed q;
				int d;
				int y, x;

				if (gridSize != 0) {
					for (y = (int)ly - gridSize; y < ly + gridSize; y++) {
						q.r = q.g = q.b = q.a = 0;
						d = 0;

						if (y >= 0 && y < Height) {

							for (x = 0; x < gridSize; x++) {
								q += (rgba_fixed) m [y, x];
								d++;
							}

							for (x = 0; x < Width; x++) {
								if (x + gridSize < Width) {
									q += (rgba_fixed) m [y, x + gridSize];
									d++;
								}

								sum [x] += q;
								sum_weight [x] += d;

								buffer [bpos, x] = q;
								weight [bpos, x] = d;

								if (x - gridSize >= 0) {
									q -= (rgba_fixed) m [y, x - gridSize];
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
							q += (rgba_fixed) m [y + gridSize, x];
							d++;

						}
					}

					for (x = 0; x < Width; x++) {
						if ((y + gridSize < Height) && (x + gridSize < Width)) {
							q += (rgba_fixed) m [y + gridSize, x + gridSize];
							d++;
						}

						sum [x] += q;
						sum_weight [x] += d;


						sum [x] -= buffer [bpos, x];
						sum_weight [x] -= weight [bpos, x];

						buffer [bpos, x] = q;
						weight [bpos, x] = d;

						rgba_fixed p = (sum [x] / (sum_weight [x]<<8));

						ClampMode(p.r,p.g,p.b,p.a, out o.m [y, x]);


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




		public SEisel Smooth2 (SEisel targ, int gridSize)
		{
			SEisel ret = targ;
			_Threading.Batch.DistributeUneven ((ly, hy, entry, p) => {

				for (int y = (int)ly; y < (int)hy; y++) {
					for (int x = 0; x < Width; x++) {
						rgba_fixed tot = new rgba_fixed (0, 0, 0, 0);
						int div = 0;

						for (int yy = y - gridSize; yy <= y + gridSize; yy++) {
							for (int xx = x - gridSize; xx <= x + gridSize; xx++) {
								if (Bound (xx, yy)) {
									tot += (rgba_fixed) m [yy, xx];
									div++;
								}
							}
						}

						rgba_fixed _p = (tot / (div << 8));

						ClampMode(_p.r,_p.g,_p.b,_p.a, out ret.m [y, x]);
					}
				}

				return null;
			}, 0, Height, null);

			return ret;

		}

		public void Filter (SEisel filter, bool Normalize, SEisel r)
		{
			int filtOffX = filter.Width / 2;
			int filtOffY = filter.Height / 2;

			//rgb White = new rgb (1, 1, 1, 1);

			r.Clear ((x, y) => {
				rgba_fixed d = new rgba_fixed ();
				rgba_fixed p = new rgba_fixed ();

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

				rgba_s o;
				ClampMode(p.r,p.g,p.b,p.a, out o);

				return o;

			});


		}
		
		/*
		public static DEisel operator + (DEisel a, double b)
		{
			DEisel r = new DEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] + b;
			});


			return r;
		}


		public static DEisel operator - (DEisel a, double b)
		{
			DEisel r = new DEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] - b;
			});


			return r;
		}

		public static DEisel operator + (DEisel a, DEisel b)
		{
			DEisel r = new DEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] + b.m [y, x];
			});


			return r;
		}


		public static DEisel operator - (DEisel a, DEisel b)
		{
			DEisel r = new DEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] - b.m [y, x];
			});


			return r;
		}


		public static DEisel operator * (DEisel a, double b)
		{
			DEisel r = new DEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] * b;
			});


			return r;
		}


		public static DEisel operator / (DEisel a, double b)
		{
			DEisel r = new DEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] / b;
			});


			return r;
		}

		public static DEisel operator * (DEisel a, DEisel b)
		{
			DEisel r = new DEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] * b.m [y, x];
			});


			return r;
		}


		public static DEisel operator / (DEisel a, DEisel b)
		{
			DEisel r = new DEisel (a.Width, a.Height);
			r.Clear ((x, y) => {
				return a.m [y, x] / b.m [y, x];
			});

			return r;
		}
		*/

		public void Invert (SEisel ret)
		{
			ret.Clear ((x, y) => {
				return m [y, x].Invert;
			});

		}

		public static bool SetSize(ref SEisel B, int w, int h)
		{
			Rgba_iToRgba_s clampMod;

			if (B == null || B.Width != w || B.Height != h) {
				if (B != null)
					clampMod = B.ClampMode;
				else
					clampMod = DefaultClampMode;
				
				B = new SEisel (w, h);
				B.ClampMode = clampMod;

				return true;
			}

			return false;
		}

		/*
		public DEisel SobelHorz ()
		{
			double[,] lens = new double[,]{ { 1, 2, 1 }, { 0, 0, 0 }, { -1, -2, -1 } };

			DEisel ret = new DEisel (Width, Height);

			ret.Clear ((x, y) => {

				double r = 0, g = 0, b = 0, d = 0;

				for (int yp = -1; yp <= 1; yp++) {
					int yy = y + yp;

					if (yy >= 0 && yy < ret.Height) {
						for (int xp = -1; xp <= 1; xp++) {
							int xx = x + xp;

							if (xx >= 0 && xx < ret.Width) {
								r += lens [yp + 1, xp + 1] * m [yy, xx].r;
								g += lens [yp + 1, xp + 1] * m [yy, xx].g;
								b += lens [yp + 1, xp + 1] * m [yy, xx].b;
								d++;

							}
						}
					}
				}

				return new rgb (r, g, b, 1.0);

			});

			return ret;
		}


		public DEisel SobelVert ()
		{
			double[,] lens = new double[,]{ { 1, 0, -1 }, { 2, 0, -2 }, { 1, 0, -1 } };

			DEisel ret = new DEisel (Width, Height);

			ret.Clear ((x, y) => {

				double r = 0, g = 0, b = 0, d = 0;

				for (int yp = -1; yp <= 1; yp++) {
					int yy = y + yp;

					if (yy >= 0 && yy < ret.Height) {
						for (int xp = -1; xp <= 1; xp++) {
							int xx = x + xp;

							if (xx >= 0 && xx < ret.Width) {
								r += lens [yp + 1, xp + 1] * m [yy, xx].r;
								g += lens [yp + 1, xp + 1] * m [yy, xx].g;
								b += lens [yp + 1, xp + 1] * m [yy, xx].b;
								d++;

							}
						}
					}
				}

				return new rgb (r, g, b, 1.0);

			});

			return ret;
		}

		public DEisel SinFilter ()
		{
			DEisel ret = new DEisel (Width, Height);

			ret.Clear ((x, y) => {
				return m [y, x].SinFilter ();

			});

			return ret;
		}

		public DEisel Interpolate (DEisel b, double q)
		{
			DEisel r = new DEisel (Width, Height);
			r.Clear ((x, y) => {
				return m [y, x].Interpolate (b.m [y, x], q);
			});

			return r;
		}


		public DEisel GreyScale ()
		{
			DEisel r = new DEisel (Width, Height);
			r.Clear ((x, y) => {
				return m [y, x].Greyscale;
			});

			return r;
		}

		public DEisel Clamp ()
		{
			DEisel r = new DEisel (Width, Height);
			r.Clear ((x, y) => {
				return m [y, x].Clamp ();
			});

			return r;
		}

		public rgb InterpolPoint (double x, double y)
		{
			int X = (int)x;
			int Y = (int)y;

			double Xp = x - X;
			double Yp = y - Y;

			if (Xp == 0) {
				if (Yp == 0) {
					return m [Y, X];
				} else
					return m [Y, X].Interpolate (m [Y + 1, X], Yp);
			} else {
				if (Yp == 0) {
					return m [Y, X].Interpolate (m [Y, X + 1], Xp);
				} else {
					rgb a = m [Y, X].Interpolate (m [Y, X + 1], Xp);
					rgb b = m [Y + 1, X].Interpolate (m [Y + 1, X + 1], Xp);

					return a.Interpolate (b, Yp);
				}
			}


		}
*/
		/*
		protected static void drawline(int xp, int x1, int x2, int y, rgba_s pixa, rgba_s pixb, double z1, double z2, SEisel targ, double [] zbuf)
		{
			int d = x1 - x2;
			if (d<0) d = -d;

			rgba_fixed _pixa = (rgba_fixed)pixa;
			rgba_fixed pixo = pixb - _pixa;

			double dp = 1.0 / d;

			int x2_1 = x2 - x1;
			double z2_1 = z2 - z1;

			for (int q=0; q<d; q++)
			{
				double _q = q * dp;

				int x = x1 + (x2_1) * q / d;
				double z = z1 + (z2_1) * _q;

				if (z>zbuf[x])
				{
					zbuf[x] = z;

					rgba_fixed pix;// = pixa.Interpolate (pixb, q / (double)d);

					pix.r = _pixa.r + pixo.r * q / d;
					pix.g = _pixa.g + pixo.g * q / d;
					pix.b = _pixa.b + pixo.b * q / d;
					pix.a = _pixa.a + pixo.a * q / d;

					targ.ClampMode (pix.r, pix.g, pix.b, pix.a, out targ.m [y, x + xp]);

				}
			}
		}

		public static double[,] Artif3d(SEisel inp, SEisel outp, int sep)
		{
			double[,] depth = new double[inp.Height, inp.Width];

			double WLength = Math.Sqrt ((0xFFFF*0xFFFF)*3);

			_Threading.Batch.Distribute ((ly, hy, entry, p) => {
				for (int y=(int)ly; y < hy; y++)
				{
					for (int x=0; x < inp.Width; x++)
					{
						rgba_s pix = inp.m[y,x];
						depth[y,x] = Math.Sqrt(pix.r * pix.r + pix.g * pix.g + pix.b * pix.b) / WLength;
					}
				}

				return null;
			}, 0, inp.Height, null);

			Artif3d(inp, outp, depth, sep);

			return depth;
		}
		
		public static void Artif3d(SEisel inp, SEisel outp, double[,] _depth, int sep)
		{
			int height = inp.Height;

			rgba_s q = new rgba_s(0,0,0,0);

			int w = inp.Width;

			IntPtr In = inp.GetBuffer ();
			IntPtr Out = outp.GetBuffer ();

			int InStride = inp.Width * 4;
			int OutStride = outp.Width * 4;
			
			_Threading.Batch.Distribute((ly,hy,entry, param)=>{
				JWC_Media.Artif3dSlice((int)ly, (int)hy, inp.Width, inp.Height, _depth, sep, In, InStride, Out, OutStride);
				return null;
			}, 0, height, null);

			//JWC_Media.Artif3dSlice((int)0, (int)inp.Height, inp.Width, inp.Height, _depth, sep, In, InStride, Out, OutStride);
		}*/

	}

}

