using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct bgra_d
	{
	    public double b;
        public double g;
        public double r;
        public double a;
        
	
		public bgra_d(bgra_d a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    this.a = a.a;
		    
		}

		public bgra_d(double r,double g,double b,double a)
		{
		    this.r = (double)r;
		    this.g = (double)g;
		    this.b = (double)b;
		    this.a = (double)a;
		    
		}

        
        
		public bgra_d(double r,double g,double b)
		{
		    this.r = (double)r;
		    this.g = (double)g;
		    this.b = (double)b;
		    this.a = 1;
		}
        

		public bgra_d(Random rand)
		{
		    this.r = (double) rand.NextDouble();
        	this.g = (double) rand.NextDouble();
        	this.b = (double) rand.NextDouble();
        	this.a = (double) rand.NextDouble();
        	
		}

        
		public bgra_d(Random rand, double a)
		{
			this.r = (double) rand.NextDouble();
            this.g = (double) rand.NextDouble();
            this.b = (double) rand.NextDouble();
            this.a = (double)a;
		}
		

		public static bool operator==(bgra_d A, bgra_d B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            if (A.a != B.a) return false;
            
			return true;
		}

		public static bool operator!=(bgra_d A, bgra_d B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (bgra_d) obj == this;
		}

        
        
		public double dot(bgra_d other)
		{
			return r * other.r + g * other.g + b * other.b;
		}
		
		
		
		public static bgra_d operator +(bgra_d a, double b)
		{
			return new bgra_d (a.r + b,a.g + b,a.b + b,a.a + b);
		}

		public static bgra_d operator -(bgra_d a, double b)
		{
			return new bgra_d (a.r - b,a.g - b,a.b - b,a.a - b);
		}

		public static bgra_d operator +(bgra_d a, bgra_d b)
		{
			return new bgra_d (a.r + b.r,a.g + b.g,a.b + b.b,a.a + b.a);
		}

		public static bgra_d operator -(bgra_d a, bgra_d b)
		{
			return new bgra_d (a.r - b.r,a.g - b.g,a.b - b.b,a.a - b.a);
		}
		
		public static bgra_d operator *(bgra_d a, double b)
        {
            return new bgra_d (a.r * b,a.g * b,a.b * b,a.a * b);
        }

        public static bgra_d operator /(bgra_d a, double b)
        {
            return new bgra_d (a.r / b,a.g / b,a.b / b,a.a / b);
        }

        public static bgra_d operator *(bgra_d a, bgra_d b)
        {
            return new bgra_d (a.r * b.r,a.g * b.g,a.b * b.b,a.a * b.a);
        }

        public static bgra_d operator /(bgra_d a, bgra_d b)
        {
            return new bgra_d (a.r / b.r,a.g / b.g,a.b / b.b,a.a / b.a);
        }
        
        public static explicit operator rgb_b(bgra_d q)
{
	return new rgb_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator bgr_b(bgra_d q)
{
	return new bgr_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator argb_b(bgra_d q)
{
	return new argb_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator abgr_b(bgra_d q)
{
	return new abgr_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator rgba_b(bgra_d q)
{
	return new rgba_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator rgbla_b(bgra_d q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L) * 0xFF / 1), (byte)((q.g / L) * 0xFF / 1), (byte)((q.b / L) * 0xFF / 1), (byte)((L/Sqrt3) * 0xFF / 1), (byte)((((q.a))) * 0xFF / 1));
}
public static explicit operator bgra_b(bgra_d q)
{
	return new bgra_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator lum_b(bgra_d q)
{
	return new lum_b((byte)(q.d / bgra_d.Sqrt3 * 0xFF / 1));
}
public static explicit operator rgb_s(bgra_d q)
{
	return new rgb_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator bgr_s(bgra_d q)
{
	return new bgr_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator argb_s(bgra_d q)
{
	return new argb_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator abgr_s(bgra_d q)
{
	return new abgr_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator rgba_s(bgra_d q)
{
	return new rgba_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator rgbla_s(bgra_d q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L) * 0xFFFF / 1), (ushort)((q.g / L) * 0xFFFF / 1), (ushort)((q.b / L) * 0xFFFF / 1), (ushort)((L/Sqrt3) * 0xFFFF / 1), (ushort)((((q.a))) * 0xFFFF / 1));
}
public static explicit operator bgra_s(bgra_d q)
{
	return new bgra_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator lum_s(bgra_d q)
{
	return new lum_s((ushort)(q.d / bgra_d.Sqrt3 * 0xFFFF / 1));
}
public static explicit operator rgb_d(bgra_d q)
{
	return new rgb_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static explicit operator bgr_d(bgra_d q)
{
	return new bgr_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static implicit operator argb_d(bgra_d q)
{
	return new argb_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static implicit operator abgr_d(bgra_d q)
{
	return new abgr_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static implicit operator rgba_d(bgra_d q)
{
	return new rgba_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static implicit operator rgbla_d(bgra_d q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L)), (double)((q.g / L)), (double)((q.b / L)), (double)((L/Sqrt3)), (double)((((q.a)))));
}
public static explicit operator lum_d(bgra_d q)
{
	return new lum_d((double)(q.d / bgra_d.Sqrt3));
}
public static explicit operator rgb_f(bgra_d q)
{
	return new rgb_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static explicit operator bgr_f(bgra_d q)
{
	return new bgr_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator argb_f(bgra_d q)
{
	return new argb_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static implicit operator abgr_f(bgra_d q)
{
	return new abgr_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static implicit operator rgba_f(bgra_d q)
{
	return new rgba_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static implicit operator rgbla_f(bgra_d q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L)), (float)((q.g / L)), (float)((q.b / L)), (float)((L/Sqrt3)), (float)((((q.a)))));
}
public static implicit operator bgra_f(bgra_d q)
{
	return new bgra_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static explicit operator lum_f(bgra_d q)
{
	return new lum_f((float)(q.d / bgra_d.Sqrt3));
}

        
        
        
        public const double HalfPI = (double) (Math.PI / 2.0);

		public bgra_d SinFilter()
		{
			return new bgra_d ((double)Math.Sin (r * HalfPI), (double)Math.Sin (g * HalfPI), (double)Math.Sin (b * HalfPI), a);
		}
		
		

	    public bgra_d Clamp
	    {
	        get
	        {
	            double rt = r;
	            if (rt<0) rt = 0;
	            if (rt>1) rt = 1;
	            double gt = g;
	            if (gt<0) gt = 0;
	            if (gt>1) gt = 1;
	            double bt = b;
	            if (bt<0) bt = 0;
	            if (bt>1) bt = 1;
	            double at = a;
	            if (at<0) at = 0;
	            if (at>1) at = 1;
	            return new bgra_d (rt,gt,bt,at);
			}
		}

        
	    
	    public bgra_d Interpolate (bgra_d b, double x)
	    {
			return new bgra_d ((double)(this.r + (b.r - this.r) * x),(double)(this.g + (b.g - this.g) * x),(double)(this.b + (b.b - this.b) * x),(double)(this.a + (b.a - this.a) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 1*1*3);

        public bgra_d Greyscale
        {
            get {
                double d = (double) (this.d / Sqrt3*1);

                return new bgra_d (d, d, d, a);
            }
        }

		
		
		
        

		public bgra_d Invert
		{
			get {
				return new bgra_d (1 - r,1 - g,1 - b, a);
			}
		}

        
		public bgra_d Normal
		{
			get {
				double d = this.d;
				return new bgra_d((double)(r/d*1),(double)(g/d*1),(double)(b/d*1),a);
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("bgra_d(");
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

