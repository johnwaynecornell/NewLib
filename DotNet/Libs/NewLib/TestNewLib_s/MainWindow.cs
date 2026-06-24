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

/// <summary>
/// Main window for the TestNewLib_s application.
/// Demonstrates the usage of SEisel (ushort-based pixel buffer) and its integration with SkiaSharp and CrystalCatalyst.
/// </summary>
public class MainWindow 
{
	/// <summary>Source image loaded from disk.</summary>
	SEisel A = null!;
	/// <summary>Processed versions of the source image: noise, interpolated, and HSV-shifted.</summary>
	SEisel o1 = null!, o2 = null!, hsvEisel = null!;

	/// <summary>Width and height of a single panel.</summary>
	int w = 400, h = 400;
	
	/// <summary>The main PixData buffer used for presentation to the window. This is allocated from unmanaged memory for efficiency.</summary>
	PixData mainPix = default!;

	/// <summary>Random number generator for noise and other effects.</summary>
	Random rand = new Random();

	/// <summary>Interpolation factor (0..1) controlled by mouse movement.</summary>
	double q = 0.5;
	/// <summary>Last used interpolation factor to avoid unnecessary updates.</summary>
	double lastQ = -1;

	/// <summary>Last time the FPS was updated.</summary>
	double lastTime = 0;
	/// <summary>Frame counter for FPS calculation.</summary>
	int frames = 0;

	/// <summary>The underlying CrystalWindow instance.</summary>
	public CrystalWindow wnd;

