// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
	[Serializable]
	public struct hsv
	{
		public double H;
		public double S;
		public double V;
		public double A;

		public hsv(double H,double S, double V, double A)
		{
			this.H = H;
			this.S = S;
			this.V = V;
			this.A = A;
		}


		public static explicit operator hsv(rgba_d i)
		{
			hsv r = new hsv ();
			r.A = i.a;


			double h, s, v;

			double min, max, delta;

			min = Math.Min(Math.Min(i.r, i.g), i.b);
			max = Math.Max(Math.Max(i.r, i.g), i.b);

			// V
			v = max;

			delta = max - min;

			if (delta == 0) {
				r.H = 0;
				r.S = 0;
				r.V = i.r;

				return r;
			}

			// S
			if( max != 0 )
				s = delta / max;
			else {
				s = 0;
				h = -1;
				;//return new double[]{h,s,v};

				r.H = 0;
				r.S = 0;
				r.V = 0;

				return r;
			}

			// H
			if( i.r == max )
				h = ( i.g - i.b ) / delta; // between yellow & magenta
			else if( i.g == max )
				h = 2 + ( i.b - i.r ) / delta; // between cyan & yellow
			else
				h = 4 + ( i.r - i.g ) / delta; // between magenta & cyan

			if( h < 0 )
				h += 6;

			while (h > 6)
				h -= 6;
			
			r.H = h;// / 360.0 * Math.PI * 2.0;
			r.S = s;
			r.V = v;

			return r;
		}

		public static explicit operator rgba_d(hsv inp)
		{
			double      hh, p, q, t, ff;
			long        i;
			rgba_d         o = new rgba_d(0,0,0,inp.A);

			if(inp.S <= 0.0) {       // < is bogus, just shuts up warnings
				o.r = inp.V;
				o.g = inp.V;
				o.b = inp.V;
				return o;
			}
			hh = inp.H;// / (Math.PI *2) *360;
			while (hh >= 6.0) hh -= 6.0;
			while (hh < 0)
				hh += 6.0;
			
			i = (long)hh;
			ff = hh - i;
			p = inp.V * (1.0 - inp.S);
			q = inp.V * (1.0 - (inp.S * ff));
			t = inp.V * (1.0 - (inp.S * (1.0 - ff)));

			switch(i) {
			case 0:
				o.r = inp.V;
				o.g = t;
				o.b = p;
				break;
			case 1:
				o.r = q;
				o.g = inp.V;
				o.b = p;
				break;
			case 2:
				o.r = p;
				o.g = inp.V;
				o.b = t;
				break;

			case 3:
				o.r = p;
				o.g = q;
				o.b = inp.V;
				break;
			case 4:
				o.r = t;
				o.g = p;
				o.b = inp.V;
				break;
			case 5:
			default:
				o.r = inp.V;
				o.g = p;
				o.b = q;
				break;
			}
			return o;   

		}

	}
}

