// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.IO;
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

		A = (BEisel) PixDataEisel.LoadFromFile("Lion.jpg", typeof(BEisel));
		
		//A = new BEisel ("/home/jwc/Pictures/Lion.jpg");
		/*
		FreeType.lib = new FreeType();
		
		Stream f = new FileStream("/home/jwc/src/MONO/AV/Graphics/JwCFreeType/ConvertBlbs/bin/Debug/Converted/TextArt_0001.blb", FileMode.Open);
		PrimativeIO IO = new PrimativeIO(f);
		String desc = (String) IO.Read(typeof(String));
		if (!desc.Equals("pathdata_blob")) throw new Exception();
		ulong ver = (ulong) IO.Read(typeof(ulong));

		if (ver != 0) throw new IOException();

		FreeType.Face face = new FreeType.Face(IO);
		PathAdapter _pa = new PathAdapter(IO);
		PathAdapter.dpdata[,] pdata = (PathAdapter.dpdata[,])IO.Read(typeof(PathAdapter.dpdata[,]));
                
		f.Close();
		*/
		
		/*
		Stream S;
		
		S = File.Create("test.blob");
		IO.stream = S;
		IO.Write("hello");
		IO.Write(A.m);
		IO.Flush();
		S.Close();
		
		
		IO = new PrimativeIO(null);
		S = File.Open("test.blob", FileMode.Open);
		IO.stream = S;
		String hello = (String) IO.Read(typeof(String));
		rgba_b[,] m = (rgba_b[,]) IO.Read(typeof(rgba_b[,]));
		S.Close();

		A = new BEisel(m);
*/		
		BEisel B = new BEisel (A.Width * 2, A.Height);

		//BEisel.Artif3d (A, B, A.Width / 25);

		Random rand = new Random();

		for (int y = 0; y < B.Height; y++)
		{
			for (int x = 0; x < B.Width; x++)
			{
				B.m[y,x] = new rgba_b(rand.Next(0x100), rand.Next(0x100), rand.Next(0x100), 0xFF);
			}
		}
		
		
		//pa.outputMatrix = Mat2D_d.scale(B.Width,B.Height);
		
		Random random = new Random();

		double _x;
		double _y;
		
		_x = random.NextDouble();
		_y = random.NextDouble();

		
		
		/*
		B.Clear((x, y) =>
		{
			Pnt2D_d p = new Pnt2D_d(x,y);
			double X;
			int I;
			pa.Nearest(p, out I, out X);

			X = Math.Abs(X) / 5.0;
			
			if (X>1) return new rgba_b(0,0,0xFF);

			return new rgba_b((int)(X*0xFF),(int)(0xFF-X*0xFF),0x00,0xFF);
		});
		*/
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

		//o1.Blt(20, 20, 128, 128, dollar,0,0,128,128);
		
		//o1.Clear (new rgba_b (0, 0, 0xFF));
		/*
		Random r = new Random ();
		_o1.Clear ((x, y) => {
			rgb q = new rgb(r);
			q.A = 1.0;

			return q;
		});

		_o1.Smooth2 (o1, 5);
*/
		//A.Clear (new rgb (1, 1, 1, 1));


		/*
		BEisel t;
		double T1 = Time(()=>{

			for (int i=0; i<100; i++)
			{
				_o1.Smooth2 (o1, 1);
				t = _o1; _o1 = o1; o1 = t;
			}
		});

		double T2 = Time (() => {

			for (int i=0; i<100; i++)
			{
				_o2.Smooth (o2, 1);

				t = _o2; _o2 = o2; o2 = t;
			}
		});

		double R = T1 / T2;
*/

		//_o1.Clear (new rgb (0, 0, 0, 1));
		/*
		_o1.Smooth2 (o1, 10);
		_o2.Smooth (o2, 10);

		o1.Clear ((x, y) => {
			rgb q = o1.m[y,x] - o2.m[y,x];
			q.r = Math.Abs(q.r);
			q.g = Math.Abs(q.g);
			q.b = Math.Abs(q.b);

			q.a *= 500;

			q.a = 1.0;

			return q;
		
		});*/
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
		/*
		for (int i = 0; i < 1000; i++) {
			_o1.m [R.Next (_o1.Height), R.Next (_o1.Width)] = new rgb (R);
		}*/

		double E = (DateTime.Now - Begin).TotalSeconds;

		double L = 10.0;

		if (E > L)
			E = 1.0;
		else
			E = E / L;

		/*
		_o1.Smooth2 (o1, (int) (100 - E*100));
//		BEisel t = _o1; _o1 = o1; o1 = t;

		o1.Clear ((x, y) => {
			rgb q = o1.m[y,x] - o2.m[y,x];
			q.r = o2.m[y,x].r + Math.Abs(q.r);
			q.g = o2.m[y,x].g + Math.Abs(q.g);
			q.b = o2.m[y,x].b + Math.Abs(q.b);

			//q *= 500;

			q.a = 1.0;

			return q;

		});*/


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