	/// <summary>
	/// Initializes a new instance of the <see cref="MainWindow"/> class.
	/// Loads the source image and sets up the window and event handlers.
	/// </summary>
	public MainWindow () 
	{
		// Load the image into an SEisel (ushort pixels)
		// We do this first to get the base dimensions
		try 
		{
			// LoadFromFile handles decoding and ushort conversion
			A = PixDataEisel.LoadFromFile<SEisel>(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Lion.jpg"));
			w = A.Width;
			h = A.Height;
		}
		catch (Exception e)
		{
			Console.WriteLine($"Error loading image: {e.Message}");
			// Fallback if image load fails
			w = 400;
			h = 400;
			A = new SEisel(w, h);
			A.Fill((x, y) => new rgba_s(0, 0xFFFF, 0, 0xFFFF)); // Bright green fallback
		}

		// Create the window. We'll show 4 panels side-by-side.
		wnd = CrystalWindow.Create(w * 4, h, "TestNewLib_s (ushort variety)");
		wnd.ApplicationRetain();
		
		// Set up event handlers
		wnd.OnDraw = OnDraw;
		wnd.OnIdle = OnIdle;
		wnd.OnClose = OnClose;
		wnd.OnResize = OnResize;
		wnd.OnMouseMove = OnMouseMove;

		// Initial allocation of our secondary buffers
		InitializeEisels(w, h);
	}

	/// <summary>
	/// Allocates and initializes the various SEisel buffers used for display.
	/// </summary>
	private void InitializeEisels(int width, int height)
	{
		// Create random ushort noise
		o1 = new SEisel(width, height);
		o1.Fill((x, y) => new rgba_s(rand.Next(0x10000), rand.Next(0x10000), rand.Next(0x10000), 0xFFFF));

		// Buffer for interpolation (will be updated in OnIdle/OnDraw based on 'q')
		o2 = new SEisel(width, height);
		
		// HSV visualization buffer
		hsvEisel = new SEisel(width, height);
		hsvEisel.Fill((x, y) => {
			// Sample from original image
			rgba_s p = GetSourcePixel(x, y, width, height);
			// Convert to double precision HSV
			hsv h = (hsv)(rgba_d)p;
			// Shift hue by 120 degrees (2.0 in the 0..6 range used by hsv struct)
			h.H = (h.H + 2.0) % 6.0;
			// Convert back to ushort RGBA via double precision
			rgba_d d = (rgba_d)h;
			return (rgba_s)d;
		});

		// Demonstrate SEisel drawing capabilities by adding a border and a cross
		rgba_s white = new rgba_s(0xFFFF, 0xFFFF, 0xFFFF, 0x8000); // semi-transparent white
		hsvEisel.Rect(0, 0, width - 1, height - 1, white);
		hsvEisel.Line(0, 0, width - 1, height - 1, white);
		hsvEisel.Line(width - 1, 0, 0, height - 1, white);
		
		// Force a full update of o2
		lastQ = -1;
	}

	/// <summary>
	/// Helper to sample from the original image 'A' with scaling.
	/// </summary>
	private rgba_s GetSourcePixel(int x, int y, int targetW, int targetH)
	{
		int sx = x * A.Width / targetW;
		int sy = y * A.Height / targetH;
		if (sx >= A.Width) sx = A.Width - 1;
		if (sy >= A.Height) sy = A.Height - 1;
		return A.m[sy, sx];
	}

	/// <summary>
	/// Handles the window resize event. Re-allocates the drawing buffer and panel images.
	/// </summary>
	private void OnResize(CrystalWindow windowHandle, int width, int height)
	{
		// Dispose previous buffer to prevent memory leaks
		if (mainPix) mainPix.Dispose();
		
		// FixPixDataRenderer allocates from unmanaged heap (HGlobal)
		// It is efficient to do this during resize and reuse the buffer in OnDraw.
		mainPix = FixedPixDataRenderer.CreateFixed(width, height, null);
		
		// Adjust panel sizes (4 panels wide)
		w = width / 4;
		h = height;
		if (w <= 0) w = 1;

		InitializeEisels(w, h);
		wnd.QueueRedraw();
	}

	/// <summary>
	/// Handles the mouse move event. Updates the interpolation factor 'q'.
	/// </summary>
	private void OnMouseMove(CrystalWindow windowHandle, int x, int y)
	{
		// Map mouse X position to 0..1 range across the entire window
		int totalW;
		int totalH;
		wnd.GetSize(out totalW, out totalH);
		
		if (totalW > 0)
			q = (double)x / totalW;
		
		if (q < 0) q = 0;
		if (q > 1) q = 1;
	}

	/// <summary>
	/// Handles the idle event. Updates the interpolated image if 'q' has changed.
	/// </summary>
	public void OnIdle(CrystalWindow windowHandle)
	{
		// If q has changed, update the interpolated buffer
		if (Math.Abs(q - lastQ) > 0.001)
		{
			o2.Fill((x, y) => {
				rgba_s p1 = GetSourcePixel(x, y, w, h);
				rgba_s p2 = p1.Invert;
				return p1.Interpolate(p2, q);
			});
			lastQ = q;
		}

		wnd.QueueRedraw();
	}

	/// <summary>
	/// Handles the window close event. Disposes of resources.
	/// </summary>
	private void OnClose(CrystalWindow windowHandle)
	{
		if (mainPix) mainPix.Dispose();
		wnd.ApplicationRelease();
	}

	/// <summary>
	/// Handles the window draw event. Renders the content into the main buffer.
	/// </summary>
	private void OnDraw(CrystalWindow windowHandle)
	{
		// Ensure we have a valid buffer to draw into
		if (!mainPix) return;

		// Use WithCanvasView to draw directly into our persistent unmanaged buffer.
		// This avoids allocating a new PixData on every frame.
		PixDataSkia.WithCanvasView(mainPix, (bitmap, canvas) => {
			Draw(canvas, bitmap.Info);
		});

		// Present the rendered buffer to the window
		wnd.PresentPix(ref mainPix);
		
		UpdateFps();
	}

	/// <summary>
	/// Updates the window title with the current FPS and interpolation factor.
	/// </summary>
	private void UpdateFps()
	{
		frames++;
		double currentTime = wnd.uptimeSeconds();
		if (currentTime - lastTime >= 1.0)
		{
			double fps = frames / (currentTime - lastTime);
			wnd.SetTitle($"TestNewLib_s (ushort) - {fps:F1} FPS - q: {q:F2}");
			frames = 0;
			lastTime = currentTime;
		}
	}

	/// <summary>
	/// Main rendering logic using SkiaSharp. Draws the panels and labels.
	/// </summary>
	private void Draw(SKCanvas canvas, SKImageInfo info)
	{
		canvas.Clear(SKColors.Black);
		
		// Draw the original ushort image on the left (scaled)
		PixDataEisel.WithBitmapView(A, bitmap => canvas.DrawBitmap(bitmap, new SKRect(0, 0, w, h)));

		// Draw the random ushort noise in the second panel
		PixDataEisel.WithBitmapView(o1, bitmap => canvas.DrawBitmap(bitmap, w, 0));
		
		// Draw the interpolated ushort image in the third panel
		PixDataEisel.WithBitmapView(o2, bitmap => canvas.DrawBitmap(bitmap, w * 2, 0));

		// Draw the HSV-shifted ushort image in the fourth panel
		PixDataEisel.WithBitmapView(hsvEisel, bitmap => canvas.DrawBitmap(bitmap, w * 3, 0));
		
		// Add some labels for clarity using Skia
		using var paint = new SKPaint
		{
			Color = SKColors.White,
			IsAntialias = true
		};

		using var font = new SKFont(SKTypeface.FromFamilyName("Arial", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright), 24);
		
		canvas.DrawText("Original", 10, 30, font, paint);
		canvas.DrawText("Noise", w + 10, 30, font, paint);
		canvas.DrawText("Interp (q)", w * 2 + 10, 30, font, paint);
		canvas.DrawText("HSV Shift + Draw", w * 3 + 10, 30, font, paint);
	}
}
