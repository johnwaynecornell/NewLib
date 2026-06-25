// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using GLInterop;
using NewLib;
using System.Threading;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CrystalCatalystLibrary.net;
using CrystalOpenGL;
using CrystalSkia.net;
using SkiaSharp;
using Application = CrystalCatalystLibrary.net.Application;

public partial class MainWindow
{
	VAO v;
	VAO v2;
	
	public Silk.NET.OpenGL.GL _gl;
	
	private List<BasicVertex> world;

	public CrystalWindow wnd;
	
	public List<BasicVertex> world1 = new List<BasicVertex>();
	
	public List<BasicVertex> world2 = new List<BasicVertex>();

	public MainWindow ()
	{
		wnd = CrystalWindow.Create(800, 600, "testGLInterop");
		wnd.OnDraw = OnDraw;
		wnd.OnClose = OnClose;
		wnd.OnIdle = OnIdle;
		wnd.ApplicationRetain();
		bool success = wnd.GLInitVersioned(3, 3);
		if (!success) {
			Console.WriteLine("Failed to initialize OpenGL version 3.3");
			return;
		}
		
		_gl = Silk.NET.OpenGL.GL.GetApi(wnd.GLGetProcAddress);

		// Establish the modern GL path for GLInterop texture operations.
		GLInteropContext.Init(_gl);
	}

	private void OnIdle(CrystalWindow windowHandle)
	{
		if (!Init) return;
		wnd.QueueRedraw();
	}

	private void OnClose(CrystalWindow windowHandle)
	{
		wnd.ApplicationRelease();
	}

	public void buildWorld()
	{
		world = world1;
		
		Vec3D_d o1 = new Vec3D_d (-1, -1, -5, 1);
		Vec3D_d o2 = new Vec3D_d (1, -1, -5, 1);

		Vec3D_d v3 = new Vec3D_d(), v4 = new Vec3D_d();

		for (int i = 0; i < 100; i++) {
			double th = i / 100.0 * Math.PI / 2.0;
			th += Math.PI / 4 * 2;
			double s = Math.Sin (th)*5;
			double c = Math.Cos (th)*5;

			Vec3D_d v1 = new Vec3D_d (o1.x, o1.y + s, o1.z + c, 1);
			Vec3D_d v2 = new Vec3D_d (o2.x, o2.y + s, o2.z + c, 1);

			double ty = i / 100.0;
			double ty2 = (i+1) / 100.0;
			
			if (i > 0) {
				//Add (v3, 0, 0, v4, 1, 0, v2, 1, 1);
				//Add (v3, 0, 0, v1, 0, 1, v2, 1, 1);

				Add (v3, 0, ty, v4, 1, ty, v2, 1, ty2);
				Add (v3, 0, ty, v1, 0, ty2, v2, 1, ty2);
			}

			v3 = v1; v4 = v2;

		}

		ComputeNormals (world);
		B.Data (world.ToArray(), System.Runtime.InteropServices.Marshal.SizeOf(typeof(BasicVertex)) * world.Count);

		//B.Data(world.ToArray(), world.Count * Marshal.SizeOf(typeof(BasicVertex)));

		world = world2;
		
		Rectangle view = new Rectangle();

		view.Width = 10000;
		view.Height = 10000;

		double z = -25;
		
		int winW, winH;
		wnd.GetSize(out winW, out winH);
		camera.Compute((double)winW / winH, Eye.Mono);

		for ( z = -10; z >= -500; z -= 10)
		{
			Vec3D_d t = camera.CurrentFrustum.Perspective * new Vec3D_d(-10, -10, z, 1);
			Vec3D_d t2 = camera.CurrentFrustum.PerspectiveInverse * t;
			Console.WriteLine(z + "\t" + t + "\t"+t2);
		}

		z = -50.01;

		Vec3D_d _00 = camera.CurrentFrustum._Unproject(new Vec3D_d(0, 0, z, -z), view);
		Vec3D_d _10 = camera.CurrentFrustum._Unproject(new Vec3D_d(9999, 0, z, -z), view);
		Vec3D_d _01 = camera.CurrentFrustum._Unproject(new Vec3D_d(0, 9999, z, -z), view);
		Vec3D_d _11 = camera.CurrentFrustum._Unproject(new Vec3D_d(9999, 9999, z, -z), view);
		
		//_00.Z = _10.Z = _01.Z = _11.Z = z;
		
		//Add(new Vec3D_d(-10,-10,-10,1), 0, 0, new Vec3D_d(10,-10,-10,1),1,0, new Vec3D_d(-10,10,-10,1), 1, 0);
		//Add(new Vec3D_d(-10,10,-10,1), 1, 0, new Vec3D_d(10,-10,-10,1),1,0, new Vec3D_d(10,10,-10,1), 1, 1);
		
		Add(_00,0,0, _10, 1, 0, _01, 0, 1);
		Add(_10,1,0, _11, 1, 1, _01, 0, 1);
		
		ComputeNormals (world);
		B2.Data (world.ToArray(), System.Runtime.InteropServices.Marshal.SizeOf(typeof(BasicVertex)) * world.Count);
		

		//B2.Data(world.ToArray(), world.Count * Marshal.SizeOf(typeof(BasicVertex)));
	}

