using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct lum_d
	{
	    public double v;
        
	
		public lum_d(lum_d a)
		{
		    this.v = a.v;
		    
		}

		public lum_d(double v)
		{
		    this.v = (double)v;
		    
		}

        

		public lum_d(Random rand)
		{
		    this.v = (double) rand.NextDouble();
        	
		}

        

		public static bool operator==(lum_d A, lum_d B)
		{
		
		    if (A.v != B.v) return false;
            
			return true;
		}

		public static bool operator!=(lum_d A, lum_d B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (lum_d) obj == this;
		}

        
		
		public static lum_d operator +(lum_d a, double b)
		{
			return new lum_d (a.v + b);
		}

		public static lum_d operator -(lum_d a, double b)
		{
			return new lum_d (a.v - b);
		}

		public static lum_d operator +(lum_d a, lum_d b)
		{
			return new lum_d (a.v + b.v);
		}

		public static lum_d operator -(lum_d a, lum_d b)
		{
			return new lum_d (a.v - b.v);
		}
		
		public static lum_d operator *(lum_d a, double b)
        {
            return new lum_d (a.v * b);
        }

        public static lum_d operator /(lum_d a, double b)
        {
            return new lum_d (a.v / b);
        }

        public static lum_d operator *(lum_d a, lum_d b)
        {
            return new lum_d (a.v * b.v);
        }

        public static lum_d operator /(lum_d a, lum_d b)
        {
            return new lum_d (a.v / b.v);
        }
        
        public static explicit operator rgb_b(lum_d q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new rgb_b(val, val, val);
}
public static explicit operator bgr_b(lum_d q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new bgr_b(val, val, val);
}
public static explicit operator argb_b(lum_d q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new argb_b(val, val, val);
}
public static explicit operator abgr_b(lum_d q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new abgr_b(val, val, val);
}
public static explicit operator rgba_b(lum_d q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new rgba_b(val, val, val);
}
public static explicit operator rgbla_b(lum_d q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new rgba_b(val, val, val);
}
public static explicit operator bgra_b(lum_d q)
{
byte val = (byte) (q.v * 0xFF / 1);
	return new bgra_b(val, val, val);
}
public static explicit operator lum_b(lum_d q)
{
	return new lum_b((byte)(q.v * 0xFF / 1));
}
public static explicit operator rgb_s(lum_d q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new rgb_s(val, val, val);
}
public static explicit operator bgr_s(lum_d q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new bgr_s(val, val, val);
}
public static explicit operator argb_s(lum_d q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new argb_s(val, val, val);
}
public static explicit operator abgr_s(lum_d q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new abgr_s(val, val, val);
}
public static explicit operator rgba_s(lum_d q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new rgba_s(val, val, val);
}
public static explicit operator rgbla_s(lum_d q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new rgba_s(val, val, val);
}
public static explicit operator bgra_s(lum_d q)
{
ushort val = (ushort) (q.v * 0xFFFF / 1);
	return new bgra_s(val, val, val);
}
public static explicit operator lum_s(lum_d q)
{
	return new lum_s((ushort)(q.v * 0xFFFF / 1));
}
public static implicit operator rgb_d(lum_d q)
{
double val = (double) (q.v);
	return new rgb_d(val, val, val);
}
public static implicit operator bgr_d(lum_d q)
{
double val = (double) (q.v);
	return new bgr_d(val, val, val);
}
public static implicit operator argb_d(lum_d q)
{
double val = (double) (q.v);
	return new argb_d(val, val, val);
}
public static implicit operator abgr_d(lum_d q)
{
double val = (double) (q.v);
	return new abgr_d(val, val, val);
}
public static implicit operator rgba_d(lum_d q)
{
double val = (double) (q.v);
	return new rgba_d(val, val, val);
}
public static implicit operator rgbla_d(lum_d q)
{
double val = (double) (q.v);
	return new rgba_d(val, val, val);
}
public static implicit operator bgra_d(lum_d q)
{
double val = (double) (q.v);
	return new bgra_d(val, val, val);
}
public static implicit operator rgb_f(lum_d q)
{
float val = (float) (q.v);
	return new rgb_f(val, val, val);
}
public static implicit operator bgr_f(lum_d q)
{
float val = (float) (q.v);
	return new bgr_f(val, val, val);
}
public static implicit operator argb_f(lum_d q)
{
float val = (float) (q.v);
	return new argb_f(val, val, val);
}
public static implicit operator abgr_f(lum_d q)
{
float val = (float) (q.v);
	return new abgr_f(val, val, val);
}
public static implicit operator rgba_f(lum_d q)
{
float val = (float) (q.v);
	return new rgba_f(val, val, val);
}
public static implicit operator rgbla_f(lum_d q)
{
float val = (float) (q.v);
	return new rgba_f(val, val, val);
}
public static implicit operator bgra_f(lum_d q)
{
float val = (float) (q.v);
	return new bgra_f(val, val, val);
}
public static implicit operator lum_f(lum_d q)
{
	return new lum_f((float)(q.v));
}

        
        
        

	    public lum_d Clamp
	    {
	        get
	        {
	            double vt = v;
	            if (vt<0) vt = 0;
	            if (vt>1) vt = 1;
	            return new lum_d (vt);
			}
		}

        
	    
	    public lum_d Interpolate (lum_d b, double x)
	    {
			return new lum_d ((double)(this.v + (b.v - this.v) * x));
		}

        
		
		
		public double d
        {
            get {
                return v;
            }
        }
        
        

		public lum_d Invert
		{
			get {
				return new lum_d (1 - v);
			}
		}

        
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("lum_d(");
		    R.Append("");
		    R.Append(v.ToString());
		    R.Append(")");
		    
		    return R.ToString();
		}
	}

}

