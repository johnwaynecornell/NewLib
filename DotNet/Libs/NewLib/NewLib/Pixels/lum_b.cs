using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct lum_b
	{
	    public byte v;
        
	
		public lum_b(lum_b a)
		{
		    this.v = a.v;
		    
		}

		public lum_b(int v)
		{
		    this.v = (byte)v;
		    
		}

        

		public lum_b(Random rand)
		{
		    this.v = (byte) rand.Next(0x100);
        	
		}

        

		public static bool operator==(lum_b A, lum_b B)
		{
		
		    if (A.v != B.v) return false;
            
			return true;
		}

		public static bool operator!=(lum_b A, lum_b B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (lum_b) obj == this;
		}

        
		
		public static lum_b operator +(lum_b a, byte b)
		{
			return new lum_b (a.v + b);
		}

		public static lum_b operator -(lum_b a, byte b)
		{
			return new lum_b (a.v - b);
		}

		public static lum_b operator +(lum_b a, lum_b b)
		{
			return new lum_b (a.v + b.v);
		}

		public static lum_b operator -(lum_b a, lum_b b)
		{
			return new lum_b (a.v - b.v);
		}
		
		public static lum_b operator *(lum_b a, byte b)
        {
            return new lum_b (a.v * b);
        }

        public static lum_b operator /(lum_b a, byte b)
        {
            return new lum_b (a.v / b);
        }

        public static lum_b operator *(lum_b a, lum_b b)
        {
            return new lum_b (a.v * b.v);
        }

        public static lum_b operator /(lum_b a, lum_b b)
        {
            return new lum_b (a.v / b.v);
        }
        
        public static implicit operator rgb_b(lum_b q)
{
byte val = (byte) (q.v);
	return new rgb_b(val, val, val);
}
public static implicit operator bgr_b(lum_b q)
{
byte val = (byte) (q.v);
	return new bgr_b(val, val, val);
}
public static implicit operator argb_b(lum_b q)
{
byte val = (byte) (q.v);
	return new argb_b(val, val, val);
}
public static implicit operator abgr_b(lum_b q)
{
byte val = (byte) (q.v);
	return new abgr_b(val, val, val);
}
public static implicit operator rgba_b(lum_b q)
{
byte val = (byte) (q.v);
	return new rgba_b(val, val, val);
}
public static implicit operator rgbla_b(lum_b q)
{
byte val = (byte) (q.v);
	return new rgba_b(val, val, val);
}
public static implicit operator bgra_b(lum_b q)
{
byte val = (byte) (q.v);
	return new bgra_b(val, val, val);
}
public static implicit operator rgb_s(lum_b q)
{
ushort val = (ushort) (q.v * 0xFFFF / 0xFF);
	return new rgb_s(val, val, val);
}
public static implicit operator bgr_s(lum_b q)
{
ushort val = (ushort) (q.v * 0xFFFF / 0xFF);
	return new bgr_s(val, val, val);
}
public static implicit operator argb_s(lum_b q)
{
ushort val = (ushort) (q.v * 0xFFFF / 0xFF);
	return new argb_s(val, val, val);
}
public static implicit operator abgr_s(lum_b q)
{
ushort val = (ushort) (q.v * 0xFFFF / 0xFF);
	return new abgr_s(val, val, val);
}
public static implicit operator rgba_s(lum_b q)
{
ushort val = (ushort) (q.v * 0xFFFF / 0xFF);
	return new rgba_s(val, val, val);
}
public static implicit operator rgbla_s(lum_b q)
{
ushort val = (ushort) (q.v * 0xFFFF / 0xFF);
	return new rgba_s(val, val, val);
}
public static implicit operator bgra_s(lum_b q)
{
ushort val = (ushort) (q.v * 0xFFFF / 0xFF);
	return new bgra_s(val, val, val);
}
public static implicit operator lum_s(lum_b q)
{
	return new lum_s((ushort)(q.v * 0xFFFF / 0xFF));
}
public static implicit operator rgb_d(lum_b q)
{
double val = (double) (q.v * 1 / (double)0xFF);
	return new rgb_d(val, val, val);
}
public static implicit operator bgr_d(lum_b q)
{
double val = (double) (q.v * 1 / (double)0xFF);
	return new bgr_d(val, val, val);
}
public static implicit operator argb_d(lum_b q)
{
double val = (double) (q.v * 1 / (double)0xFF);
	return new argb_d(val, val, val);
}
public static implicit operator abgr_d(lum_b q)
{
double val = (double) (q.v * 1 / (double)0xFF);
	return new abgr_d(val, val, val);
}
public static implicit operator rgba_d(lum_b q)
{
double val = (double) (q.v * 1 / (double)0xFF);
	return new rgba_d(val, val, val);
}
public static implicit operator rgbla_d(lum_b q)
{
double val = (double) (q.v * 1 / (double)0xFF);
	return new rgba_d(val, val, val);
}
public static implicit operator bgra_d(lum_b q)
{
double val = (double) (q.v * 1 / (double)0xFF);
	return new bgra_d(val, val, val);
}
public static implicit operator lum_d(lum_b q)
{
	return new lum_d((double)(q.v * 1 / (double)0xFF));
}
public static implicit operator rgb_f(lum_b q)
{
float val = (float) (q.v * 1 / (float)0xFF);
	return new rgb_f(val, val, val);
}
public static implicit operator bgr_f(lum_b q)
{
float val = (float) (q.v * 1 / (float)0xFF);
	return new bgr_f(val, val, val);
}
public static implicit operator argb_f(lum_b q)
{
float val = (float) (q.v * 1 / (float)0xFF);
	return new argb_f(val, val, val);
}
public static implicit operator abgr_f(lum_b q)
{
float val = (float) (q.v * 1 / (float)0xFF);
	return new abgr_f(val, val, val);
}
public static implicit operator rgba_f(lum_b q)
{
float val = (float) (q.v * 1 / (float)0xFF);
	return new rgba_f(val, val, val);
}
public static implicit operator rgbla_f(lum_b q)
{
float val = (float) (q.v * 1 / (float)0xFF);
	return new rgba_f(val, val, val);
}
public static implicit operator bgra_f(lum_b q)
{
float val = (float) (q.v * 1 / (float)0xFF);
	return new bgra_f(val, val, val);
}
public static implicit operator lum_f(lum_b q)
{
	return new lum_f((float)(q.v * 1 / (float)0xFF));
}

        
	    
	    public lum_b Interpolate (lum_b b, double x)
	    {
			return new lum_b ((byte)(this.v + (b.v - this.v) * x));
		}

        
		
		
		public double d
        {
            get {
                return v;
            }
        }
        
        

		public lum_b Invert
		{
			get {
				return new lum_b (0xFF - v);
			}
		}

        
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("lum_b(");
		    R.Append("");
		    R.Append(v.ToString());
		    R.Append(")");
		    
		    return R.ToString();
		}
	}

}

