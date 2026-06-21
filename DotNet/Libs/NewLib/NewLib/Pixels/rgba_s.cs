using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgba_s
	{
	    public ushort r;
        public ushort g;
        public ushort b;
        public ushort a;
        
	
		public rgba_s(rgba_s a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    this.a = a.a;
		    
		}

		public rgba_s(int r,int g,int b,int a)
		{
		    this.r = (ushort)r;
		    this.g = (ushort)g;
		    this.b = (ushort)b;
		    this.a = (ushort)a;
		    
		}

        
        
		public rgba_s(int r,int g,int b)
		{
		    this.r = (ushort)r;
		    this.g = (ushort)g;
		    this.b = (ushort)b;
		    this.a = 0xFFFF;
		}
        

		public rgba_s(Random rand)
		{
		    this.r = (ushort) rand.Next(0x10000);
        	this.g = (ushort) rand.Next(0x10000);
        	this.b = (ushort) rand.Next(0x10000);
        	this.a = (ushort) rand.Next(0x10000);
        	
		}

        
		public rgba_s(Random rand, int a)
		{
			this.r = (ushort) rand.Next(0x10000);
            this.g = (ushort) rand.Next(0x10000);
            this.b = (ushort) rand.Next(0x10000);
            this.a = (ushort)a;
		}
		

		public static bool operator==(rgba_s A, rgba_s B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            if (A.a != B.a) return false;
            
			return true;
		}

		public static bool operator!=(rgba_s A, rgba_s B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (rgba_s) obj == this;
		}

        
		public static rgba_s operator +(rgba_s a, ushort b)
		{
			return new rgba_s (a.r + b,a.g + b,a.b + b,a.a + b);
		}

		public static rgba_s operator -(rgba_s a, ushort b)
		{
			return new rgba_s (a.r - b,a.g - b,a.b - b,a.a - b);
		}

		public static rgba_s operator +(rgba_s a, rgba_s b)
		{
			return new rgba_s (a.r + b.r,a.g + b.g,a.b + b.b,a.a + b.a);
		}

		public static rgba_s operator -(rgba_s a, rgba_s b)
		{
			return new rgba_s (a.r - b.r,a.g - b.g,a.b - b.b,a.a - b.a);
		}
		
		public static rgba_s operator *(rgba_s a, ushort b)
        {
            return new rgba_s (a.r * b,a.g * b,a.b * b,a.a * b);
        }

        public static rgba_s operator /(rgba_s a, ushort b)
        {
            return new rgba_s (a.r / b,a.g / b,a.b / b,a.a / b);
        }

        public static rgba_s operator *(rgba_s a, rgba_s b)
        {
            return new rgba_s (a.r * b.r,a.g * b.g,a.b * b.b,a.a * b.a);
        }

        public static rgba_s operator /(rgba_s a, rgba_s b)
        {
            return new rgba_s (a.r / b.r,a.g / b.g,a.b / b.b,a.a / b.a);
        }
        
        public static explicit operator rgb_b(rgba_s q)
{
	return new rgb_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF));
}
public static explicit operator bgr_b(rgba_s q)
{
	return new bgr_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF));
}
public static explicit operator argb_b(rgba_s q)
{
	return new argb_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF), (byte)(q.a * 0xFF / 0xFFFF));
}
public static explicit operator abgr_b(rgba_s q)
{
	return new abgr_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF), (byte)(q.a * 0xFF / 0xFFFF));
}
public static explicit operator rgba_b(rgba_s q)
{
	return new rgba_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF), (byte)(q.a * 0xFF / 0xFFFF));
}
public static explicit operator rgbla_b(rgba_s q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L) * 0xFF / 0xFFFF), (byte)((q.g / L) * 0xFF / 0xFFFF), (byte)((q.b / L) * 0xFF / 0xFFFF), (byte)((L/Sqrt3) * 0xFF / 0xFFFF), (byte)((((q.a))) * 0xFF / 0xFFFF));
}
public static explicit operator bgra_b(rgba_s q)
{
	return new bgra_b((byte)(q.r * 0xFF / 0xFFFF), (byte)(q.g * 0xFF / 0xFFFF), (byte)(q.b * 0xFF / 0xFFFF), (byte)(q.a * 0xFF / 0xFFFF));
}
public static explicit operator lum_b(rgba_s q)
{
	return new lum_b((byte)(q.d / rgba_s.Sqrt3 * 0xFF / 0xFFFF));
}
public static explicit operator rgb_s(rgba_s q)
{
	return new rgb_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b));
}
public static explicit operator bgr_s(rgba_s q)
{
	return new bgr_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b));
}
public static implicit operator argb_s(rgba_s q)
{
	return new argb_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b), (ushort)(q.a));
}
public static implicit operator abgr_s(rgba_s q)
{
	return new abgr_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b), (ushort)(q.a));
}
public static implicit operator rgbla_s(rgba_s q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L)), (ushort)((q.g / L)), (ushort)((q.b / L)), (ushort)((L/Sqrt3)), (ushort)((((q.a)))));
}
public static implicit operator bgra_s(rgba_s q)
{
	return new bgra_s((ushort)(q.r), (ushort)(q.g), (ushort)(q.b), (ushort)(q.a));
}
public static explicit operator lum_s(rgba_s q)
{
	return new lum_s((ushort)(q.d / rgba_s.Sqrt3));
}
public static explicit operator rgb_d(rgba_s q)
{
	return new rgb_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF));
}
public static explicit operator bgr_d(rgba_s q)
{
	return new bgr_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF));
}
public static implicit operator argb_d(rgba_s q)
{
	return new argb_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF), (double)(q.a * 1 / (double)0xFFFF));
}
public static implicit operator abgr_d(rgba_s q)
{
	return new abgr_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF), (double)(q.a * 1 / (double)0xFFFF));
}
public static implicit operator rgba_d(rgba_s q)
{
	return new rgba_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF), (double)(q.a * 1 / (double)0xFFFF));
}
public static implicit operator rgbla_d(rgba_s q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L) * 1 / (double)0xFFFF), (double)((q.g / L) * 1 / (double)0xFFFF), (double)((q.b / L) * 1 / (double)0xFFFF), (double)((L/Sqrt3) * 1 / (double)0xFFFF), (double)((((q.a))) * 1 / (double)0xFFFF));
}
public static implicit operator bgra_d(rgba_s q)
{
	return new bgra_d((double)(q.r * 1 / (double)0xFFFF), (double)(q.g * 1 / (double)0xFFFF), (double)(q.b * 1 / (double)0xFFFF), (double)(q.a * 1 / (double)0xFFFF));
}
public static explicit operator lum_d(rgba_s q)
{
	return new lum_d((double)(q.d / rgba_s.Sqrt3 * 1 / (double)0xFFFF));
}
public static explicit operator rgb_f(rgba_s q)
{
	return new rgb_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF));
}
public static explicit operator bgr_f(rgba_s q)
{
	return new bgr_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF));
}
public static implicit operator argb_f(rgba_s q)
{
	return new argb_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF), (float)(q.a * 1 / (float)0xFFFF));
}
public static implicit operator abgr_f(rgba_s q)
{
	return new abgr_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF), (float)(q.a * 1 / (float)0xFFFF));
}
public static implicit operator rgba_f(rgba_s q)
{
	return new rgba_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF), (float)(q.a * 1 / (float)0xFFFF));
}
public static implicit operator rgbla_f(rgba_s q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L) * 1 / (float)0xFFFF), (float)((q.g / L) * 1 / (float)0xFFFF), (float)((q.b / L) * 1 / (float)0xFFFF), (float)((L/Sqrt3) * 1 / (float)0xFFFF), (float)((((q.a))) * 1 / (float)0xFFFF));
}
public static implicit operator bgra_f(rgba_s q)
{
	return new bgra_f((float)(q.r * 1 / (float)0xFFFF), (float)(q.g * 1 / (float)0xFFFF), (float)(q.b * 1 / (float)0xFFFF), (float)(q.a * 1 / (float)0xFFFF));
}
public static explicit operator lum_f(rgba_s q)
{
	return new lum_f((float)(q.d / rgba_s.Sqrt3 * 1 / (float)0xFFFF));
}

        
        
        
        public const ushort HalfPI = (ushort) (Math.PI / 2.0);

		public rgba_s SinFilter()
		{
			return new rgba_s ((ushort)Math.Sin (r * HalfPI), (ushort)Math.Sin (g * HalfPI), (ushort)Math.Sin (b * HalfPI), a);
		}
		
		

	    public rgba_s Clamp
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
	            ushort at = a;
	            if (at<0) at = 0;
	            if (at>1) at = 1;
	            return new rgba_s (rt,gt,bt,at);
			}
		}

        
	    
	    public rgba_s Interpolate (rgba_s b, double x)
	    {
			return new rgba_s ((ushort)(this.r + (b.r - this.r) * x),(ushort)(this.g + (b.g - this.g) * x),(ushort)(this.b + (b.b - this.b) * x),(ushort)(this.a + (b.a - this.a) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 0xFFFF*0xFFFF*3);

        public rgba_s Greyscale
        {
            get {
                ushort d = (ushort) (this.d / Sqrt3*0xFFFF);

                return new rgba_s (d, d, d, a);
            }
        }

		
		
		
        

		public rgba_s Invert
		{
			get {
				return new rgba_s (0xFFFF - r,0xFFFF - g,0xFFFF - b, a);
			}
		}

        
		public rgba_s Normal
		{
			get {
				double d = this.d;
				return new rgba_s((ushort)(r/d*0xFFFF),(ushort)(g/d*0xFFFF),(ushort)(b/d*0xFFFF),a);
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("rgba_s(");
		    R.Append("");
		    R.Append(r.ToString());
		    R.Append(",");
		    R.Append(g.ToString());
		    R.Append(",");
		    R.Append(b.ToString());
		    R.Append(",");
		    R.Append(a.ToString());
		    R.Append(")");
		    
		    return R.ToString();
		}
	}

}

