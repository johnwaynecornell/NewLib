// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using Lightning;

namespace NewLib
{

	[Serializable]
	public class DEisel : _Eisel
	{
		public delegate rgba_d PixOp(int x, int y);

		public rgba_d[,] m;
		public Rect MyRect;

		public AlphaMode alphaMode = AlphaMode.SRC_ALPHA;

		public int mipLevel = 0;
		public DEisel mip = null;
		
		public override string PixelFormat => "rgba:float64";
		public override Array Memory => m;

		public override Type PixelType => typeof(rgba_d);
		
		
		public DEisel(int width, int height)
		{
			Height = height;
			Width = width;

			MyRect = new Rect(0, 0, Width, Height);

			m = new rgba_d[Height, Width];
		}

		public DEisel(rgba_d[,] m, bool clone = false)
		{
			Height = m.GetLength(0);
			Width = m.GetLength(1);

			if (clone) this.m = (rgba_d[,]) m.Clone();
			else this.m = m;
		}
		
		public DEisel(DEisel Input)
		{
			Height = Input.Height;
			Width = Input.Width;

			MyRect = new Rect(0, 0, Width, Height);

			m = new rgba_d[Height, Width];

			progress = 0;

			_Threading.Batch.DistributeUneven((ly, hy, entry, p) =>
			{
				for (int y = (int) ly; y < (int) hy; y++)
				{
					for (int x = 0; x < Width; x++)
					{

						rgba_d value = Input.m[y, x];
						/*
						double da = 1.0 - value.a;
						double sa = value.a;

						rgb a = m[y,x]; */
						m[y, x] =
							value; //new rgb(a.r * da + value.r * sa, a.g * da + value.g * sa, a.b * da + value.b * sa, sa);
					}

					System.Threading.Interlocked.Increment(ref progress);
				}

				return null;
			}, 0, Height, null);

		}
		
		public static bool Resize(ref DEisel B, int Width, int Height)
		{
			if (B == null || B.Width != Width || B.Height != Height)
			{
				B = new DEisel(Width, Height);
				return true;
			}

			return false;
		}

		~DEisel()
		{
			if (bufferAddr != (IntPtr) null)
			{
				gc.Free();
			}

		}

		public void Scale(DEisel Input)
		{
			Clear((X, Y) => { return Input.m[Y * Input.Height / Height, X * Input.Width / Width]; });
		}


		public DEisel Clone()
		{
			DEisel r = new DEisel(Width, Height);

			r.mipLevel = mipLevel;
			if (mip != null) r.mip = mip.Clone();
			
			_Threading.Batch.Distribute((ly, hy, entry, p) =>
			{

				for (int y = (int) ly; y < (int) hy; y++)
				{
					for (int x = 0; x < Width; x++)
					{
						r.m[y, x] = m[y, x];
					}
				}

				return null;
			}, 0, Height, null);

			return r;
		}

		public void Blt(int x, int y, int w, int h, DEisel src, int sx, int sy, int sw, int sh, bool Alpha = true)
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
								rgba_d A = m[y1, x1];
								rgba_d B = src.m[y2, x2];

								double a = A.a;
								A.r = (A.r + ((B.r - A.r) * B.a));
								A.g = (A.g + ((B.g - A.g) * B.a));
								A.b = (A.b + ((B.b - A.b) * B.a));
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

		public bool Bound(int x, int y)
		{
			if (x < 0 || x >= Width)
				return false;
			if (y < 0 || y >= Height)
				return false;

			return true;
		}

		[NonSerialized] public long progress = 0;

		public void Fill(rgba_d value)
		{
			AlphaMode old = alphaMode;
			alphaMode = AlphaMode.SRC;
			Clear(value);
			alphaMode = old;
		}


