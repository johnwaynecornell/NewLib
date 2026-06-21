using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct argb_f
	{
	    public float a;
        public float r;
        public float g;
        public float b;
        
	
		public argb_f(argb_f a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    this.a = a.a;
		    
		}

		public argb_f(float r,float g,float b,float a)
		{
		    this.r = (float)r;
		    this.g = (float)g;
		    this.b = (float)b;
		    this.a = (float)a;
		    
		}

        
        
		public argb_f(float r,float g,float b)
		{
		    this.r = (float)r;
		    this.g = (float)g;
		    this.b = (float)b;
		    this.a = 1;
		}
        

		public argb_f(Random rand)
		{
		    this.r = (float) rand.NextDouble();
        	this.g = (float) rand.NextDouble();
        	this.b = (float) rand.NextDouble();
        	this.a = (float) rand.NextDouble();
        	
		}

        
		public argb_f(Random rand, float a)
		{
			this.r = (float) rand.NextDouble();
            this.g = (float) rand.NextDouble();
            this.b = (float) rand.NextDouble();
            this.a = (float)a;
		}
		

		public static bool operator==(argb_f A, argb_f B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            if (A.a != B.a) return false;
            
			return true;
		}

		public static bool operator!=(argb_f A, argb_f B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (argb_f) obj == this;
		}

        
        
		public float dot(argb_f other)
		{
			return r * other.r + g * other.g + b * other.b;
		}
		
		
		
		public static argb_f operator +(argb_f a, float b)
		{
			return new argb_f (a.r + b,a.g + b,a.b + b,a.a + b);
		}

		public static argb_f operator -(argb_f a, float b)
		{
			return new argb_f (a.r - b,a.g - b,a.b - b,a.a - b);
		}

		public static argb_f operator +(argb_f a, argb_f b)
		{
			return new argb_f (a.r + b.r,a.g + b.g,a.b + b.b,a.a + b.a);
		}

		public static argb_f operator -(argb_f a, argb_f b)
		{
			return new argb_f (a.r - b.r,a.g - b.g,a.b - b.b,a.a - b.a);
		}
		
		public static argb_f operator *(argb_f a, float b)
        {
            return new argb_f (a.r * b,a.g * b,a.b * b,a.a * b);
        }

        public static argb_f operator /(argb_f a, float b)
        {
            return new argb_f (a.r / b,a.g / b,a.b / b,a.a / b);
        }

        public static argb_f operator *(argb_f a, argb_f b)
        {
            return new argb_f (a.r * b.r,a.g * b.g,a.b * b.b,a.a * b.a);
        }

        public static argb_f operator /(argb_f a, argb_f b)
        {
            return new argb_f (a.r / b.r,a.g / b.g,a.b / b.b,a.a / b.a);
        }
        
        public static explicit operator rgb_b(argb_f q)
{
	return new rgb_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator bgr_b(argb_f q)
{
	return new bgr_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1));
}
public static explicit operator argb_b(argb_f q)
{
	return new argb_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator abgr_b(argb_f q)
{
	return new abgr_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator rgba_b(argb_f q)
{
	return new rgba_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator rgbla_b(argb_f q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L) * 0xFF / 1), (byte)((q.g / L) * 0xFF / 1), (byte)((q.b / L) * 0xFF / 1), (byte)((L/Sqrt3) * 0xFF / 1), (byte)((((q.a))) * 0xFF / 1));
}
public static explicit operator bgra_b(argb_f q)
{
	return new bgra_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator lum_b(argb_f q)
{
	return new lum_b((byte)(q.d / argb_f.Sqrt3 * 0xFF / 1));
}
public static explicit operator rgb_s(argb_f q)
{
	return new rgb_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator bgr_s(argb_f q)
{
	return new bgr_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1));
}
public static explicit operator argb_s(argb_f q)
{
	return new argb_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator abgr_s(argb_f q)
{
	return new abgr_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator rgba_s(argb_f q)
{
	return new rgba_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator rgbla_s(argb_f q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L) * 0xFFFF / 1), (ushort)((q.g / L) * 0xFFFF / 1), (ushort)((q.b / L) * 0xFFFF / 1), (ushort)((L/Sqrt3) * 0xFFFF / 1), (ushort)((((q.a))) * 0xFFFF / 1));
}
public static explicit operator bgra_s(argb_f q)
{
	return new bgra_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator lum_s(argb_f q)
{
	return new lum_s((ushort)(q.d / argb_f.Sqrt3 * 0xFFFF / 1));
}
public static explicit operator rgb_d(argb_f q)
{
	return new rgb_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static explicit operator bgr_d(argb_f q)
{
	return new bgr_d((double)(q.r), (double)(q.g), (double)(q.b));
}
public static explicit operator argb_d(argb_f q)
{
	return new argb_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static explicit operator abgr_d(argb_f q)
{
	return new abgr_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static explicit operator rgba_d(argb_f q)
{
	return new rgba_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static explicit operator rgbla_d(argb_f q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L)), (double)((q.g / L)), (double)((q.b / L)), (double)((L/Sqrt3)), (double)((((q.a)))));
}
public static explicit operator bgra_d(argb_f q)
{
	return new bgra_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.a));
}
public static explicit operator lum_d(argb_f q)
{
	return new lum_d((double)(q.d / argb_f.Sqrt3));
}
public static explicit operator rgb_f(argb_f q)
{
	return new rgb_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static explicit operator bgr_f(argb_f q)
{
	return new bgr_f((float)(q.r), (float)(q.g), (float)(q.b));
}
public static implicit operator abgr_f(argb_f q)
{
	return new abgr_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static implicit operator rgba_f(argb_f q)
{
	return new rgba_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static implicit operator rgbla_f(argb_f q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L)), (float)((q.g / L)), (float)((q.b / L)), (float)((L/Sqrt3)), (float)((((q.a)))));
}
public static implicit operator bgra_f(argb_f q)
{
	return new bgra_f((float)(q.r), (float)(q.g), (float)(q.b), (float)(q.a));
}
public static explicit operator lum_f(argb_f q)
{
	return new lum_f((float)(q.d / argb_f.Sqrt3));
}

        
        
        
        public const float HalfPI = (float) (Math.PI / 2.0);

		public argb_f SinFilter()
		{
			return new argb_f ((float)Math.Sin (r * HalfPI), (float)Math.Sin (g * HalfPI), (float)Math.Sin (b * HalfPI), a);
		}
		
		

	    public argb_f Clamp
	    {
	        get
	        {
	            float rt = r;
	            if (rt<0) rt = 0;
	            if (rt>1) rt = 1;
	            float gt = g;
	            if (gt<0) gt = 0;
	            if (gt>1) gt = 1;
	            float bt = b;
	            if (bt<0) bt = 0;
	            if (bt>1) bt = 1;
	            float at = a;
	            if (at<0) at = 0;
	            if (at>1) at = 1;
	            return new argb_f (rt,gt,bt,at);
			}
		}

        
	    
	    public argb_f Interpolate (argb_f b, double x)
	    {
			return new argb_f ((float)(this.r + (b.r - this.r) * x),(float)(this.g + (b.g - this.g) * x),(float)(this.b + (b.b - this.b) * x),(float)(this.a + (b.a - this.a) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 1*1*3);

        public argb_f Greyscale
        {
            get {
                float d = (float) (this.d / Sqrt3*1);

                return new argb_f (d, d, d, a);
            }
        }

		
		
		
        

		public argb_f Invert
		{
			get {
				return new argb_f (1 - r,1 - g,1 - b, a);
			}
		}

        
		public argb_f Normal
		{
			get {
				double d = this.d;
				return new argb_f((float)(r/d*1),(float)(g/d*1),(float)(b/d*1),a);
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("argb_f(");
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

