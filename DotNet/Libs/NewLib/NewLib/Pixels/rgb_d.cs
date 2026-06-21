using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgb_d
	{
	    public double r;
        public double g;
        public double b;
        
	
		public rgb_d(rgb_d a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    
		}

		public rgb_d(double r,double g,double b)
		{
		    this.r = (double)r;
		    this.g = (double)g;
		    this.b = (double)b;
		    
		}

        

		public rgb_d(Random rand)
		{
		    this.r = (double) rand.NextDouble();
        	this.g = (double) rand.NextDouble();
        	this.b = (double) rand.NextDouble();
        	
		}

        

		public static bool operator==(rgb_d A, rgb_d B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            
			return true;
		}

		public static bool operator!=(rgb_d A, rgb_d B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (rgb_d) obj == this;
		}

        
        
		public double dot(rgb_d other)
		{
			return r * other.r + g * other.g + b * other.b;
		}
		
		
		
		public static rgb_d operator +(rgb_d a, double b)
		{
			return new rgb_d (a.r + b,a.g + b,a.b + b);
		}

		public static rgb_d operator -(rgb_d a, double b)
		{
			return new rgb_d (a.r - b,a.g - b,a.b - b);
		}

		public static rgb_d operator +(rgb_d a, rgb_d b)
		{
			return new rgb_d (a.r + b.r,a.g + b.g,a.b + b.b);
		}

		public static rgb_d operator -(rgb_d a, rgb_d b)
		{
			return new rgb_d (a.r - b.r,a.g - b.g,a.b - b.b);
		}
		
		public static rgb_d operator *(rgb_d a, double b)
        {
            return new rgb_d (a.r * b,a.g * b,a.b * b);
        }

        public static rgb_d operator /(rgb_d a, double b)
        {
            return new rgb_d (a.r / b,a.g / b,a.b / b);
        }

        public static rgb_d operator *(rgb_d a, rgb_d b)
        {
            return new rgb_d (a.r * b.r,a.g * b.g,a.b * b.b);
        }

        public static rgb_d operator /(rgb_d a, rgb_d b)
        {
            return new rgb_d (a.r / b.r,a.g / b.g,a.b / b.b);
        }
        
        public static explicit operator rgb_b(rgb_d q)
{
	return new rgb_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator bgr_b(rgb_d q)
{
	return new bgr_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator argb_b(rgb_d q)
{
	return new argb_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator abgr_b(rgb_d q)
{
	return new abgr_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator rgba_b(rgb_d q)
{
	return new rgba_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator rgbla_b(rgb_d q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L) * 0xFF / 1), (byte)((q.g / L) * 0xFF / 1), (byte)((q.b / L) * 0xFF / 1), (byte)((L/Sqrt3) * 0xFF / 1));
}
public static explicit operator bgra_b(rgb_d q)
{
	return new bgra_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator lum_b(rgb_d q)
{
	return new lum_b((byte)(q.d / rgb_d.Sqrt3 * 0xFF / 1));
}
public static explicit operator rgb_s(rgb_d q)
{
	return new rgb_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator bgr_s(rgb_d q)
{
	return new bgr_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator argb_s(rgb_d q)
{
	return new argb_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator abgr_s(rgb_d q)
{
	return new abgr_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator rgba_s(rgb_d q)
{
	return new rgba_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator rgbla_s(rgb_d q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L) * 0xFFFF / 1), (ushort)((q.g / L) * 0xFFFF / 1), (ushort)((q.b / L) * 0xFFFF / 1), (ushort)((L/Sqrt3) * 0xFFFF / 1));
}
public static explicit operator bgra_s(rgb_d q)
{
	return new bgra_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator lum_s(rgb_d q)
{
	return new lum_s((ushort)(q.d / rgb_d.Sqrt3 * 0xFFFF / 1));
}
public static implicit operator bgr_d(rgb_d q)
{
	return new bgr_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static implicit operator argb_d(rgb_d q)
{
	return new argb_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static implicit operator abgr_d(rgb_d q)
{
	return new abgr_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static implicit operator rgba_d(rgb_d q)
{
	return new rgba_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static implicit operator rgbla_d(rgb_d q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L)), (double)((q.g / L)), (double)((q.b / L)), (double)((L/Sqrt3)));
}
public static implicit operator bgra_d(rgb_d q)
{
	return new bgra_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static implicit operator lum_d(rgb_d q)
{
	return new lum_d((double)(q.d / rgb_d.Sqrt3));
}
public static implicit operator rgb_f(rgb_d q)
{
	return new rgb_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator bgr_f(rgb_d q)
{
	return new bgr_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator argb_f(rgb_d q)
{
	return new argb_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator abgr_f(rgb_d q)
{
	return new abgr_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator rgba_f(rgb_d q)
{
	return new rgba_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator rgbla_f(rgb_d q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L)), (float)((q.g / L)), (float)((q.b / L)), (float)((L/Sqrt3)));
}
public static implicit operator bgra_f(rgb_d q)
{
	return new bgra_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator lum_f(rgb_d q)
{
	return new lum_f((float)(q.d / rgb_d.Sqrt3));
}

        
        
        
        public const double HalfPI = (double) (Math.PI / 2.0);

		public rgb_d SinFilter()
		{
			return new rgb_d ((double)Math.Sin (r * HalfPI), (double)Math.Sin (g * HalfPI), (double)Math.Sin (b * HalfPI));
		}
		
		

	    public rgb_d Clamp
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
	            return new rgb_d (rt,gt,bt);
			}
		}

        
	    
	    public rgb_d Interpolate (rgb_d b, double x)
	    {
			return new rgb_d ((double)(this.r + (b.r - this.r) * x),(double)(this.g + (b.g - this.g) * x),(double)(this.b + (b.b - this.b) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 1*1*3);

        public rgb_d Greyscale
        {
            get {
                double d = (double) (this.d / Sqrt3*1);

                return new rgb_d (d, d, d);
            }
        }

		
		
		
        

		public rgb_d Invert
		{
			get {
				return new rgb_d (1 - r,1 - g,1 - b);
			}
		}

        
		public rgb_d Normal
		{
			get {
				double d = this.d;
				return new rgb_d((double)(r/d*1),(double)(g/d*1),(double)(b/d*1));
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("rgb_d(");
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