		public void Clear(rgba_d value)
		{
			progress = 0;

			if (value.a >= 1.0 || alphaMode == AlphaMode.SRC)
			{
				_Threading.Batch.DistributeUneven((ly, hy, entry, p) =>
				{

					for (int y = (int) ly; y < (int) hy; y++)
					{
						for (int x = 0; x < Width; x++)
						{
							m[y, x] = value;
						}

						System.Threading.Interlocked.Increment(ref progress);
					}

					return null;
				}, 0, Height, null);
			}
			else
			{
				double da = 1.0 - value.a;
				double sa = value.a;

				_Threading.Batch.DistributeUneven((ly, hy, entry, p) =>
				{

					for (int y = (int) ly; y < (int) hy; y++)
					{
						for (int x = 0; x < Width; x++)
						{
							rgba_d a = m[y, x];
							m[y, x] = new rgba_d(a.r * da + value.r * sa, a.g * da + value.g * sa,
								a.b * da + value.b * sa, sa);
						}

						System.Threading.Interlocked.Increment(ref progress);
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


		public void Clear(PixOp op)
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

							rgba_d value = op(x, y);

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

							rgba_d value = op(x, y);

							double da = 1.0 - value.a;
							double sa = value.a;

							rgba_d a = m[y, x];
							m[y, x] = new rgba_d(a.r * da + value.r * sa, a.g * da + value.g * sa,
								a.b * da + value.b * sa,
								sa);
						}

						System.Threading.Interlocked.Increment(ref progress);
					}

					return null;
				}, 0, Height, null);
			}

		}


		public void Line(int x1, int y1, int x2, int y2, rgba_d c)
		{
			Differential d = new Differential(x1, x2, y1, y2);

			if (c.a >= 1.0 || alphaMode == AlphaMode.SRC)
			{
				do
				{

					if (Bound(d.a, d.b))
					{

						m[d.b, d.a] = c;
					}

					d.Step();
				} while (d);
			}
			else
			{
				double da = 1.0 - c.a;
				double sa = c.a;

				do
				{
					if (Bound(d.a, d.b))
					{
						rgba_d a = m[d.b, d.a];
						m[d.b, d.a] = new rgba_d(a.r * da + c.r * sa, a.g * da + c.g * sa, a.b * da + c.b * sa, sa);
					}

					d.Step();
				} while (d);
			}

		}

		public void Line(int x1, int y1, int x2, int y2, PixOp op)
		{
			Differential d = new Differential(x1, x2, y1, y2);

			if (alphaMode == AlphaMode.SRC)
			{
				do
				{

					if (Bound(d.a, d.b))
					{
						rgba_d c = op(d.a, d.b);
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
						rgba_d c = op(d.a, d.b);
						rgba_d a = m[d.b, d.a];

						double da = 1.0 - c.a;
						double sa = c.a;

						m[d.b, d.a] = new rgba_d(a.r * da + c.r * sa, a.g * da + c.g * sa, a.b * da + c.b * sa, sa);
					}

					d.Step();
				} while (d);
			}

		}

		public void Rect(int x1, int y1, int x2, int y2, PixOp op)
		{
			Line(x1, y1, x2, y1, op);
			Line(x2, y1, x2, y2, op);
			Line(x2, y2, x1, y2, op);
			Line(x1, y2, x1, y1, op);
		}


		public void Rect(int x1, int y1, int x2, int y2, rgba_d op)
		{
			Line(x1, y1, x2, y1, op);
			Line(x2, y1, x2, y2, op);
			Line(x2, y2, x1, y2, op);
			Line(x1, y2, x1, y1, op);
		}

		public DEisel Smooth(int gridSize)
		{
			return Smooth(new DEisel(Width, Height), gridSize);
		}

		public DEisel Smooth2(DEisel targ, int gridSize)
		{
			DEisel o = targ;

			_Threading.Batch.Distribute((ly, hy, entry, param) =>
			{

				rgba_d[,] buffer = new rgba_d[gridSize * 2 + 1, Width];
				int[,] weight = new int[gridSize * 2 + 1, Width];

				rgba_d[] sum = new rgba_d[Width];
				int[] sum_weight = new int[Width];

				int bpos = 0;

				rgba_d q;
				int d;
				int y, x;

				if (gridSize != 0)
				{
					for (y = (int) ly - gridSize; y < ly + gridSize; y++)
					{
						q.r = q.g = q.b = q.a = 0.0;
						d = 0;

						if (y >= 0 && y < Height)
						{

							for (x = 0; x < gridSize; x++)
							{
								q += m[y, x];
								d++;
							}

							for (x = 0; x < Width; x++)
							{
								if (x + gridSize < Width)
								{
									q += m[y, x + gridSize];
									d++;
								}

								sum[x] += q;
								sum_weight[x] += d;

								buffer[bpos, x] = q;
								weight[bpos, x] = d;

								if (x - gridSize >= 0)
								{
									q -= m[y, x - gridSize];
									d--;
								}
							}
						}

						bpos = (bpos + 1) % (gridSize * 2 + 1);
					}
				}

				for (y = (int) ly; y < hy; y++)
				{
					q.r = q.g = q.b = q.a = 0.0;

					d = 0;

					if (y + gridSize < Height)
					{
						for (x = 0; x < gridSize; x++)
						{
							q += m[y + gridSize, x];
							d++;

						}
					}

					for (x = 0; x < Width; x++)
					{
						if ((y + gridSize < Height) && (x + gridSize < Width))
						{
							q += m[y + gridSize, x + gridSize];
							d++;
						}

						sum[x] += q;
						sum_weight[x] += d;


						sum[x] -= buffer[bpos, x];
						sum_weight[x] -= weight[bpos, x];

						buffer[bpos, x] = q;
						weight[bpos, x] = d;

						o.m[y, x] = sum[x] / sum_weight[x];


						if ((y + gridSize < Height) && (x - gridSize >= 0))
						{
							q -= m[y + gridSize, x - gridSize];
							d--;
						}
					}

					bpos = (bpos + 1) % (gridSize * 2 + 1);
				}

				return null;
			}, 0, Height, null);
			return o;
		}


