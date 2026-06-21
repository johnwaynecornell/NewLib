using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgbla_s
	{
	    public ushort r;
        public ushort g;
        public ushort b;
        public ushort l;
        public ushort a;
        
	
		public rgbla_s(rgbla_s a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    this.l = a.l;
		    this.a = a.a;
		    
		}

		public rgbla_s(int r,int g,int b,int l,int a)
		{
		    this.r = (ushort)r;
		    this.g = (ushort)g;
		    this.b = (ushort)b;
		    this.l = (ushort)l;
		    this.a = (ushort)a;
		    
		}

        
        
		public rgbla_s(int r,int g,int b,int l)
		{
		    this.r = (ushort)r;
		    this.g = (ushort)g;
		    this.b = (ushort)b;
		    this.l = (ushort)l;
		    this.a = 0xFFFF;
		}
        

		public rgbla_s(Random rand)
		{
		    this.r = (ushort) rand.Next(0x10000);
        	this.g = (ushort) rand.Next(0x10000);
        	this.b = (ushort) rand.Next(0x10000);
        	this.l = (ushort) rand.Next(0x10000);
        	this.a = (ushort) rand.Next(0x10000);
        	
		}

        
		public rgbla_s(Random rand, int a)
		{
			this.r = (ushort) rand.Next(0x10000);
            this.g = (ushort) rand.Next(0x10000);
            this.b = (ushort) rand.Next(0x10000);
            this.l = (ushort) rand.Next(0x10000);
            this.a = (ushort)a;
		}
		

		public static bool operator==(rgbla_s A, rgbla_s B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            if (A.l != B.l) return false;
            if (A.a != B.a) return false;
            
			return true;
		}

		public static bool operator!=(rgbla_s A, rgbla_s B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (rgbla_s) obj == this;
		}
		
		public static rgbla_s operator +(rgbla_s a, ushort b)
		{
			return new rgbla_s (a.r + b,a.g + b,a.b + b,a.l + b,a.a + b);
		}

		public static rgbla_s operator -(rgbla_s a, ushort b)
		{
			return new rgbla_s (a.r - b,a.g - b,a.b - b,a.l - b,a.a - b);
		}

		public static rgbla_s operator +(rgbla_s a, rgbla_s b)
		{
			return new rgbla_s (a.r + b.r,a.g + b.g,a.b + b.b,a.l + b.l,a.a + b.a);
		}

		public static rgbla_s operator -(rgbla_s a, rgbla_s b)
		{
			return new rgbla_s (a.r - b.r,a.g - b.g,a.b - b.b,a.l - b.l,a.a - b.a);
		}
		
		public static rgbla_s operator *(rgbla_s a, ushort b)
        {
            return new rgbla_s (a.r * b,a.g * b,a.b * b,a.l * b,a.a * b);
        }

        public static rgbla_s operator /(rgbla_s a, ushort b)
        {
            return new rgbla_s (a.r / b,a.g / b,a.b / b,a.l / b,a.a / b);
        }

        public static rgbla_s operator *(rgbla_s a, rgbla_s b)
        {
            return new rgbla_s (a.r * b.r,a.g * b.g,a.b * b.b,a.l * b.l,a.a * b.a);
        }

        public static rgbla_s operator /(rgbla_s a, rgbla_s b)
        {
            return new rgbla_s (a.r / b.r,a.g / b.g,a.b / b.b,a.l / b.l,a.a / b.a);
        }
        
        public static explicit operator rgb_b(rgbla_s q)
{
	return new rgb_b((byte)(q.r * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.g * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.b * q.l /0xFFFF * 0xFF / 0xFFFF));
}
public static explicit operator bgr_b(rgbla_s q)
{
	return new bgr_b((byte)(q.r * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.g * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.b * q.l /0xFFFF * 0xFF / 0xFFFF));
}
public static explicit operator argb_b(rgbla_s q)
{
	return new argb_b((byte)(q.r * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.g * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.b * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.a * q.l /0xFFFF * 0xFF / 0xFFFF));
}
public static explicit operator abgr_b(rgbla_s q)
{
	return new abgr_b((byte)(q.r * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.g * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.b * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.a * q.l /0xFFFF * 0xFF / 0xFFFF));
}
public static explicit operator rgba_b(rgbla_s q)
{
	return new rgba_b((byte)(q.r * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.g * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.b * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.a * q.l /0xFFFF * 0xFF / 0xFFFF));
}
public static explicit operator rgbla_b(rgbla_s q)
{
	return new rgbla_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF), (byte)(q.l * 0xFF / 0xFFFF), (byte)(q.a * 0xFF / 0xFFFF));
}
public static explicit operator bgra_b(rgbla_s q)
{
	return new bgra_b((byte)(q.r * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.g * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.b * q.l /0xFFFF * 0xFF / 0xFFFF), (byte)(q.a * q.l /0xFFFF * 0xFF / 0xFFFF));
}
public static explicit operator lum_b(rgbla_s q)
{
	return new lum_b((byte)(q.d / rgbla_s.Sqrt3 * 0xFF / 0xFFFF));
}
public static explicit operator rgb_s(rgbla_s q)
{
	return new rgb_s((ushort)(q.r * q.l /0xFFFF), (ushort)(q.g * q.l /0xFFFF), (ushort)(q.b * q.l /0xFFFF));
}
public static explicit operator bgr_s(rgbla_s q)
{
	return new bgr_s((ushort)(q.r * q.l /0xFFFF), (ushort)(q.g * q.l /0xFFFF), (ushort)(q.b * q.l /0xFFFF));
}
public static implicit operator argb_s(rgbla_s q)
{
	return new argb_s((ushort)(q.r * q.l /0xFFFF), (ushort)(q.g * q.l /0xFFFF), (ushort)(q.b * q.l /0xFFFF), (ushort)(q.a * q.l /0xFFFF));
}
public static implicit operator abgr_s(rgbla_s q)
{
	return new abgr_s((ushort)(q.r * q.l /0xFFFF), (ushort)(q.g * q.l /0xFFFF), (ushort)(q.b * q.l /0xFFFF), (ushort)(q.a * q.l /0xFFFF));
}
public static implicit operator rgba_s(rgbla_s q)
{
	return new rgba_s((ushort)(q.r * q.l /0xFFFF), (ushort)(q.g * q.l /0xFFFF), (ushort)(q.b * q.l /0xFFFF), (ushort)(q.a * q.l /0xFFFF));
}
public static implicit operator bgra_s(rgbla_s q)
{
	return new bgra_s((ushort)(q.r * q.l /0xFFFF), (ushort)(q.g * q.l /0xFFFF), (ushort)(q.b * q.l /0xFFFF), (ushort)(q.a * q.l /0xFFFF));
}
public static explicit operator lum_s(rgbla_s q)
{
	return new lum_s((ushort)(q.d / rgbla_s.Sqrt3));
}
public static explicit operator rgb_d(rgbla_s q)
{
	return new rgb_d((double)(q.r * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.g * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.b * q.l /0xFFFF * 1 / (double)0xFFFF));
}
public static explicit operator bgr_d(rgbla_s q)
{
	return new bgr_d((double)(q.r * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.g * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.b * q.l /0xFFFF * 1 / (double)0xFFFF));
}
public static implicit operator argb_d(rgbla_s q)
{
	return new argb_d((double)(q.r * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.g * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.b * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.a * q.l /0xFFFF * 1 / (double)0xFFFF));
}
public static implicit operator abgr_d(rgbla_s q)
{
	return new abgr_d((double)(q.r * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.g * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.b * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.a * q.l /0xFFFF * 1 / (double)0xFFFF));
}
public static implicit operator rgba_d(rgbla_s q)
{
	return new rgba_d((double)(q.r * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.g * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.b * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.a * q.l /0xFFFF * 1 / (double)0xFFFF));
}
public static implicit operator rgbla_d(rgbla_s q)
{
	return new rgbla_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF), (double)(q.l * 1 / (double)0xFFFF), (double)(q.a * 1 / (double)0xFFFF));
}
public static implicit operator bgra_d(rgbla_s q)
{
	return new bgra_d((double)(q.r * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.g * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.b * q.l /0xFFFF * 1 / (double)0xFFFF), (double)(q.a * q.l /0xFFFF * 1 / (double)0xFFFF));
}
public static explicit operator lum_d(rgbla_s q)
{
	return new lum_d((double)(q.d / rgbla_s.Sqrt3 * 1 / (double)0xFFFF));
}
public static explicit operator rgb_f(rgbla_s q)
{
	return new rgb_f((float)(q.r * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.g * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.b * q.l /0xFFFF * 1 / (float)0xFFFF));
}
public static explicit operator bgr_f(rgbla_s q)
{
	return new bgr_f((float)(q.r * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.g * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.b * q.l /0xFFFF * 1 / (float)0xFFFF));
}
public static implicit operator argb_f(rgbla_s q)
{
	return new argb_f((float)(q.r * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.g * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.b * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.a * q.l /0xFFFF * 1 / (float)0xFFFF));
}
public static implicit operator abgr_f(rgbla_s q)
{
	return new abgr_f((float)(q.r * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.g * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.b * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.a * q.l /0xFFFF * 1 / (float)0xFFFF));
}
public static implicit operator rgba_f(rgbla_s q)
{
	return new rgba_f((float)(q.r * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.g * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.b * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.a * q.l /0xFFFF * 1 / (float)0xFFFF));
}
public static implicit operator rgbla_f(rgbla_s q)
{
	return new rgbla_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF), (float)(q.l * 1 / (float)0xFFFF), (float)(q.a * 1 / (float)0xFFFF));
}
public static implicit operator bgra_f(rgbla_s q)
{
	return new bgra_f((float)(q.r * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.g * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.b * q.l /0xFFFF * 1 / (float)0xFFFF), (float)(q.a * q.l /0xFFFF * 1 / (float)0xFFFF));
}
public static explicit operator lum_f(rgbla_s q)
{
	return new lum_f((float)(q.d / rgbla_s.Sqrt3 * 1 / (float)0xFFFF));
}

        
        
        
        public const ushort HalfPI = (ushort) (Math.PI / 2.0);

		public rgbla_s SinFilter()
		{
			return new rgbla_s ((ushort)Math.Sin (r * HalfPI), (ushort)Math.Sin (g * HalfPI), (ushort)Math.Sin (b * HalfPI), l, a);
		}
		
		

	    public rgbla_s Clamp
	    {
	        get
	        {
	            ushort rt = r;
	            if (rt<0) rt = 0;
	            if (rt>1) rt = 1;
	            ushort gt = g;
	            if (gt<0) gt = 0;
	            if (gt>1) gt = 1;
	            ushort bt = b;
	            if (bt<0) bt = 0;
	            if (bt>1) bt = 1;
	            ushort lt = l;
	            if (lt<0) lt = 0;
	            if (lt>1) lt = 1;
	            ushort at = a;
	            if (at<0) at = 0;
	            if (at>1) at = 1;
	            return new rgbla_s (rt,gt,bt,lt,at);
			}
		}

        
	    
	    public rgbla_s Interpolate (rgbla_s b, double x)
	    {
			return new rgbla_s ((ushort)(this.r + (b.r - this.r) * x),(ushort)(this.g + (b.g - this.g) * x),(ushort)(this.b + (b.b - this.b) * x),(ushort)(this.l + (b.l - this.l) * x),(ushort)(this.a + (b.a - this.a) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r *l/0xFFFF* r *l/0xFFFF+ g*l/0xFFFF * g*l/0xFFFF+ b*l/0xFFFF * b*l/0xFFFF);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 0xFFFF*0xFFFF*3);

        public rgbla_s Greyscale
        {
            get {
                ushort d = (ushort) (this.d / Sqrt3*0xFFFF);

                return new rgbla_s (d, d, d, a);
            }
        }

		
		
		
        

		public rgbla_s Invert
		{
			get {
				return new rgbla_s (0xFFFF - r,0xFFFF - g,0xFFFF - b,0xFFFF - l, a);
			}
		}

        
		public rgbla_s Normal
		{
			get {
				double d = this.d;
				return new rgbla_s((ushort)(r/d*0xFFFF),(ushort)(g/d*0xFFFF),(ushort)(b/d*0xFFFF),(ushort)(l/d*0xFFFF),a);
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("rgbla_s(");
		    R.Append("");
		    R.Append(r.ToString());
		    R.Append(",");
		    R.Append(g.ToString());
		    R.Append(",");
		    R.Append(b.ToString());
		    R.Append(",");
		    R.Append(l.ToString());
		    R.Append(",");
		    R.Append(a.ToString());
		    R.Append(")");
		    
		    return R.ToString();
		}
	}

}

