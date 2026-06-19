// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using Lightning;
using NewLib_Skia;
using NewLib;
using SkiaSharp;

namespace TestNewLib
{
    public class FilterWindow 
    {
        public FEisel src;
        public FEisel tsrc;

        public Filter<rgba_f> filt;

        public CrystalWindow wnd;
        
        public FilterWindow() 
        {
            _Threading.Batch.batch = new _Threading.Batch(8);

            wnd = CrystalWindow.Create(1024, 768, "Filter Window");
            wnd.OnDraw += OnDraw;
            wnd.OnIdle += OnIdle;
                
            src = (FEisel) PixDataEisel.LoadFromFile("Blue Frog.jpeg", typeof(FEisel));
            
            FEisel t = new FEisel(512, 512 * src.Height / src.Width);
            t.Scale(src);
            src = t;
            
            
            tsrc = new FEisel(src.Width, src.Height);

            filt = new Filter<rgba_f>();
            filt.m = new rgba_f[9, 9];
            for (int y = 0; y < 9; y++)
            {
                float v = (4 - Math.Abs(y - 4));
                float q = v / 4.0f;
                //double q = 1.0 - (8-y) / 16.0;
                
                for (int x = -(int)v; x <= v; x++)
                {
                    filt.m[y, 4 + x] = new rgba_f(q, q, q, q);
                }
            }

            filt.cx = 4;
            filt.cy = 2;
        }

        
        private void OnDraw(CrystalWindow windowHandle)
        {
            int w, h;
            wnd.GetSize(out w, out h);
            var pix = FixedPixDataRenderer.CreateFixed(w, h, Draw);
            wnd.PresentPix(ref pix);
        }

        private void Draw(SKCanvas canvas, SKImageInfo info)
        {
            canvas.Clear(SKColors.Black);
            Rect r = new Rect(0,0,info.Width,info.Height).FitRect(new Rect(0,0,src.Width, src.Height));
            SKRect skRect = new SKRect((float) r.X, (float) r.Y, (float) (r.X + r.Width), (float) (r.Y + r.Height));
            PixDataEisel.WithBitmapView(src, (bmp) => canvas.DrawBitmap(bmp, skRect));
        }

        public void OnIdle(CrystalWindow windowHandle)
        {
            tsrc.Fill(new rgba_f(0,0,0,1));
            for (int y = 0; y < src.Height; y++)
            {
                for (int x = 0; x < src.Width; x++)
                {
                    int xx = x - src.Width / 2;
                    int yy = y - src.Height / 2;

                    double th = Math.Atan2(yy, xx)-Math.PI;

                    src.filter(filt, Mat2D_d.rotate_xy(th), tsrc, new Pnt2D_d(x, y));
                }
            }

            FEisel t = src;
            src = tsrc;
            tsrc = t;
            wnd.QueueRedraw();
        }
    }
}