		public DEisel Smooth(DEisel targ, int gridSize)
		{
			DEisel ret = targ;
			_Threading.Batch.DistributeUneven((ly, hy, entry, p) =>
			{

				for (int y = (int) ly; y < (int) hy; y++)
				{
					for (int x = 0; x < Width; x++)
					{
						rgba_d tot = new rgba_d(0, 0, 0, 0);
						double div = 0.0;

						for (int yy = y - gridSize; yy <= y + gridSize; yy++)
						{
							for (int xx = x - gridSize; xx <= x + gridSize; xx++)
							{
								if (Bound(xx, yy))
								{
									tot += m[yy, xx];
									div++;
								}
							}
						}

						ret.m[y, x] = tot / div;
					}
				}

				return null;
			}, 0, Height, null);

			return ret;

		}

		

		public rgba_d filter(Filter<rgba_d> filter, Mat2D_d orientation, Pnt2D_d pnt)
		{
			rgba_d counter = new rgba_d();
			rgba_d d = new rgba_d();

			for (int ty = 0; ty < filter.m.GetLength(0); ty++)
			{
				for (int tx = 0; tx < filter.m.GetLength(1); tx++)
				{
					Pnt2D_d p = orientation * new Pnt2D_d((tx - filter.cx), (ty - filter.cy));

					int xx = (int)(pnt.x  + p.x);
					int yy = (int)(pnt.y  + p.y);

					if (Bound(xx, yy))
					{
						rgba_d q = filter.m[ty, tx];
						counter += m[yy, xx] * q;
						d += q;
					}
				}

			}

			if (d.r == 0) d.r = 1.0;
			if (d.g == 0) d.g = 1.0;
			if (d.b == 0) d.b = 1.0;
			if (d.a == 0) d.a = 1.0;

			return counter / d;
		}
		
		public void filter(Filter<rgba_d> filter, Mat2D_d orientation, DEisel O, Pnt2D_d pnt)
		{
			O.m[(int) pnt.y, (int) pnt.x] = this.filter(filter, orientation, pnt);
		}
		
		public void filter(Filter<rgba_d> filter, Mat2D_d orientation, DEisel O)
		{
			O.Fill((x, y) =>
			{
				return this.filter(filter, orientation, new Pnt2D_d(x,y));
			});
		}
		
		
		
		