	public void Add(Vec3D_d a, double ax, double ay, Vec3D_d b, double bx, double _by, Vec3D_d c, double cx, double cy)
	{
		BasicVertex V = new BasicVertex();
		V.Position = a; V.Textel = new Pnt2D_d (ax, ay);
		world.Add (V);

		V.Position= b; V.Textel = new Vec2D_d (bx, _by);
		world.Add (V);

		V.Position = c; V.Textel = new Vec2D_d (cx, cy);
		world.Add (V);
	}

	//public Gl _gl;
	//public Gl.V3_0 gl;

	public bool Init = false;

	Shader fragShader;
	Shader vertShader;

	Program prog;

	Texture T;
	Texture T2;
	Texture T3;   // 16-bit SEisel demo

	// ── HUD overlay ───────────────────────────────────────────────────────────
	const int HudW = 300;
	const int HudH = 92;

	Texture? _hudTex;
	PixData  _hudPixData;          // CPU-side pixel buffer, redrawn each frame

	double   _fps;
	DateTime _fpsTimer   = DateTime.UtcNow;
	int      _fpsCount;

	Rectangle _viewport = new Rectangle();  // updated each frame

	public void DoInit()
	{
		if (Init)
			return;

		Init = true;

		fragShader = Shader.ShaderFromPath (Path.Combine(NewLib.Utils.CallerPath, "Fragment.Shader"), false);
		vertShader = Shader.ShaderFromPath (Path.Combine(NewLib.Utils.CallerPath, "Vertex.Shader"), true);

		prog = new Program (vertShader, fragShader);

		prog.Use ();

		T = new Texture (128, 128);
		rgba_b[,] Mem = new rgba_b[128, 128];

		Random r = new Random ();

		for (int y = 0; y < 128; y++)
			for (int x = 0; x < 128; x++) {
				byte _r = (byte) (x+y);
				byte _g = (byte)((x * y) * 255 / (127 * 127));
				byte _b = (byte)0;

				Mem [y, x] = new rgba_b (_r, _g, _b, 0xFF);
			}
		T.SetPixels(Mem);

		T2 = new Texture (128, 128);
		Mem = new rgba_b[128, 128];
		
		for (int y = 0; y < 128; y++)
		for (int x = 0; x < 128; x++)
		{
			byte _r = 0xFF;//(byte) (x+y);
			byte _g = (byte)(x);
			byte _b = (byte)(y);

			Mem [y, x] = new rgba_b (_r, _g, _b, 0xFF);
			
			if (y==0 || x ==0 || y ==127 || x==127) Mem[y,x] = new rgba_b(0x00,0x00,0xFF,0xFF);
			
			if ((y<5 && x<5) || (y>122&&x<5) || (y>122&&x>122) || (y<5&&x>122)) Mem[y,x] = new rgba_b(0x00,0xFF,0x00,0xFF);
			
			
		}
		T2.SetPixels(Mem);

		// ── SEisel (rgba:int16 / rgba_s) texture demo ─────────────────────────
		// Creates a 128×128 texture via the 16-bit pixel path through CrystalOpenGL.
		var sEisel = new SEisel(128, 128);
		for (int y = 0; y < 128; y++)
			for (int x = 0; x < 128; x++)
			{
				// Gradient: red increases left-to-right, green top-to-bottom, full alpha.
				ushort r16 = (ushort)(x * 0xFFFF / 127);
				ushort g16 = (ushort)(y * 0xFFFF / 127);
				sEisel.m[y, x] = new rgba_s(r16, g16, 0, 0xFFFF);
			}

		int top, bottom, left, right;

		top = 0;
		left = 0;
		bottom = sEisel.Height-1;
		right = sEisel.Width-1;

		for (int i=0; i<128; i+=16)
		{
			rgba_s blue = new rgba_s(0,0x8000,0xC000,0xFFFF);

			sEisel.Line( left + i, top, right, top + i, blue);
			sEisel.Line(  right, top + i, right - i, bottom, blue);
			sEisel.Line(  right - i, bottom, left, bottom - i, blue);
			sEisel.Line(  left, bottom - i, left + i, top, blue);
		}



		T3 = new Texture(128, 128, "rgba:int16");
		T3.SetPixels(sEisel);
		Console.WriteLine($"[testGLInterop] SEisel/rgba_s texture created: handle={T3.Handle}, format={T3.PixFormat}");

		// ── HUD overlay texture ───────────────────────────────────────────────
		// Allocate the CPU pixel buffer once (bgra:int8 for full alpha support in Skia).
		_hudPixData = FixedPixDataRenderer.CreateFixed(HudW, HudH);
		_hudTex     = new Texture(HudW, HudH, "bgra:int8");

		v = new VAO();
		
		B = Element.GetBuffer (prog, v, typeof(BasicVertex));
		
		v2 = new VAO();
		B2 = Element.GetBuffer (prog, v2, typeof(BasicVertex));

		buildWorld();

	}

