// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using Cairo;
using Gdk;
using Gtk;
using Lightning;
using NewLib;

namespace TestNewLib
{
    public class FilterWindow : Gtk.Window
    {
        public DEisel src;
        public DEisel tsrc;

        public DEisel.Filter<rgba_d> filt;
        
        public FilterWindow() : base("FilterWindow")
        {
            _Threading.Batch.batch = new _Threading.Batch(8);
            
            Drawn += OnDrawn;
            src = new DEisel("/home/jwc/Pictures/Blue Frog.jpeg");
            DEisel t = new DEisel(512, 512 * src.Height / src.Width);
            t.Scale(src);
            src = t;
            
            
            tsrc = new DEisel(src.Width, src.Height);

            filt = new DEisel.Filter<rgba_d>();
            filt.m = new rgba_d[9, 9];
            for (int y = 0; y < 9; y++)
            {
                double v = (4 - Math.Abs(y - 4));
                double q = v / 4.0;
                //double q = 1.0 - (8-y) / 16.0;
                
                for (int x = -(int)v; x <= v; x++)
                {
                    filt.m[y, 4 + x] = new rgba_d(q, q, q, q);
                }
            }

            filt.cx = 4;
            filt.cy = 2;
        }
        private void OnDrawn(object o, DrawnArgs args)
        {
            Pixbuf pb = (Pixbuf)src;
            
            args.Cr.SetSourceRGBA(0,0,0, 1);
            args.Cr.Paint();
            NewLib.Drawing.DrawPixbuf(args.Cr, pb, new Rect(0,0,AllocatedWidth,AllocatedHeight).FitRect(new Rect(0,0,src.Width, src.Height)));

            args.Cr.Dispose();
        }

        public void OnIdle()
        {
            tsrc.Fill(new rgba_d(0,0,0,1));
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

            DEisel t = src;
            src = tsrc;
            tsrc = t;
            QueueDraw();
        }
    }
}