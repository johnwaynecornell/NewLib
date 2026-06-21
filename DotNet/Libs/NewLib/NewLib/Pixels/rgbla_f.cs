using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgbla_f
	{
	    public float r;
        public float g;
        public float b;
        public float l;
        public float a;
        
	
		public rgbla_f(rgbla_f a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    this.l = a.l;
		    this.a = a.a;
		    
		}

		public rgbla_f(float r,float g,float b,float l,float a)
		{
		    this.r = (float)r;
		    this.g = (float)g;
		    this.b = (float)b;
		    this.l = (float)l;
		    this.a = (float)a;
		    
		}

        
        
		public rgbla_f(float r,float g,float b,float l)
		{
		    this.r = (float)r;
		    this.g = (float)g;
		    this.b = (float)b;
		    this.l = (float)l;
		    this.a = 1;
		}
        

		public rgbla_f(Random rand)
		{
		    this.r = (float) rand.NextDouble();
        	this.g = (float) rand.NextDouble();
        	this.b = (float) rand.NextDouble();
        	this.l = (float) rand.NextDouble();
        	this.a = (float) rand.NextDouble();
        	
		}

        
		public rgbla_f(Random rand, float a)
		{
			this.r = (float) rand.NextDouble();
            this.g = (float) rand.NextDouble();
            this.b = (float) rand.NextDouble();
            this.l = (float) rand.NextDouble();
            this.a = (float)a;
		}
		

		public static bool operator==(rgbla_f A, rgbla_f B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            if (A.l != B.l) return false;
            if (A.a != B.a) return false;
            
			return true;
		}

		public static bool operator!=(rgbla_f A, rgbla_f B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (rgbla_f) obj == this;
		}

        
        
		public float dot(rgbla_f other)
		{
			return r * other.r + g * other.g + b * other.b;
		}
		
		
		
		public static rgbla_f operator +(rgbla_f a, float b)
		{
			return new rgbla_f (a.r + b,a.g + b,a.b + b,a.l + b,a.a + b);
		}

		public static rgbla_f operator -(rgbla_f a, float b)
		{
			return new rgbla_f (a.r - b,a.g - b,a.b - b,a.l - b,a.a - b);
		}

		public static rgbla_f operator +(rgbla_f a, rgbla_f b)
		{
			return new rgbla_f (a.r + b.r,a.g + b.g,a.b + b.b,a.l + b.l,a.a + b.a);
		}

		public static rgbla_f operator -(rgbla_f a, rgbla_f b)
		{
			return new rgbla_f (a.r - b.r,a.g - b.g,a.b - b.b,a.l - b.l,a.a - b.a);
		}
		
		public static rgbla_f operator *(rgbla_f a, float b)
        {
            return new rgbla_f (a.r * b,a.g * b,a.b * b,a.l * b,a.a * b);
        }

        public static rgbla_f operator /(rgbla_f a, float b)
        {
            return new rgbla_f (a.r / b,a.g / b,a.b / b,a.l / b,a.a / b);
        }

        public static rgbla_f operator *(rgbla_f a, rgbla_f b)
        {
            return new rgbla_f (a.r * b.r,a.g * b.g,a.b * b.b,a.l * b.l,a.a * b.a);
        }

        public static rgbla_f operator /(rgbla_f a, rgbla_f b)
        {
            return new rgbla_f (a.r / b.r,a.g / b.g,a.b / b.b,a.l / b.l,a.a / b.a);
        }
        
        public static explicit operator rgb_b(rgbla_f q)
{
	return new rgb_b((byte)(q.r * q.l /1 * 0xFF / 1), (byte)(q.g * q.l /1 * 0xFF / 1), (byte)(q.b * q.l /1 * 0xFF / 1));
}
public static explicit operator bgr_b(rgbla_f q)
{
	return new bgr_b((byte)(q.r * q.l /1 * 0xFF / 1), (byte)(q.g * q.l /1 * 0xFF / 1), (byte)(q.b * q.l /1 * 0xFF / 1));
}
public static explicit operator argb_b(rgbla_f q)
{
	return new argb_b((byte)(q.r * q.l /1 * 0xFF / 1), (byte)(q.g * q.l /1 * 0xFF / 1), (byte)(q.b * q.l /1 * 0xFF / 1), (byte)(q.a * q.l /1 * 0xFF / 1));
}
public static explicit operator abgr_b(rgbla_f q)
{
	return new abgr_b((byte)(q.r * q.l /1 * 0xFF / 1), (byte)(q.g * q.l /1 * 0xFF / 1), (byte)(q.b * q.l /1 * 0xFF / 1), (byte)(q.a * q.l /1 * 0xFF / 1));
}
public static explicit operator rgba_b(rgbla_f q)
{
	return new rgba_b((byte)(q.r * q.l /1 * 0xFF / 1), (byte)(q.g * q.l /1 * 0xFF / 1), (byte)(q.b * q.l /1 * 0xFF / 1), (byte)(q.a * q.l /1 * 0xFF / 1));
}
public static explicit operator rgbla_b(rgbla_f q)
{
	return new rgbla_b((byte)(q.r * 0xFF / 1), (byte)(q.g * 0xFF / 1), (byte)(q.b * 0xFF / 1), (byte)(q.l * 0xFF / 1), (byte)(q.a * 0xFF / 1));
}
public static explicit operator bgra_b(rgbla_f q)
{
	return new bgra_b((byte)(q.r * q.l /1 * 0xFF / 1), (byte)(q.g * q.l /1 * 0xFF / 1), (byte)(q.b * q.l /1 * 0xFF / 1), (byte)(q.a * q.l /1 * 0xFF / 1));
}
public static explicit operator lum_b(rgbla_f q)
{
	return new lum_b((byte)(q.d / rgbla_f.Sqrt3 * 0xFF / 1));
}
public static explicit operator rgb_s(rgbla_f q)
{
	return new rgb_s((ushort)(q.r * q.l /1 * 0xFFFF / 1), (ushort)(q.g * q.l /1 * 0xFFFF / 1), (ushort)(q.b * q.l /1 * 0xFFFF / 1));
}
public static explicit operator bgr_s(rgbla_f q)
{
	return new bgr_s((ushort)(q.r * q.l /1 * 0xFFFF / 1), (ushort)(q.g * q.l /1 * 0xFFFF / 1), (ushort)(q.b * q.l /1 * 0xFFFF / 1));
}
public static explicit operator argb_s(rgbla_f q)
{
	return new argb_s((ushort)(q.r * q.l /1 * 0xFFFF / 1), (ushort)(q.g * q.l /1 * 0xFFFF / 1), (ushort)(q.b * q.l /1 * 0xFFFF / 1), (ushort)(q.a * q.l /1 * 0xFFFF / 1));
}
public static explicit operator abgr_s(rgbla_f q)
{
	return new abgr_s((ushort)(q.r * q.l /1 * 0xFFFF / 1), (ushort)(q.g * q.l /1 * 0xFFFF / 1), (ushort)(q.b * q.l /1 * 0xFFFF / 1), (ushort)(q.a * q.l /1 * 0xFFFF / 1));
}
public static explicit operator rgba_s(rgbla_f q)
{
	return new rgba_s((ushort)(q.r * q.l /1 * 0xFFFF / 1), (ushort)(q.g * q.l /1 * 0xFFFF / 1), (ushort)(q.b * q.l /1 * 0xFFFF / 1), (ushort)(q.a * q.l /1 * 0xFFFF / 1));
}
public static explicit operator rgbla_s(rgbla_f q)
{
	return new rgbla_s((ushort)(q.r * 0xFFFF / 1), (ushort)(q.g * 0xFFFF / 1), (ushort)(q.b * 0xFFFF / 1), (ushort)(q.l * 0xFFFF / 1), (ushort)(q.a * 0xFFFF / 1));
}
public static explicit operator bgra_s(rgbla_f q)
{
	return new bgra_s((ushort)(q.r * q.l /1 * 0xFFFF / 1), (ushort)(q.g * q.l /1 * 0xFFFF / 1), (ushort)(q.b * q.l /1 * 0xFFFF / 1), (ushort)(q.a * q.l /1 * 0xFFFF / 1));
}
public static explicit operator lum_s(rgbla_f q)
{
	return new lum_s((ushort)(q.d / rgbla_f.Sqrt3 * 0xFFFF / 1));
}
public static explicit operator rgb_d(rgbla_f q)
{
	return new rgb_d((double)(q.r * q.l /1), (double)(q.g * q.l /1), (double)(q.b * q.l /1));
}
public static explicit operator bgr_d(rgbla_f q)
{
	return new bgr_d((double)(q.r * q.l /1), (double)(q.g * q.l /1), (double)(q.b * q.l /1));
}
public static explicit operator argb_d(rgbla_f q)
{
	return new argb_d((double)(q.r * q.l /1), (double)(q.g * q.l /1), (double)(q.b * q.l /1), (double)(q.a * q.l /1));
}
public static explicit operator abgr_d(rgbla_f q)
{
	return new abgr_d((double)(q.r * q.l /1), (double)(q.g * q.l /1), (double)(q.b * q.l /1), (double)(q.a * q.l /1));
}
public static explicit operator rgba_d(rgbla_f q)
{
	return new rgba_d((double)(q.r * q.l /1), (double)(q.g * q.l /1), (double)(q.b * q.l /1), (double)(q.a * q.l /1));
}
public static explicit operator rgbla_d(rgbla_f q)
{
	return new rgbla_d((double)(q.r), (double)(q.g), (double)(q.b), (double)(q.l), (double)(q.a));
}
public static explicit operator bgra_d(rgbla_f q)
{
	return new bgra_d((double)(q.r * q.l /1), (double)(q.g * q.l /1), (double)(q.b * q.l /1), (double)(q.a * q.l /1));
}
public static explicit operator lum_d(rgbla_f q)
{
	return new lum_d((double)(q.d / rgbla_f.Sqrt3));
}
public static explicit operator rgb_f(rgbla_f q)
{
	return new rgb_f((float)(q.r * q.l /1), (float)(q.g * q.l /1), (float)(q.b * q.l /1));
}
public static explicit operator bgr_f(rgbla_f q)
{
	return new bgr_f((float)(q.r * q.l /1), (float)(q.g * q.l /1), (float)(q.b * q.l /1));
}
public static implicit operator argb_f(rgbla_f q)
{
	return new argb_f((float)(q.r * q.l /1), (float)(q.g * q.l /1), (float)(q.b * q.l /1), (float)(q.a * q.l /1));
}
public static implicit operator abgr_f(rgbla_f q)
{
	return new abgr_f((float)(q.r * q.l /1), (float)(q.g * q.l /1), (float)(q.b * q.l /1), (float)(q.a * q.l /1));
}
public static implicit operator rgba_f(rgbla_f q)
{
	return new rgba_f((float)(q.r * q.l /1), (float)(q.g * q.l /1), (float)(q.b * q.l /1), (float)(q.a * q.l /1));
}
public static implicit operator bgra_f(rgbla_f q)
{
	return new bgra_f((float)(q.r * q.l /1), (float)(q.g * q.l /1), (float)(q.b * q.l /1), (float)(q.a * q.l /1));
}
public static explicit operator lum_f(rgbla_f q)
{
	return new lum_f((float)(q.d / rgbla_f.Sqrt3));
}

        
        
        
        public const float HalfPI = (float) (Math.PI / 2.0);

		public rgbla_f SinFilter()
		{
			return new rgbla_f ((float)Math.Sin (r * HalfPI), (float)Math.Sin (g * HalfPI), (float)Math.Sin (b * HalfPI), l, a);
		}
		
		

	    public rgbla_f Clamp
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
	            float lt = l;
	            if (lt<0) lt = 0;
	            if (lt>1) lt = 1;
	            float at = a;
	            if (at<0) at = 0;
	            if (at>1) at = 1;
	            return new rgbla_f (rt,gt,bt,lt,at);
			}
		}

        
	    
	    public rgbla_f Interpolate (rgbla_f b, double x)
	    {
			return new rgbla_f ((float)(this.r + (b.r - this.r) * x),(float)(this.g + (b.g - this.g) * x),(float)(this.b + (b.b - this.b) * x),(float)(this.l + (b.l - this.l) * x),(float)(this.a + (b.a - this.a) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r *l/1* r *l/1+ g*l/1 * g*l/1+ b*l/1 * b*l/1);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 1*1*3);

        public rgbla_f Greyscale
        {
            get {
                float d = (float) (this.d / Sqrt3*1);

                return new rgbla_f (d, d, d, a);
            }
        }

		
		
		
        

		public rgbla_f Invert
		{
			get {
				return new rgbla_f (1 - r,1 - g,1 - b,1 - l, a);
			}
		}

        
		public rgbla_f Normal
		{
			get {
				double d = this.d;
				return new rgbla_f((float)(r/d*1),(float)(g/d*1),(float)(b/d*1),(float)(l/d*1),a);
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("rgbla_f(");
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