	public GLInterop.Buffer B;
	public GLInterop.Buffer B2;

	public Pnt3D_d normal(Vec3D_d a, Vec3D_d b, Vec3D_d c)
	{
		Pnt3D_d r = new Pnt3D_d ();
		Vec3D_d V = b - a;
		Vec3D_d W = c - a;

		r.x = V.y * W.z - V.z * W.y;
		r.y = V.z * W.x - V.x * W.z;
		r.z = V.x * W.y - V.y * W.x;

		double d = Math.Sqrt (r.x * r.x + r.y * r.y + r.z * r.z);

		r.x /= d; r.y /= d; r.z /= d;

		return r;
	}

	public void ComputeNormals(List<BasicVertex> v)
	{
		int w = v.Count;


		int[] weight = new int[w];
		long[] _x = new long[w];
		long[] _y = new long[w];
		long[] _z = new long[w];

		for (int x = 0; x < w; x++) {
			BasicVertex _v = v [x];
			_v.Normal = new Pnt3D_d ();
			v [x] = _v;
		}

		int div = v.Count / 3;

		if (div == 0)
			div = 1;


		Lightning._Threading.Batch.DistributeUneven ((l, h, entry, q) => {
			int y, x;

			for (int i = (int)l * 3; i < (int)h * 3 && i < v.Count; i += 3) {
				Vec3D_d a;
				Vec3D_d b;
				Vec3D_d c;

				//y = indexes [i] / w;
				//x = indexes [i] % w;
				a = v [i].Position;
				//y = indexes [i + 1] / w;
				//x = indexes [i + 1] % w;
				b = v [i+1].Position;
				//y = indexes [i + 2] / w;
				//x = indexes [i + 2] % w;
				c = v [i+2].Position;

				Pnt3D_d n = Pnt3D_d.normal(a, b, c);

				long nx = (long)(n.x * 1000000);
				long ny = (long)(n.y * 1000000);
				long nz = (long)(n.z * 1000000);

				//y = indexes [i] / w;
				x = i;
				Interlocked.Add (ref _x [x], nx);
				Interlocked.Add (ref _y [x], ny);
				Interlocked.Add (ref _z [x], nz);
				Interlocked.Increment (ref weight [x]);
				//y = indexes [i + 1] / w;
				x = i + 1;
				Interlocked.Add (ref _x [x], nx);
				Interlocked.Add (ref _y [x], ny);
				Interlocked.Add (ref _z [x], nz);
				Interlocked.Increment (ref weight [x]);
				//y = indexes [i + 2] / w;
				x = i + 2;
				Interlocked.Add (ref _x [x], nx);
				Interlocked.Add (ref _y [x], ny);
				Interlocked.Add (ref _z [x], nz);
				Interlocked.Increment (ref weight [x]);
			}

			return null;
		}, 0, div, null);

		//for (int y=0; y<h; y++) {
		for (int x = 0; x < w; x++) {
			double d = 1.0 / (weight [x] * 1000000.0);

			BasicVertex _v = v [x];

			_v.Normal.x = _x [x] * d;
			_v.Normal.y = _y [x] * d;
			_v.Normal.z = _z [x] * d;
			v [x] = _v;

		}
		//}
	}

