// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.IO;
using System.Reflection;
using System.Text;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;

using NewLib;
using Lightning;
using NewLib_Skia;
using SkiaSharp;

public class MainWindow 
{
	BEisel A;
	BEisel o1, o2, _o1, _o2;

	int w = 800, h = 600;

	public CrystalWindow wnd;

	public void TestAsciiBox()
	{
		char[,] buffer = new char[64, 64];

		Pnt2D_i cursor = new Pnt2D_i(0, 0);

		Pnt2D_i dir = new Pnt2D_i(1, 0);

		int L = 63;

		int cnt = 0;

		while (L > 0)
		{
			if (cnt == 0)
			{
				L--;
				cnt = 1;
			}
			else cnt--;

			int sn = -1; //(float) Math.Sin(th);
			int cs = 0; //(float) Math.Cos(th);

			Pnt2D_i coord = new Pnt2D_i(dir.x * cs - dir.y * sn, dir.y * cs + dir.x * sn);

			for (int i = 0; i < L; i++)
			{
				cursor += dir;
				buffer[cursor.y, cursor.x] = AsciiBox.self.GetAt(0, 0, coord.x, coord.y);
			}

			cursor += dir;

			buffer[cursor.y, cursor.x] = AsciiBox.self.GetAt(0, 0, dir.x + coord.x, dir.y + coord.y);

			sn = 1;
			dir = new Pnt2D_i(dir.x * cs - dir.y * sn, dir.y * cs + dir.x * sn);
		}

		for (int y = 0; y < buffer.GetLength(0); y++)
		{
			StringBuilder b = new StringBuilder();
			for (int x = 0; x < buffer.GetLength(1); x++)
			{
				char C = buffer[y, x];
				if (C == 0) C = '#';
				b.Append(C);
			}

			Console.WriteLine(b);
		}

	}

	public void TestTreeWriter()
	{
		TreeWriter tw = new TreeWriter();
		
		tw.scope_in();
		tw.WriteLine("X");
		tw.WriteLine("Y");
		
		tw.scope_in();
		tw.WriteLine("1");
		tw.WriteLine("2");
		tw.WriteLine("3");
		tw.scope_in();
		tw.WriteLine("B");
		tw.WriteLine("C");
		tw.WriteLine("D");
		tw.scope_out();
		tw.WriteLine("4");
		tw.WriteLine("5");
		tw.scope_out();
		tw.WriteLine("Q");

		tw.scope_in();
		tw.WriteLine("R");
		tw.scope_out();
		tw.scope_out();
		Console.WriteLine(tw.FinalString());
		
	}

	public MainWindow () 
	{
		wnd = CrystalWindow.Create(w, h, "TestNewLib");
		wnd.ApplicationRetain();
		
		TestTreeWriter();
		TestAsciiBox();
	
		wnd.OnDraw = OnDraw;
		wnd.OnIdle = OnIdle;
		wnd.OnClose = OnClose;
		
		//Test ();

		A = (BEisel) PixDataEisel.LoadFromFile(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Lion.jpg"), typeof(BEisel));
		
		BEisel B = new BEisel (A.Width * 2, A.Height);

		Random rand = new Random();

		for (int y = 0; y < B.Height; y++)
		{
			for (int x = 0; x < B.Width; x++)
			{
				B.m[y,x] = new rgba_b(rand.Next(0x100), rand.Next(0x100), rand.Next(0x100), 0xFF);
			}
		}
		
		Random random = new Random();

		double _x;
		double _y;
		
		_x = random.NextDouble();
		_y = random.NextDouble();

		w = A.Width;
		h = A.Height;

		o1 = new BEisel (w,h);
		o2 = new BEisel (A);

		_o1 = new BEisel (A);
		_o2 = new BEisel (A);

		o1.Clear ((x, y) => {
			rgba_b p1 = B.m[y,x];
			rgba_b p2 = B.m[y,x+o1.Width];

			return new rgba_b(p1.r, p2.g, p2.b, 0xFF);


		});

		o1 = B;
		
		BEisel t = new BEisel(w*2,h*2);
		
		t.Fill((x, y) =>
		{
			double xx = (x - t.Width / 2.0) / (t.Width / 2.0);
			double yy = (y - t.Height / 2.0) / (t.Height / 2.0);

			xx = Math.Abs(xx);
			yy = Math.Abs(yy);

			double q;
			
			if (xx < yy) q = xx;
			else q = yy;
			
			return new rgba_b(0x80, 0x80, 0x40).Interpolate(new rgba_b(0, 0, 0), q); 
			
		});
		
		t.Line(0,0,t.Width,t.Height, new rgba_b(0xFF,0xFF,0xFF));
		t.Line(t.Width,0,0,t.Height, new rgba_b(0xFF,0xFF,0xFF));

		o1.Blt(10,10, w/2, h/2, t, 10,10,t.Width-10,t.Height-10);

	}

	public void Test()
	{
		int xres = 2048;
		int yres = 768;

		Random rand = new Random ();

		BEisel R = new BEisel(xres, yres);

		BEisel I = new BEisel(xres / 2, yres);

		I.Clear ((x, y) => {
			rgba_b r = new rgba_b(rand);
			r.a = 0xFF;

			return r;
		});

		BEisel I2 = new BEisel (I.Width, I.Height);

		I.Smooth2 (I2, 5);

		double[,] depth = new double[I.Height, I.Width];

		int yc = I.Height / 2;
		int xc = I.Width / 2;

		for (int y = 0; y < I.Height; y++) {
			for (int x = 0; x < I.Width; x++) {
				int yy = y - yc;
				int xx = x - xc;

				double L = Math.Sqrt (xx * xx + yy * yy) / xc;

				depth [y, x] = (Math.Sin (L * Math.PI * 2 * 5) + 1) / 2.0;
			}
		}

		//BEisel.Artif3d (I2, R, depth, I2.Width / 25);

	}

	Random R = new Random();

	public DateTime Begin = DateTime.Now;
	
	
	public void OnIdle(CrystalWindow windowHandle)
	{
		wnd.QueueRedraw();
	}

	public double Time(VoidDelegate D)
	{
		DateTime A = DateTime.Now;
		D ();
		DateTime B = DateTime.Now;

		return (B - A).TotalSeconds;
	}
	
	private void OnClose(CrystalWindow windowHandle)
	{
		wnd.ApplicationRelease();
	}

	private void OnDraw(CrystalWindow windowHandle)
	{
		var pix = FixedPixDataRenderer.CreateFixed(w,h, Draw);
		wnd.PresentPix(ref pix);
	}

	private void Draw(SKCanvas canvas, SKImageInfo info)
	{
		canvas.Clear(SKColors.Red);
		
		PixDataEisel.WithBitmapView(o1, bitmap => canvas.DrawBitmap(bitmap, 0, 0));
		PixDataEisel.WithBitmapView(o2, bitmap => canvas.DrawBitmap(bitmap, o1.Width, 0));
	}
}
