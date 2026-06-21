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
	SEisel A;
	SEisel o1, o2;

	int w = 800, h = 600;

	public CrystalWindow wnd;

	public MainWindow () 
	{
		// Load the image into an SEisel (ushort pixels)
		// We do this first to get the dimensions
		try 
		{
			A = PixDataEisel.LoadFromFile<SEisel>("Lion.jpg");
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
			A.Fill((x, y) => new rgba_s(0, 0xFFFF, 0, 0xFFFF)); // Green fallback
		}

		wnd = CrystalWindow.Create(w * 3, h, "TestNewLib_s (ushort variety)");
		wnd.ApplicationRetain();
		
		wnd.OnDraw = OnDraw;
		wnd.OnIdle = OnIdle;
		wnd.OnClose = OnClose;
		
		// Create another SEisel and fill it with some random ushort data
		o1 = new SEisel (w, h);
		Random rand = new Random();

		o1.Fill((x, y) => {
			return new rgba_s(rand.Next(0x10000), rand.Next(0x10000), rand.Next(0x10000), 0xFFFF);
		});

		// Create a third SEisel and do some interpolation between the image and its inverse
		o2 = new SEisel (w, h);
		o2.Fill((x, y) => {
			double q = (double)x / w;
			rgba_s p1 = A.m[y, x];
			rgba_s p2 = p1.Invert;
			return p1.Interpolate(p2, q);
		});
	}

	public void OnIdle(CrystalWindow windowHandle)
	{
		wnd.QueueRedraw();
	}

	private void OnClose(CrystalWindow windowHandle)
	{
		wnd.ApplicationRelease();
	}

	private void OnDraw(CrystalWindow windowHandle)
	{
		var pix = FixedPixDataRenderer.CreateFixed(w * 3, h, Draw);
		wnd.PresentPix(ref pix);
	}

	private void Draw(SKCanvas canvas, SKImageInfo info)
	{
		canvas.Clear(SKColors.Black);
		
		// Draw the original ushort image on the left
		PixDataEisel.WithBitmapView(A, bitmap => canvas.DrawBitmap(bitmap, 0, 0));

		// Draw the random ushort noise in the middle
		PixDataEisel.WithBitmapView(o1, bitmap => canvas.DrawBitmap(bitmap, w, 0));
		
		// Draw the interpolated ushort image on the right
		PixDataEisel.WithBitmapView(o2, bitmap => canvas.DrawBitmap(bitmap, w * 2, 0));
	}
}