		public DEisel filter(DEisel filter, bool Normalize)
		{
			DEisel r = new DEisel(Width, Height);

			int filtOffX = filter.Width / 2;
			int filtOffY = filter.Height / 2;

			//rgb White = new rgb (1, 1, 1, 1);

			r.Clear((x, y) =>
			{
				rgba_d d = new rgba_d();
				rgba_d p = new rgba_d();

				for (int _y = 0; _y < filter.Height; _y++)
				{
					int yy = y + _y - filtOffY;

					if (yy >= 0 && yy < Height)
					{
						for (int _x = 0; _x < filter.Width; _x++)
						{
							int xx = x + _x - filtOffX;

							if (xx >= 0 && xx < Width)
							{
								p += m[yy, xx] * filter.m[_y, _x];
								d += filter.m[_y, _x];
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

		[NonSerialized] public byte[] interopBuffer = new byte[0];

		[NonSerialized] System.Runtime.InteropServices.GCHandle gc;

		[NonSerialized] public IntPtr bufferAddr = (IntPtr) 0;

		public int PrepDataRgba()
		{
			DEisel eisel = this;

			byte[] data;

			int l = eisel.Width * eisel.Height * 4;

			if (eisel.interopBuffer.Length < l)
			{
				eisel.interopBuffer = new byte[l];

				if (bufferAddr != (IntPtr) null)
				{
					gc.Free();
				}

				eisel.gc = System.Runtime.InteropServices.GCHandle.Alloc(eisel.interopBuffer,
					System.Runtime.InteropServices.GCHandleType.Pinned);

				bufferAddr = gc.AddrOfPinnedObject();
			}

			data = eisel.interopBuffer;

			_Threading.Batch.DistributeUneven((ly, hy, entry, p) =>
			{

				int c = (int) (ly * (eisel.Width << 2));

				for (int y = (int) ly; y < (int) hy; y++)
				{

					for (int x = 0; x < eisel.Width; x++)
					{
						rgba_d b = eisel.m[y, x]; //.Clamp();

						byte _r, _g, _b, _a;

						if (b.r <= 0)
							_r = 0;
						else if (b.r >= 1)
							_r = 0xFF;
						else
							_r = (byte) (b.r * 0xFF);
						if (b.g <= 0)
							_g = 0;
						else if (b.g >= 1)
							_g = 0xFF;
						else
							_g = (byte) (b.g * 0xFF);
						if (b.b <= 0)
							_b = 0;
						else if (b.b >= 1)
							_b = 0xFF;
						else
							_b = (byte) (b.b * 0xFF);
						if (b.a <= 0)
							_a = 0;
						else if (b.a >= 1)
							_a = 0xFF;
						else
							_a = (byte) (b.a * 0xFF);

						data[c++] = _r;
						data[c++] = _g;
						data[c++] = _b;
						data[c++] = _a;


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


		[NonSerialized] static double[] lev = null;

		public static DEisel operator +(DEisel a, double b)
		{
			DEisel r = new DEisel(a.Width, a.Height);
			r.Clear((x, y) => { return a.m[y, x] + b; });


			return r;
		}


		public static DEisel operator -(DEisel a, double b)
		{
			DEisel r = new DEisel(a.Width, a.Height);
			r.Clear((x, y) => { return a.m[y, x] - b; });


			return r;
		}

		public static DEisel operator +(DEisel a, DEisel b)
		{
			DEisel r = new DEisel(a.Width, a.Height);
			r.Clear((x, y) => { return a.m[y, x] + b.m[y, x]; });


			return r;
		}


		public static DEisel operator -(DEisel a, DEisel b)
		{
			DEisel r = new DEisel(a.Width, a.Height);
			r.Clear((x, y) => { return a.m[y, x] - b.m[y, x]; });


			return r;
		}


		public static DEisel operator *(DEisel a, double b)
		{
			DEisel r = new DEisel(a.Width, a.Height);
			r.Clear((x, y) => { return a.m[y, x] * b; });


			return r;
		}


		public static DEisel operator /(DEisel a, double b)
		{
			DEisel r = new DEisel(a.Width, a.Height);
			r.Clear((x, y) => { return a.m[y, x] / b; });


			return r;
		}

		public static DEisel operator *(DEisel a, DEisel b)
		{
			DEisel r = new DEisel(a.Width, a.Height);
			r.Clear((x, y) => { return a.m[y, x] * b.m[y, x]; });


			return r;
		}


		public static DEisel operator /(DEisel a, DEisel b)
		{
			DEisel r = new DEisel(a.Width, a.Height);
			r.Clear((x, y) => { return a.m[y, x] / b.m[y, x]; });

			return r;
		}



		public DEisel Invert()
		{
			DEisel ret = new DEisel(Width, Height);

			ret.Clear((x, y) => { return m[y, x].Invert; });

			return ret;
		}


		public DEisel SobelHorz()
		{
			double[,] lens = new double[,] {{1, 2, 1}, {0, 0, 0}, {-1, -2, -1}};

			DEisel ret = new DEisel(Width, Height);

			for (int y = 0; y < ret.Height; y++)
			{
				for (int x = 0; x < ret.Width; x++)
				{

					double r = 0, g = 0, b = 0, a = 0, d = 0;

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

					ret.m[y, x] = new rgba_d(r, g, b, a);
				}
			}

			;

			return ret;
		}


		public DEisel SobelVert()
		{
			double[,] lens = new double[,] {{1, 0, -1}, {2, 0, -2}, {1, 0, -1}};

			DEisel ret = new DEisel(Width, Height);

			for (int y = 0; y < ret.Height; y++)
			{
				for (int x = 0; x < ret.Width; x++)
				{

					double r = 0, g = 0, b = 0, a = 0, d = 0;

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

					ret.m[y, x] = new rgba_d(r, g, b, a);

				}
			}

			return ret;
		}

		public static DEisel SobelCombine(DEisel sobelHorz, DEisel sobelVert)
		{
			DEisel Ret = new DEisel(sobelHorz.Width, sobelVert.Height);
			
			for (int y = 0; y < Ret.Height; y++)
			{
				for (int x = 0; x < Ret.Width; x++)
					//Ret.Clear((x, y) =>
				{
					rgba_d h = sobelHorz.m[y, x];
					rgba_d v = sobelVert.m[y, x];

					rgba_d r = new rgba_d(Math.Sqrt(h.r * h.r + v.r * v.r), Math.Sqrt(h.g * h.g + v.g * v.g),
						Math.Sqrt(h.b * h.b + v.b * v.b), Math.Sqrt(h.a * h.a + v.a * v.a));

					Ret.m[y, x] = r;

				}
			}

			;

			return Ret;
		}

		public DEisel SinFilter()
		{
			DEisel ret = new DEisel(Width, Height);

			ret.Fill((x, y) => { return m[y, x].SinFilter(); });

			return ret;
		}

		public DEisel Interpolate(DEisel b, double q)
		{
			DEisel r = new DEisel(Width, Height);
			r.Fill((x, y) => { return m[y, x].Interpolate(b.m[y, x], q); });

			return r;
		}

		public void Bicubic(DEisel Out)
		{
			Out.Fill((x, y) =>
			{
				double xx = x * (Width-1) / (double)(Out.Width-1);
				double yy = y * (Height-1) / (double)(Out.Height-1);

				int A = (int)xx;
				double a = xx - Math.Truncate(xx);

				int B = (int)yy;
				double b = yy - Math.Truncate(yy);
				
				rgba_d top;

				if (a == 0) top = m[B, A];
				else top = m[B, A].Interpolate(m[B, A + 1], a);

				if (b == 0) return top;

				rgba_d bottom;

				if (a == 0) bottom = m[B + 1, A];
				else bottom = m[B + 1, A].Interpolate(m[B + 1, A + 1], a);

				return top.Interpolate(bottom, b);
			});
		}
		

		public DEisel GreyScale()
		{
			DEisel r = new DEisel(Width, Height);
			r.Fill((x, y) => { return m[y, x].Greyscale; });

			return r;
		}

		public DEisel Clamp()
		{
			DEisel r = new DEisel(Width, Height);
			r.Fill((x, y) => { return m[y, x].Clamp; });

			return r;
		}

		public rgba_d InterpolPoint(double x, double y)
		{
			int X = (int) x;
			int Y = (int) y;

			double Xp = x - X;
			double Yp = y - Y;

			if (Xp == 0)
			{
				if (Yp == 0)
				{
					return m[Y, X];
				}
				else
					return m[Y, X].Interpolate(m[Y + 1, X], Yp);
			}
			else
			{
				if (Yp == 0)
				{
					return m[Y, X].Interpolate(m[Y, X + 1], Xp);
				}
				else
				{
					rgba_d a = m[Y, X].Interpolate(m[Y, X + 1], Xp);
					rgba_d b = m[Y + 1, X].Interpolate(m[Y + 1, X + 1], Xp);

					return a.Interpolate(b, Yp);
				}
			}


		}

		protected static void drawline(int xp, int x1, int x2, int w, int y, rgba_d pixa, rgba_d pixb, double z1, double z2,
			DEisel targ, double[] zbuf)
		{
			int d = x1 - x2;
			if (d < 0) d = -d;

			rgba_d pixo = pixb - pixa;

			double dp = 1.0 / d;

			int x2_1 = x2 - x1;
			double z2_1 = z2 - z1;

			if (d == 0)
			{
				int x = x1;
				double z = z1;

				if (x>=0 && x<w && z < zbuf[x])
				{
					zbuf[x] = z;

					rgba_d pix; // = pixa.Interpolate (pixb, q / (double)d);

					pix.r = pixa.r;
					pix.g = pixa.g;
					pix.b = pixa.b;
					pix.a = pixa.a;

					targ.m[y, x + xp] = pix;
					
				}
			}
			else
			{
				for (int q = 0; q <= d; q++)
				{
					double _q = q * dp;

					int x = x1 + (x2_1) * q / d;
					double z = z1 + (z2_1) * _q;

					if (x>=0 && x<w && z < zbuf[x])
					{
						zbuf[x] = z;

						rgba_d pix; // = pixa.Interpolate (pixb, q / (double)d);

						pix.r = pixa.r + pixo.r * _q;
						pix.g = pixa.g + pixo.g * _q;
						pix.b = pixa.b + pixo.b * _q;
						pix.a = pixa.a + pixo.a * _q;

						targ.m[y, x + xp] = pix;

					}
				}
			}
		}

		protected static void drawline(int xp, int x1, int x2, int w, int y, rgba_d pixa, rgba_d pixb, double z1, double z2,
			DEisel targ, double[] zbuf, int _x, int[] cov)
		{
			int d = x1 - x2;
			if (d < 0) d = -d;

			rgba_d pixo = pixb - pixa;

			double dp = 1.0 / d;

			int x2_1 = x2 - x1;
			double z2_1 = z2 - z1;

			if (d == 0)
			{
				int x = x1;
				double z = z1;

				if (x>=0 && x<w && z < zbuf[x])
				{
					zbuf[x] = z;

					rgba_d pix; // = pixa.Interpolate (pixb, q / (double)d);

					pix.r = pixa.r;
					pix.g = pixa.g;
					pix.b = pixa.b;
					pix.a = pixa.a;

					targ.m[y, x + xp] = pix;

					cov[x] = _x;

				}
			}
			else
			{
				for (int q = 0; q <= d; q++)
				{
					double _q = q * dp;

					int x = x1 + (x2_1) * q / d;
					double z = z1 + (z2_1) * _q;

					if (x>=0 && x<w && z < zbuf[x])
					{
						cov[x] = _x;
						zbuf[x] = z;

						rgba_d pix; // = pixa.Interpolate (pixb, q / (double)d);

						pix.r = pixa.r + pixo.r * _q;
						pix.g = pixa.g + pixo.g * _q;
						pix.b = pixa.b + pixo.b * _q;
						pix.a = pixa.a + pixo.a * _q;

						targ.m[y, x + xp] = pix;

					}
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

				while (_x >= 0 && f && !m[_y, _x])
				{
					f = mask(_x, _y);
					if (f)
					{
						this.m[_y, _x] = set(_x, _y);
					}

					m[_y, _x] = true;
					_x--;
				}

				//_x++;

				int lx = _x;

				_x = sx + 1;
				f = true;

				while (_x < Width && f && !m[_y, _x])
				{
					f = mask(_x, _y);
					if (f)
					{
						this.m[_y, _x] = set(_x, _y);
					}

					m[_y, _x] = true;
					_x++;
				}

				//_x++;

				int hx = _x;

				if (lx + 1 < hx)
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

					r = (_y >= 0 && _y < Height) && _x < se[0].high;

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


		public static double[,] Artif3d(DEisel inp, DEisel outp)
		{
			double[,] depth = new double[inp.Height, inp.Width];

			double WLength = Math.Sqrt(3);

			_Threading.Batch.Distribute((ly, hy, entry, p) =>
			{
				for (int y = (int) ly; y < hy; y++)
				{
					for (int x = 0; x < inp.Width; x++)
					{
						rgba_d pix = inp.m[y, x];
						depth[y, x] = Math.Sqrt(pix.r * pix.r + pix.g * pix.g + pix.b * pix.b) / WLength;
					}
				}

				return null;
			}, 0, inp.Height, null);

			Artif3d(inp, outp, depth);

			return depth;
		}

		public static void Artif3d(DEisel inp, DEisel outp, double[,] _depth, bool smoothDepth = true)
		{
			int height = inp.Height;

			rgba_d q = new rgba_d(0, 0, 0, 0);

			int w = inp.Width;
			int sep = w / 25;

			//if (smoothDepth)
			{
				_Threading.Batch.Distribute((ly, hy, entry, param) =>
				{

					int start = (int) ly;
					int end = (int) hy;

					if (end > inp.Height) end = inp.Height;

					double[] depth = new double[8192];

					int[] loff = new int[8192];
					int[] roff = new int[8192];

					double[] lzbuf = new double[8192];
					double[] rzbuf = new double[8192];

					int x;
					for (int y = start; y < end; y++)
					{
						if (smoothDepth)
						{

							int p = 3;
							double _s = 0;
							int d = 0;

							for (x = 0; x < p; x++)
							{
								_s += _depth[y, x];
								d++;
							}

							for (x = 0; x < w; x++)
							{
								if (x - p - 1 >= 0)
								{
									_s -= _depth[y, x - p - 1];
									d--;
								}

								depth[x] = _s / d;

								if (x + p < w)
								{
									_s += _depth[y, x + p];
									d++;
								}

								loff[x] = (int)( /*sep / 2*/-depth[x] * sep);
								roff[x] = -loff[x];

								lzbuf[x] = rzbuf[x] = double.MaxValue;
							}
						}
						else
						{
							for (x = 0; x < w; x++)
							{

								depth[x] = _depth[y, x];
								loff[x] = (int) ( -depth[x] * sep);
								roff[x] = -loff[x];

								lzbuf[x] = rzbuf[x] = double.MaxValue;
							}
						}

						for (int i = 0; i < outp.Width; i++)
						{
							outp.m[y, i] = q;
						}

						int x1_1, x2_1 = 0;
						double z1_1, z2_1 = 0;

						rgba_d pixa_1, pixb_1 = q;

						int x1_2, x2_2 = 0;
						double z1_2, z2_2 = 0;

						rgba_d pixa_2, pixb_2 = q;


						for (x = 0; x < w; x++)
						{
							x1_1 = x + loff[x]; //lookup_x(x, inp.Width, sep, depth, loff);
							//if (x1_1 < 0) x1_1 = 0;
							//else if (x1_1 >= w) x1_1 = w-1;

							z1_1 = depth[x];

							pixa_1 = inp.m[y, x];
							//pixa_1.a = 1.0;

							x1_2 = x + roff[x]; //lookup_x(x, w, sep, depth, roff);
							//if (x1_2 < 0) x1_2 = 0;
							//else if (x1_2 >= w) x1_2 = w-1;

							z1_2 = depth[x];

							pixa_2 = inp.m[y, x];
							//pixa_2.a = 1.0;

							if (x != 0)
							{
								drawline(0, x1_1, x2_1, w, y, pixa_1, pixb_1, z1_1, z2_1, outp, lzbuf);
								drawline(w, x1_2, x2_2, w, y, pixa_2, pixb_2, z1_2, z2_2, outp, rzbuf);
							}

							z2_1 = z1_1;
							x2_1 = x1_1;

							pixb_1 = pixa_1;

							z2_2 = z1_2;
							x2_2 = x1_2;

							pixb_2 = pixa_2;
						}
					}

					return null;
				}, 0, height, null);
			}
			/*
			else
			{
				_Threading.Batch.Distribute((ly, hy, entry, param) =>
				{

					int start = (int) ly;
					int end = (int) hy;

					if (end > inp.Height) end = inp.Height;

					double[] depth = new double[8192];

					int[] loff = new int[8192];
					int[] roff = new int[8192];

					double[] lzbuf = new double[8192];
					double[] rzbuf = new double[8192];

					int x;

					for (int y = start; y < end; y++)
					{
			
						for (x = 0; x < w; x++)
						{

							depth[x] = _depth[y, x];
							loff[x] = (int) ( -_depth[y, x] * sep);
							roff[x] = -loff[x];

							lzbuf[x] = rzbuf[x] = double.MaxValue;
						}

						for (int i = 0; i < outp.Width; i++)
						{
							outp.m[y, i] = q;
						}


						int x1_1, x2_1 = 0;
						double z1_1, z2_1 = 0;

						rgba_d pixa_1, pixb_1 = q;

						int x1_2, x2_2 = 0;
						double z1_2, z2_2 = 0;

						rgba_d pixa_2, pixb_2 = q;


						for (x = 0; x < w; x++)
						{
							x1_1 = x + loff[x]; //lookup_x(x, inp.Width, sep, depth, loff);
							if (x1_1 < 0) x1_1 = 0;
							else if (x1_1 >= w) x1_1 = w - 1;

							z1_1 = depth[x];

							pixa_1 = inp.m[y, x];
							//pixa_1.a = 1.0;

							x1_2 = x + roff[x]; //lookup_x(x, w, sep, depth, roff);
							if (x1_2 < 0) x1_2 = 0;
							else if (x1_2 >= w) x1_2 = w - 1;

							z1_2 = depth[x];

							pixa_2 = inp.m[y, x];
							//pixa_2.a = 1.0;

							if (x != 0)
							{
								drawline(0, x1_1, x2_1, y, pixa_1, pixb_1, z1_1, z2_1, outp, lzbuf);
								drawline(w, x1_2, x2_2, y, pixa_2, pixb_2, z1_2, z2_2, outp, rzbuf);
							}

							z2_1 = z1_1;
							x2_1 = x1_1;

							pixb_1 = pixa_1;

							z2_2 = z1_2;
							x2_2 = x1_2;

							pixb_2 = pixa_2;
						}
					}

					return null;
				}, 0, height, null);
			}*/
		}

		public static void Artif3d_With_Pad(DEisel inp, DEisel outp, int Pad, double[,] _depth, int[,] coverage)
		{
			int height = inp.Height;

			rgba_d q = new rgba_d(0, 0, 0, 0);

			int w = inp.Width;
			int w2 = w + Pad * 2;
			
			int sep = w / 25;
			
			{
				_Threading.Batch.Distribute((ly, hy, entry, param) =>
				{

					int start = (int) ly;
					int end = (int) hy;

					if (end > inp.Height) end = inp.Height;

					double[] depth = new double[8192];

					int[] loff = new int[w];
					int[] roff = new int[w];

					double[] lzbuf = new double[w2];
					double[] rzbuf = new double[w2];

					int[] lcov = new int[w2];
					int[] rcov = new int[w2];
					
					int x;

					for (int y = start; y < end; y++)
					{
						for (x=0; x < w; x++)
						{
							depth[x] = _depth[y,x];
	
						}

						for (x = 0; x < w; x++)
						{

							loff[x] = (int) ( /*sep / 2*/-_depth[y, x] * sep);
							roff[x] = -loff[x];
						}

						for (x = 0; x < w2; x++)
						{
							lzbuf[x] = rzbuf[x] = double.MaxValue;
							lcov[x] = rcov[x] = -1;
						}

						for (int i = 0; i < outp.Width; i++)
						{
							outp.m[y, i] = q;
						}


						int x1_1, x2_1 = 0;
						double z1_1, z2_1 = 0;

						rgba_d pixa_1, pixb_1 = q;

						int x1_2, x2_2 = 0;
						double z1_2, z2_2 = 0;

						rgba_d pixa_2, pixb_2 = q;


						for (x = 0; x < w; x++)
						{
							x1_1 = Pad + x + loff[x]; //lookup_x(x, inp.Width, sep, depth, loff);
							//if (x1_1 < 0) x1_1 = 0;
							//else if (x1_1 >= w2) x1_1 = w2 - 1;

							z1_1 = depth[x];

							pixa_1 = inp.m[y, x];
							pixa_1.a = 1.0;

							x1_2 = Pad + x + roff[x]; //lookup_x(x, w, sep, depth, roff);
							//if (x1_2 < 0) x1_2 = 0;
							//else if (x1_2 >= w2) x1_2 = w2 - 1;

							z1_2 = depth[x];

							pixa_2 = inp.m[y, x];
							pixa_2.a = 1.0;

							if (x == 0)
							{
								z2_1 = z1_1;
								x2_1 = x1_1;

								pixb_1 = pixa_1;

								z2_2 = z1_2;
								x2_2 = x1_2;

								pixb_2 = pixa_2;
							}

							drawline(0, x1_1, x2_1, w2, y, pixa_1, pixb_1, z1_1, z2_1, outp, lzbuf, x, lcov);
							drawline(w2, x1_2, x2_2, w2, y, pixa_2, pixb_2, z1_2, z2_2, outp, rzbuf,x, rcov);
							
							z2_1 = z1_1;
							x2_1 = x1_1;

							pixb_1 = pixa_1;

							z2_2 = z1_2;
							x2_2 = x1_2;

							pixb_2 = pixa_2;
						}

						if (coverage != null)
						{
							for (x = 0; x < w; x++)
							{
								coverage[y, x] = 0;
							}

							for (x = 0; x < w2; x++)
							{
								int p = lcov[x];

								if (p != -1 && coverage[y, p] == 0)
								{
									coverage[y, p] = rcov.Contains(p) ? 1 : 0;
								}
							}
						}
					}

					return null;
				}, 0, height, null);

			}
		}
	}
}


