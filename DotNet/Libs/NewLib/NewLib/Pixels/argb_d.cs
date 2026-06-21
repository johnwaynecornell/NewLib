using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct argb_d
	{
	    public double a;
        public double r;
        public double g;
        public double b;
        
	
		public argb_d(argb_d a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    this.a = a.a;
		    
		}

		public argb_d(double r,double g,double b,double a)
		{
		    this.r = (double)r;
		    this.g = (double)g;
		    this.b = (double)b;
		    this.a = (double)a;
		    
		}

        
        
		public argb_d(double r,double g,double b)
		{
		    this.r = (double)r;
		    this.g = (double)g;
		    this.b = (double)b;
		    this.a = 1;
		}
        

		public argb_d(Random rand)
		{
		    this.r = (double) rand.NextDouble();
        	this.g = (double) rand.NextDouble();
        	this.b = (double) rand.NextDouble();
        	this.a = (double) rand.NextDouble();
        	
		}

        
		public argb_d(Random rand, double a)
		{
			this.r = (double) rand.NextDouble();
            this.g = (double) rand.NextDouble();
            this.b = (double) rand.NextDouble();
            this.a = (double)a;
		}
		

		public static bool operator==(argb_d A, argb_d B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            if (A.a != B.a) return false;
            
			return true;
		}

		public static bool operator!=(argb_d A, argb_d B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (argb_d) obj == this;
		}

        
        
		public double dot(argb_d other)
		{
			return r * other.r + g * other.g + b * other.b;
		}
		
		
		
		public static argb_d operator +(argb_d a, double b)
		{
			return new argb_d (a.r + b,a.g + b,a.b + b,a.a + b);
		}

		public static argb_d operator -(argb_d a, double b)
		{
			return new argb_d (a.r - b,a.g - b,a.b - b,a.a - b);
		}

		public static argb_d operator +(argb_d a, argb_d b)
		{
			return new argb_d (a.r + b.r,a.g + b.g,a.b + b.b,a.a + b.a);
		}

		public static argb_d operator -(argb_d a, argb_d b)
		{
			return new argb_d (a.r - b.r,a.g - b.g,a.b - b.b,a.a - b.a);
		}
		
		public static argb_d operator *(argb_d a, double b)
        {
            return new argb_d (a.r * b,a.g * b,a.b * b,a.a * b);
        }

        public static argb_d operator /(argb_d a, double b)
        {
            return new argb_d (a.r / b,a.g / b,a.b / b,a.a / b);
        }

        public static argb_d operator *(argb_d a, argb_d b)
        {
            return new argb_d (a.r * b.r,a.g * b.g,a.b * b.b,a.a * b.a);
        }

        public static argb_d operator /(argb_d a, argb_d b)
        {
            return new argb_d (a.r / b.r,a.g / b.g,a.b / b.b,a.a / b.a);
        }
        
        public static explicit operator rgb_b(argb_d q)
{
	return new rgb_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator bgr_b(argb_d q)
{
	return new bgr_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator argb_b(argb_d q)
{
	return new argb_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator abgr_b(argb_d q)
{
	return new abgr_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator rgba_b(argb_d q)
{
	return new rgba_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator rgbla_b(argb_d q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L) * 0xFF / 1), (byte)((q.g / L) * 0xFF / 1), (byte)((q.b / L) * 0xFF / 1), (byte)((L/Sqrt3) * 0xFF / 1), (byte)((((q.a))) * 0xFF / 1));
}
public static explicit operator bgra_b(argb_d q)
{
	return new bgra_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator lum_b(argb_d q)
{
	return new lum_b((byte)(q.d / argb_d.Sqrt3 * 0xFF / 1));
}
public static explicit operator rgb_s(argb_d q)
{
	return new rgb_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator bgr_s(argb_d q)
{
	return new bgr_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator argb_s(argb_d q)
{
	return new argb_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator abgr_s(argb_d q)
{
	return new abgr_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator rgba_s(argb_d q)
{
	return new rgba_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator rgbla_s(argb_d q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L) * 0xFFFF / 1), (ushort)((q.g / L) * 0xFFFF / 1), (ushort)((q.b / L) * 0xFFFF / 1), (ushort)((L/Sqrt3) * 0xFFFF / 1), (ushort)((((q.a))) * 0xFFFF / 1));
}
public static explicit operator bgra_s(argb_d q)
{
	return new bgra_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator lum_s(argb_d q)
{
	return new lum_s((ushort)(q.d / argb_d.Sqrt3 * 0xFFFF / 1));
}
public static explicit operator rgb_d(argb_d q)
{
	return new rgb_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static explicit operator bgr_d(argb_d q)
{
	return new bgr_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static implicit operator abgr_d(argb_d q)
{
	return new abgr_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static implicit operator rgba_d(argb_d q)
{
	return new rgba_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static implicit operator rgbla_d(argb_d q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L)), (double)((q.g / L)), (double)((q.b / L)), (double)((L/Sqrt3)), (double)((((q.a)))));
}
public static implicit operator bgra_d(argb_d q)
{
	return new bgra_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static explicit operator lum_d(argb_d q)
{
	return new lum_d((double)(q.d / argb_d.Sqrt3));
}
public static explicit operator rgb_f(argb_d q)
{
	return new rgb_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static explicit operator bgr_f(argb_d q)
{
	return new bgr_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator argb_f(argb_d q)
{
	return new argb_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static implicit operator abgr_f(argb_d q)
{
	return new abgr_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static implicit operator rgba_f(argb_d q)
{
	return new rgba_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static implicit operator rgbla_f(argb_d q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L)), (float)((q.g / L)), (float)((q.b / L)), (float)((L/Sqrt3)), (float)((((q.a)))));
}
public static implicit operator bgra_f(argb_d q)
{
	return new bgra_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static explicit operator lum_f(argb_d q)
{
	return new lum_f((float)(q.d / argb_d.Sqrt3));
}

        
        
        
        public const double HalfPI = (double) (Math.PI / 2.0);

		public argb_d SinFilter()
		{
			return new argb_d ((double)Math.Sin (r * HalfPI), (double)Math.Sin (g * HalfPI), (double)Math.Sin (b * HalfPI), a);
		}
		
		

	    public argb_d Clamp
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
	            return new argb_d (rt,gt,bt,at);
			}
		}

        
	    
	    public argb_d Interpolate (argb_d b, double x)
	    {
			return new argb_d ((double)(this.r + (b.r - this.r) * x),(double)(this.g + (b.g - this.g) * x),(double)(this.b + (b.b - this.b) * x),(double)(this.a + (b.a - this.a) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 1*1*3);

        public argb_d Greyscale
        {
            get {
                double d = (double) (this.d / Sqrt3*1);

                return new argb_d (d, d, d, a);
            }
        }

		
		
		
        

		public argb_d Invert
		{
			get {
				return new argb_d (1 - r,1 - g,1 - b, a);
			}
		}

        
		public argb_d Normal
		{
			get {
				double d = this.d;
				return new argb_d((double)(r/d*1),(double)(g/d*1),(double)(b/d*1),a);
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("argb_d(");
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