	Camera camera = new Camera(new Vec3D_d(0,0,2,1),
		new Vec3D_d(0,0,-1,0),
		new Vec3D_d(0,1,0,0), 50, Math.PI / 4, 2.0, 1, 500);

	public double Frac(double x)
	{
		return x - Math.Floor (x);
	}

	public int Frame = 0;
	
	private void OnDraw(CrystalWindow windowHandle)
	{
		wnd.GLMakeCurrent();

		bool rc = false;//base.OnExposeEvent (evnt);

		//GLInterop.GL.MakeContextCurrent(glwidget1._Display, glwidget1._Window, glwidget1.GLContext);
		
		if (!Init)
			DoInit ();
		
		Pnt3D_d lightDir = new Pnt3D_d ();
		lightDir.x = 0;
		lightDir.y = 0;
		lightDir.z = -1;

		//prog.Uniform ("lightDir", lightDir);
		
		rgba_d cl = new rgba_d (1, 0, 0, 1);

		int w, h;
		wnd.GetSize(out w, out h);

		GLInterop.GL.Viewport (0, 0, w, h);
		GLInterop.GL.ClearVars (ref cl, 1.0f);
		
		GL.BeginSceen3();

		prog.Use ();
		prog.Uniform ("lightDir", lightDir);

		Mat3D_d TreeM = Mat3D_d.Identity;
	

		Mat3D_d v = Mat3D_d.Identity;
		camera.Compute((double)w / h, Eye.Mono);

		v = camera.ViewMatrix;

		GLInterop.GL.LoadMatrix (prog.Handle, "projectionMatrix", ref camera.CurrentFrustum.Perspective);

		double d = .0001;// .5;//5;//40.0 / (F.far - F.near);

		double Sep = -1 / 8.0;
		double ATh = Math.PI / 64.0;

		ATh = ATh;

		double z2 = 8;

		//Frame++;

		double _z;
		
		_z = -1- (Math.Abs(Frac(Frame / 200.0)-.5)*2)*10;
		
		Sceen (v * Mat3D_d.translate(0,0,-z2) * Mat3D_d.rotate_zx(-ATh) * Mat3D_d.translate(0,0,z2)* Mat3D_d.translate(+Sep,0,_z)) ;
		GL.Finish();
		
		Mat3D_d t = Mat3D_d.translate(Sep, 0, _z) * Mat3D_d.Identity;
		
		Sceen2();

		Sceen3();

		GLInterop.GL.EndSceen ();
		
		Frame++;

		wnd.GLPresent();
	}
	
	public void Sceen(Mat3D_d v)
	{
		world = world1;
		prog.Use();
		T3.Sampler.Bind(T3);
		GLInterop.GL.LoadMatrix (prog.Handle, "modelViewMatrix", ref v);
		T3.Sampler.SamplerUniform(prog, "gSampler");
		B.Bind();
		B.Data (world.ToArray(), System.Runtime.InteropServices.Marshal.SizeOf(typeof(BasicVertex)) * world.Count);
		this.v.Bind();
		
		GL.DrawArrays (0, world.Count);

	}
	
	public void Sceen2()
	{
		world = world2;
		Mat3D_d v = Mat3D_d.Identity;
		prog.Use ();
		
		T2.Sampler.Bind(T2);
		GLInterop.GL.LoadMatrix (prog.Handle, "modelViewMatrix", ref v);

		T2.Sampler.SamplerUniform(prog, "gSampler");

		//B2.Bind();
		//B2.Data (world.ToArray(), System.Runtime.InteropServices.Marshal.SizeOf(typeof(BasicVertex)) * world.Count);
		
		this.v2.Bind();

		GL.DrawArrays (0, world.Count);

	}

	// ── HUD ──────────────────────────────────────────────────────────────────

