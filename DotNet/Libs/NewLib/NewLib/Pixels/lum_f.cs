using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct lum_f
	{
	    public float v;
        
	
		public lum_f(lum_f a)
		{
		    this.v = a.v;
		    
		}

		public lum_f(float v)
		{
		    this.v = (float)v;
		    
		}

        

		public lum_f(Random rand)
		{
		    this.v = (float) rand.NextDouble();
        	
		}

        

		public static bool operator==(lum_f A, lum_f B)
		{
		
		    if (A.v != B.v) return false;
            
			return true;
		}

		public static bool operator!=(lum_f A, lum_f B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (lum_f) obj == this;
		}

        
		
		public static lum_f operator +(lum_f a, float b)
		{
			return new lum_f (a.v + b);
		}

		public static lum_f operator -(lum_f a, float b)
		{
			return new lum_f (a.v - b);
		}

		public static lum_f operator +(lum_f a, lum_f b)
		{
			return new lum_f (a.v + b.v);
		}

		public static lum_f operator -(lum_f a, lum_f b)
		{
			return new lum_f (a.v - b.v);
		}
		
		public static lum_f operator *(lum_f a, float b)
        {
            return new lum_f (a.v * b);
        }

        public static lum_f operator /(lum_f a, float b)
        {
            return new lum_f (a.v / b);
        }

        public static lum_f operator *(lum_f a, lum_f b)
        {
            return new lum_f (a.v * b.v);
        }

        public static lum_f operator /(lum_f a, lum_f b)
        {
            return new lum_f (a.v / b.v);
        }
        
        public static explicit operator rgb_b(lum_f q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new rgb_b(val, val, val);
}
public static explicit operator bgr_b(lum_f q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new bgr_b(val, val, val);
}
public static explicit operator argb_b(lum_f q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new argb_b(val, val, val);
}
public static explicit operator abgr_b(lum_f q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new abgr_b(val, val, val);
}
public static explicit operator rgba_b(lum_f q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new rgba_b(val, val, val);
}
public static explicit operator rgbla_b(lum_f q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new rgba_b(val, val, val);
}
public static explicit operator bgra_b(lum_f q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new bgra_b(val, val, val);
}
public static explicit operator lum_b(lum_f q)
{
	return new lum_b((byte)(q.v * 0xFF / 1));
}
public static explicit operator rgb_s(lum_f q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new rgb_s(val, val, val);
}
public static explicit operator bgr_s(lum_f q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new bgr_s(val, val, val);
}
public static explicit operator argb_s(lum_f q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new argb_s(val, val, val);
}
public static explicit operator abgr_s(lum_f q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new abgr_s(val, val, val);
}
public static explicit operator rgba_s(lum_f q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new rgba_s(val, val, val);
}
public static explicit operator rgbla_s(lum_f q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new rgba_s(val, val, val);
}
public static explicit operator bgra_s(lum_f q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new bgra_s(val, val, val);
}
public static explicit operator lum_s(lum_f q)
{
	return new lum_s((ushort)(q.v * 0xFFFF / 1));
}
public static explicit operator rgb_d(lum_f q)
{
double val = (double) (q.v);
	return new rgb_d(val, val, val);
}
public static explicit operator bgr_d(lum_f q)
{
double val = (double) (q.v);
	return new bgr_d(val, val, val);
}
public static explicit operator argb_d(lum_f q)
{
double val = (double) (q.v);
	return new argb_d(val, val, val);
}
public static explicit operator abgr_d(lum_f q)
{
double val = (double) (q.v);
	return new abgr_d(val, val, val);
}
public static explicit operator rgba_d(lum_f q)
{
double val = (double) (q.v);
	return new rgba_d(val, val, val);
}
public static explicit operator rgbla_d(lum_f q)
{
double val = (double) (q.v);
	return new rgba_d(val, val, val);
}
public static explicit operator bgra_d(lum_f q)
{
double val = (double) (q.v);
	return new bgra_d(val, val, val);
}
public static explicit operator lum_d(lum_f q)
{
	return new lum_d((double)(q.v));
}
public static implicit operator rgb_f(lum_f q)
{
float val = (float) (q.v);
	return new rgb_f(val, val, val);
}
public static implicit operator bgr_f(lum_f q)
{
float val = (float) (q.v);
	return new bgr_f(val, val, val);
}
public static implicit operator argb_f(lum_f q)
{
float val = (float) (q.v);
	return new argb_f(val, val, val);
}
public static implicit operator abgr_f(lum_f q)
{
float val = (float) (q.v);
	return new abgr_f(val, val, val);
}
public static implicit operator rgba_f(lum_f q)
{
float val = (float) (q.v);
	return new rgba_f(val, val, val);
}
public static implicit operator rgbla_f(lum_f q)
{
float val = (float) (q.v);
	return new rgba_f(val, val, val);
}
public static implicit operator bgra_f(lum_f q)
{
float val = (float) (q.v);
	return new bgra_f(val, val, val);
}

        
        
        

	    public lum_f Clamp
	    {
	        get
	        {
	            float vt = v;
	            if (vt<0) vt = 0;
	            if (vt>1) vt = 1;
	            return new lum_f (vt);
			}
		}

        
	    
	    public lum_f Interpolate (lum_f b, double x)
	    {
			return new lum_f ((float)(this.v + (b.v - this.v) * x));
		}

        
		
		
		public double d
        {
            get {
                return v;
            }
        }
        
        

		public lum_f Invert
		{
			get {
				return new lum_f (1 - v);
			}
		}

        
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("lum_f(");
		    R.Append("");
		    R.Append(v.ToString());
		    R.Append(")");
		    
		    return R.ToString();
		}
	}

}

