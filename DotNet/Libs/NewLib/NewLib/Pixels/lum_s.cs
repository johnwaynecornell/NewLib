using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct lum_s
	{
	    public ushort v;
        
	
		public lum_s(lum_s a)
		{
		    this.v = a.v;
		    
		}

		public lum_s(int v)
		{
		    this.v = (ushort)v;
		    
		}

        

		public lum_s(Random rand)
		{
		    this.v = (ushort) rand.Next(0x10000);
        	
		}

        

		public static bool operator==(lum_s A, lum_s B)
		{
		
		    if (A.v != B.v) return false;
            
			return true;
		}

		public static bool operator!=(lum_s A, lum_s B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (lum_s) obj == this;
		}

        
		
		public static lum_s operator +(lum_s a, ushort b)
		{
			return new lum_s (a.v + b);
		}

		public static lum_s operator -(lum_s a, ushort b)
		{
			return new lum_s (a.v - b);
		}

		public static lum_s operator +(lum_s a, lum_s b)
		{
			return new lum_s (a.v + b.v);
		}

		public static lum_s operator -(lum_s a, lum_s b)
		{
			return new lum_s (a.v - b.v);
		}
		
		public static lum_s operator *(lum_s a, ushort b)
        {
            return new lum_s (a.v * b);
        }

        public static lum_s operator /(lum_s a, ushort b)
        {
            return new lum_s (a.v / b);
        }

        public static lum_s operator *(lum_s a, lum_s b)
        {
            return new lum_s (a.v * b.v);
        }

        public static lum_s operator /(lum_s a, lum_s b)
        {
            return new lum_s (a.v / b.v);
        }
        
        public static explicit operator rgb_b(lum_s q)
{
byte val = (byte) (q.v * 0xFF / 0xFFFF);
	return new rgb_b(val, val, val);
}
public static explicit operator bgr_b(lum_s q)
{
byte val = (byte) (q.v * 0xFF / 0xFFFF);
	return new bgr_b(val, val, val);
}
public static explicit operator argb_b(lum_s q)
{
byte val = (byte) (q.v * 0xFF / 0xFFFF);
	return new argb_b(val, val, val);
}
public static explicit operator abgr_b(lum_s q)
{
byte val = (byte) (q.v * 0xFF / 0xFFFF);
	return new abgr_b(val, val, val);
}
public static explicit operator rgba_b(lum_s q)
{
byte val = (byte) (q.v * 0xFF / 0xFFFF);
	return new rgba_b(val, val, val);
}
public static explicit operator rgbla_b(lum_s q)
{
byte val = (byte) (q.v * 0xFF / 0xFFFF);
	return new rgba_b(val, val, val);
}
public static explicit operator bgra_b(lum_s q)
{
byte val = (byte) (q.v * 0xFF / 0xFFFF);
	return new bgra_b(val, val, val);
}
public static explicit operator lum_b(lum_s q)
{
	return new lum_b((byte)(q.v * 0xFF / 0xFFFF));
}
public static implicit operator rgb_s(lum_s q)
{
ushort val = (ushort) (q.v);
	return new rgb_s(val, val, val);
}
public static implicit operator bgr_s(lum_s q)
{
ushort val = (ushort) (q.v);
	return new bgr_s(val, val, val);
}
public static implicit operator argb_s(lum_s q)
{
ushort val = (ushort) (q.v);
	return new argb_s(val, val, val);
}
public static implicit operator abgr_s(lum_s q)
{
ushort val = (ushort) (q.v);
	return new abgr_s(val, val, val);
}
public static implicit operator rgba_s(lum_s q)
{
ushort val = (ushort) (q.v);
	return new rgba_s(val, val, val);
}
public static implicit operator rgbla_s(lum_s q)
{
ushort val = (ushort) (q.v);
	return new rgba_s(val, val, val);
}
public static implicit operator bgra_s(lum_s q)
{
ushort val = (ushort) (q.v);
	return new bgra_s(val, val, val);
}
public static implicit operator rgb_d(lum_s q)
{
double val = (double) (q.v * 1 / (double)0xFFFF);
	return new rgb_d(val, val, val);
}
public static implicit operator bgr_d(lum_s q)
{
double val = (double) (q.v * 1 / (double)0xFFFF);
	return new bgr_d(val, val, val);
}
public static implicit operator argb_d(lum_s q)
{
double val = (double) (q.v * 1 / (double)0xFFFF);
	return new argb_d(val, val, val);
}
public static implicit operator abgr_d(lum_s q)
{
double val = (double) (q.v * 1 / (double)0xFFFF);
	return new abgr_d(val, val, val);
}
public static implicit operator rgba_d(lum_s q)
{
double val = (double) (q.v * 1 / (double)0xFFFF);
	return new rgba_d(val, val, val);
}
public static implicit operator rgbla_d(lum_s q)
{
double val = (double) (q.v * 1 / (double)0xFFFF);
	return new rgba_d(val, val, val);
}
public static implicit operator bgra_d(lum_s q)
{
double val = (double) (q.v * 1 / (double)0xFFFF);
	return new bgra_d(val, val, val);
}
public static implicit operator lum_d(lum_s q)
{
	return new lum_d((double)(q.v * 1 / (double)0xFFFF));
}
public static implicit operator rgb_f(lum_s q)
{
float val = (float) (q.v * 1 / (float)0xFFFF);
	return new rgb_f(val, val, val);
}
public static implicit operator bgr_f(lum_s q)
{
float val = (float) (q.v * 1 / (float)0xFFFF);
	return new bgr_f(val, val, val);
}
public static implicit operator argb_f(lum_s q)
{
float val = (float) (q.v * 1 / (float)0xFFFF);
	return new argb_f(val, val, val);
}
public static implicit operator abgr_f(lum_s q)
{
float val = (float) (q.v * 1 / (float)0xFFFF);
	return new abgr_f(val, val, val);
}
public static implicit operator rgba_f(lum_s q)
{
float val = (float) (q.v * 1 / (float)0xFFFF);
	return new rgba_f(val, val, val);
}
public static implicit operator rgbla_f(lum_s q)
{
float val = (float) (q.v * 1 / (float)0xFFFF);
	return new rgba_f(val, val, val);
}
public static implicit operator bgra_f(lum_s q)
{
float val = (float) (q.v * 1 / (float)0xFFFF);
	return new bgra_f(val, val, val);
}
public static implicit operator lum_f(lum_s q)
{
	return new lum_f((float)(q.v * 1 / (float)0xFFFF));
}

        
        
        

	    public lum_s Clamp
	    {
	        get
	        {
	            ushort vt = v;
	            if (vt<0) vt = 0;
	            if (vt>1) vt = 1;
	            return new lum_s (vt);
			}
		}

        
	    
	    public lum_s Interpolate (lum_s b, double x)
	    {
			return new lum_s ((ushort)(this.v + (b.v - this.v) * x));
		}

        
		
		
		public double d
        {
            get {
                return v;
            }
        }
        
        

		public lum_s Invert
		{
			get {
				return new lum_s (0xFFFF - v);
			}
		}

        
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("lum_s(");
		    R.Append("");
		    R.Append(v.ToString());
		    R.Append(")");
		    
		    return R.ToString();
		}
	}

}