	void UpdateHud()
	{
		// FPS tracking (updated ~2×/sec to keep the number readable).
		_fpsCount++;
		double elapsed = (DateTime.UtcNow - _fpsTimer).TotalSeconds;
		if (elapsed >= 0.5)
		{
			_fps = _fpsCount / elapsed;
			_fpsCount = 0;
			_fpsTimer = DateTime.UtcNow;
		}

		// Draw the HUD into the CPU pixel buffer using Skia.
		PixDataSkia.WithCanvasView(_hudPixData, (_, canvas) =>
		{
			
			canvas.Clear(SKColors.Transparent);

			// Glass panel background.
			var rect = new SKRect(1.5f, 1.5f, HudW - 1.5f, HudH - 1.5f);
			using var bgPaint = new SKPaint { IsAntialias = true };
			bgPaint.Color = new SKColor(8, 14, 28, 128);
			bgPaint.Style = SKPaintStyle.Fill;
			canvas.DrawRoundRect(rect, 10, 10, bgPaint);

			// Border.
			bgPaint.Color = new SKColor(70, 150, 240, 160);
			bgPaint.Style = SKPaintStyle.Stroke;
			bgPaint.StrokeWidth = 1.4f;
			canvas.DrawRoundRect(rect, 10, 10, bgPaint);

			// Top accent line.
			using var accentPaint = new SKPaint
			{
				Color       = new SKColor(100, 200, 255, 200),
				StrokeWidth = 2f,
				IsAntialias = true
			};
			canvas.DrawLine(12, 3, HudW - 12, 3, accentPaint);

			// Title.
			using var titleFont = new SKFont(SKTypeface.Default, 13f);
			using var titlePaint = new SKPaint { Color = new SKColor(150, 210, 255, 230), IsAntialias = true };
			canvas.DrawText("GLInterop Demo", 12, 21, titleFont, titlePaint);

			// FPS value with colour coding.
			var fpsColor = _fps >= 55 ? new SKColor(70,  230, 110, 255)
			             : _fps >= 30 ? new SKColor(255, 210,  50, 255)
			                          : new SKColor(255,  70,  70, 255);
			using var fpsFont  = new SKFont(SKTypeface.Default, 24f);
			using var fpsPaint = new SKPaint { Color = fpsColor, IsAntialias = true };
			canvas.DrawText($"{_fps:F1} fps", 12, 52, fpsFont, fpsPaint);

			// Frame counter (small, dimmed).
			using var frameFont  = new SKFont(SKTypeface.Default, 11f);
			using var framePaint = new SKPaint { Color = new SKColor(130, 150, 175, 175), IsAntialias = true };
			canvas.DrawText($"frame {Frame}", 12, 70, frameFont, framePaint);

			// FPS bar (thin progress bar at the bottom).
			float barX = 12f, barY = HudH - 13f;
			float barW = HudW - 24f, barH = 4f;
			using var barBg   = new SKPaint { Color = new SKColor(25, 35, 55, 180) };
			using var barFill = new SKPaint { Color = fpsColor };
			canvas.DrawRect(barX, barY, barW, barH, barBg);
			float fill = (float)Math.Clamp(_fps / 60.0, 0.0, 1.0);
			canvas.DrawRect(barX, barY, barW * fill, barH, barFill);
		});

		// Upload updated pixels to the GPU texture.
		// Route through unit 7 so WritePixels' save/restore cycle doesn't touch the units
		// that the JWC_GLStub per-handle sampler chain relies on (units 0-4).
		if (GLInteropContext.IsInitialized)
		{
			var silk = GLInteropContext.SilkGL;
			const int UploadUnit = 7;
			int prevActive = CrystalOpenGL.GLHelper.GetInteger(silk, Silk.NET.OpenGL.GetPName.ActiveTexture);
			silk.ActiveTexture(Silk.NET.OpenGL.TextureUnit.Texture0 + UploadUnit);
			GLTextureHelper.WritePixels(silk, _hudTex!.Handle, _hudPixData);
			silk.ActiveTexture((Silk.NET.OpenGL.TextureUnit)prevActive);
		}
		else
			_hudTex!.SetPixels(_hudPixData.pix_data);
	}

	void Sceen3()
	{
		if (_hudTex == null) return;

		int winW, winH;
		wnd.GetSize(out winW, out winH);

		_viewport.Width  = winW;
		_viewport.Height = winH;

		// Top-right corner with a small margin.
		int margin = 14;
		int hx = winW - HudW - margin;
		int hy = margin;

		UpdateHud();
		TextureQuad.DrawUnproject(_hudTex, camera, prog, hx, hy, HudW, HudH, -50.0, _viewport);
	}
}
