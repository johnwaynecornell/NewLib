using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgb_s
	{
	    public ushort r;
        public ushort g;
        public ushort b;
        
	
		public rgb_s(rgb_s a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    
		}

		public rgb_s(int r,int g,int b)
		{
		    this.r = (ushort)r;
		    this.g = (ushort)g;
		    this.b = (ushort)b;
		    
		}

        

		public rgb_s(Random rand)
		{
		    this.r = (ushort) rand.Next(0x10000);
        	this.g = (ushort) rand.Next(0x10000);
        	this.b = (ushort) rand.Next(0x10000);
        	
		}

        

		public static bool operator==(rgb_s A, rgb_s B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            
			return true;
		}

		public static bool operator!=(rgb_s A, rgb_s B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (rgb_s) obj == this;
		}
		
		public static rgb_s operator +(rgb_s a, ushort b)
		{
			return new rgb_s (a.r + b,a.g + b,a.b + b);
		}

		public static rgb_s operator -(rgb_s a, ushort b)
		{
			return new rgb_s (a.r - b,a.g - b,a.b - b);
		}

		public static rgb_s operator +(rgb_s a, rgb_s b)
		{
			return new rgb_s (a.r + b.r,a.g + b.g,a.b + b.b);
		}

		public static rgb_s operator -(rgb_s a, rgb_s b)
		{
			return new rgb_s (a.r - b.r,a.g - b.g,a.b - b.b);
		}
		
		public static rgb_s operator *(rgb_s a, ushort b)
        {
            return new rgb_s (a.r * b,a.g * b,a.b * b);
        }

        public static rgb_s operator /(rgb_s a, ushort b)
        {
            return new rgb_s (a.r / b,a.g / b,a.b / b);
        }

        public static rgb_s operator *(rgb_s a, rgb_s b)
        {
            return new rgb_s (a.r * b.r,a.g * b.g,a.b * b.b);
        }

        public static rgb_s operator /(rgb_s a, rgb_s b)
        {
            return new rgb_s (a.r / b.r,a.g / b.g,a.b / b.b);
        }
        
        public static explicit operator rgb_b(rgb_s q)
{
	return new rgb_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF));
}
public static explicit operator bgr_b(rgb_s q)
{
	return new bgr_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF));
}
public static explicit operator argb_b(rgb_s q)
{
	return new argb_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF));
}
public static explicit operator abgr_b(rgb_s q)
{
	return new abgr_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF));
}
public static explicit operator rgba_b(rgb_s q)
{
	return new rgba_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF));
}
public static explicit operator rgbla_b(rgb_s q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L) * 0xFF / 0xFFFF), (byte)((q.g / L) * 0xFF / 0xFFFF), (byte)((q.b / L) * 0xFF / 0xFFFF), (byte)((L/Sqrt3) * 0xFF / 0xFFFF));
}
public static explicit operator bgra_b(rgb_s q)
{
	return new bgra_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF));
}
public static explicit operator lum_b(rgb_s q)
{
	return new lum_b((byte)(q.d / rgb_s.Sqrt3 * 0xFF / 0xFFFF));
}
public static implicit operator bgr_s(rgb_s q)
{
	return new bgr_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b));
}
public static implicit operator argb_s(rgb_s q)
{
	return new argb_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b));
}
public static implicit operator abgr_s(rgb_s q)
{
	return new abgr_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b));
}
public static implicit operator rgba_s(rgb_s q)
{
	return new rgba_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b));
}
public static implicit operator rgbla_s(rgb_s q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L)), (ushort)((q.g / L)), (ushort)((q.b / L)), (ushort)((L/Sqrt3)));
}
public static implicit operator bgra_s(rgb_s q)
{
	return new bgra_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b));
}
public static implicit operator lum_s(rgb_s q)
{
	return new lum_s((ushort)(q.d / rgb_s.Sqrt3));
}
public static implicit operator rgb_d(rgb_s q)
{
	return new rgb_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF));
}
public static implicit operator bgr_d(rgb_s q)
{
	return new bgr_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF));
}
public static implicit operator argb_d(rgb_s q)
{
	return new argb_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF));
}
public static implicit operator abgr_d(rgb_s q)
{
	return new abgr_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF));
}
public static implicit operator rgba_d(rgb_s q)
{
	return new rgba_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF));
}
public static implicit operator rgbla_d(rgb_s q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L) * 1 / (double)0xFFFF), (double)((q.g / L) * 1 / (double)0xFFFF), (double)((q.b / L) * 1 / (double)0xFFFF), (double)((L/Sqrt3) * 1 / (double)0xFFFF));
}
public static implicit operator bgra_d(rgb_s q)
{
	return new bgra_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF));
}
public static implicit operator lum_d(rgb_s q)
{
	return new lum_d((double)(q.d / rgb_s.Sqrt3 * 1 / (double)0xFFFF));
}
public static implicit operator rgb_f(rgb_s q)
{
	return new rgb_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF));
}
public static implicit operator bgr_f(rgb_s q)
{
	return new bgr_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF));
}
public static implicit operator argb_f(rgb_s q)
{
	return new argb_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF));
}
public static implicit operator abgr_f(rgb_s q)
{
	return new abgr_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF));
}
public static implicit operator rgba_f(rgb_s q)
{
	return new rgba_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF));
}
public static implicit operator rgbla_f(rgb_s q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L) * 1 / (float)0xFFFF), (float)((q.g / L) * 1 / (float)0xFFFF), (float)((q.b / L) * 1 / (float)0xFFFF), (float)((L/Sqrt3) * 1 / (float)0xFFFF));
}
public static implicit operator bgra_f(rgb_s q)
{
	return new bgra_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF));
}
public static implicit operator lum_f(rgb_s q)
{
	return new lum_f((float)(q.d / rgb_s.Sqrt3 * 1 / (float)0xFFFF));
}

        
        
        
        public const ushort HalfPI = (ushort) (Math.PI / 2.0);

		public rgb_s SinFilter()
		{
			return new rgb_s ((ushort)Math.Sin (r * HalfPI), (ushort)Math.Sin (g * HalfPI), (ushort)Math.Sin (b * HalfPI));
		}
		
		

	    public rgb_s Clamp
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
	            return new rgb_s (rt,gt,bt);
			}
		}

        
	    
	    public rgb_s Interpolate (rgb_s b, double x)
	    {
			return new rgb_s ((ushort)(this.r + (b.r - this.r) * x),(ushort)(this.g + (b.g - this.g) * x),(ushort)(this.b + (b.b - this.b) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 0xFFFF*0xFFFF*3);

        public rgb_s Greyscale
        {
            get {
                ushort d = (ushort) (this.d / Sqrt3*0xFFFF);

                return new rgb_s (d, d, d);
            }
        }

		
		
		
        

		public rgb_s Invert
		{
			get {
				return new rgb_s (0xFFFF - r,0xFFFF - g,0xFFFF - b);
			}
		}

        
		public rgb_s Normal
		{
			get {
				double d = this.d;
				return new rgb_s((ushort)(r/d*0xFFFF),(ushort)(g/d*0xFFFF),(ushort)(b/d*0xFFFF));
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("rgb_s(");
		    R.Append("");
		    R.Append(r.ToString());
		    R.Append(",");
		    R.Append(g.ToString());
		    R.Append(",");
		    R.Append(b.ToString());
		    R.Append(")");
		    
		    return R.ToString();
		}
	}

}

