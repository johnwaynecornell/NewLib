using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgbla_b
	{
	    public byte r;
        public byte g;
        public byte b;
        public byte l;
        public byte a;
        
	
		public rgbla_b(rgbla_b a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    this.l = a.l;
		    this.a = a.a;
		    
		}

		public rgbla_b(int r,int g,int b,int l,int a)
		{
		    this.r = (byte)r;
		    this.g = (byte)g;
		    this.b = (byte)b;
		    this.l = (byte)l;
		    this.a = (byte)a;
		    
		}

        
        
		public rgbla_b(int r,int g,int b,int l)
		{
		    this.r = (byte)r;
		    this.g = (byte)g;
		    this.b = (byte)b;
		    this.l = (byte)l;
		    this.a = 0xFF;
		}
        

		public rgbla_b(Random rand)
		{
		    this.r = (byte) rand.Next(0x100);
        	this.g = (byte) rand.Next(0x100);
        	this.b = (byte) rand.Next(0x100);
        	this.l = (byte) rand.Next(0x100);
        	this.a = (byte) rand.Next(0x100);
        	
		}

        
		public rgbla_b(Random rand, int a)
		{
			this.r = (byte) rand.Next(0x100);
            this.g = (byte) rand.Next(0x100);
            this.b = (byte) rand.Next(0x100);
            this.l = (byte) rand.Next(0x100);
            this.a = (byte)a;
		}
		

		public static bool operator==(rgbla_b A, rgbla_b B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            if (A.l != B.l) return false;
            if (A.a != B.a) return false;
            
			return true;
		}

		public static bool operator!=(rgbla_b A, rgbla_b B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (rgbla_b) obj == this;
		}

        
        
		
		
		public static rgbla_b operator +(rgbla_b a, byte b)
		{
			return new rgbla_b (a.r + b,a.g + b,a.b + b,a.l + b,a.a + b);
		}

		public static rgbla_b operator -(rgbla_b a, byte b)
		{
			return new rgbla_b (a.r - b,a.g - b,a.b - b,a.l - b,a.a - b);
		}

		public static rgbla_b operator +(rgbla_b a, rgbla_b b)
		{
			return new rgbla_b (a.r + b.r,a.g + b.g,a.b + b.b,a.l + b.l,a.a + b.a);
		}

		public static rgbla_b operator -(rgbla_b a, rgbla_b b)
		{
			return new rgbla_b (a.r - b.r,a.g - b.g,a.b - b.b,a.l - b.l,a.a - b.a);
		}
		
		public static rgbla_b operator *(rgbla_b a, byte b)
        {
            return new rgbla_b (a.r * b,a.g * b,a.b * b,a.l * b,a.a * b);
        }

        public static rgbla_b operator /(rgbla_b a, byte b)
        {
            return new rgbla_b (a.r / b,a.g / b,a.b / b,a.l / b,a.a / b);
        }

        public static rgbla_b operator *(rgbla_b a, rgbla_b b)
        {
            return new rgbla_b (a.r * b.r,a.g * b.g,a.b * b.b,a.l * b.l,a.a * b.a);
        }

        public static rgbla_b operator /(rgbla_b a, rgbla_b b)
        {
            return new rgbla_b (a.r / b.r,a.g / b.g,a.b / b.b,a.l / b.l,a.a / b.a);
        }
        
        public static explicit operator rgb_b(rgbla_b q)
{
	return new rgb_b((byte)(q.r * q.l /0xFF), (byte)(q.g * q.l /0xFF), (byte)(q.b * q.l /0xFF));
}
public static explicit operator bgr_b(rgbla_b q)
{
	return new bgr_b((byte)(q.r * q.l /0xFF), (byte)(q.g * q.l /0xFF), (byte)(q.b * q.l /0xFF));
}
public static implicit operator argb_b(rgbla_b q)
{
	return new argb_b((byte)(q.r * q.l /0xFF), (byte)(q.g * q.l /0xFF), (byte)(q.b * q.l /0xFF), (byte)(q.a * q.l /0xFF));
}
public static implicit operator abgr_b(rgbla_b q)
{
	return new abgr_b((byte)(q.r * q.l /0xFF), (byte)(q.g * q.l /0xFF), (byte)(q.b * q.l /0xFF), (byte)(q.a * q.l /0xFF));
}
public static implicit operator rgba_b(rgbla_b q)
{
	return new rgba_b((byte)(q.r * q.l /0xFF), (byte)(q.g * q.l /0xFF), (byte)(q.b * q.l /0xFF), (byte)(q.a * q.l /0xFF));
}
public static implicit operator bgra_b(rgbla_b q)
{
	return new bgra_b((byte)(q.r * q.l /0xFF), (byte)(q.g * q.l /0xFF), (byte)(q.b * q.l /0xFF), (byte)(q.a * q.l /0xFF));
}
public static explicit operator lum_b(rgbla_b q)
{
	return new lum_b((byte)(q.d / rgbla_b.Sqrt3));
}
public static explicit operator rgb_s(rgbla_b q)
{
	return new rgb_s((ushort)(q.r * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.g * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.b * q.l /0xFF * 0xFFFF / 0xFF));
}
public static explicit operator bgr_s(rgbla_b q)
{
	return new bgr_s((ushort)(q.r * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.g * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.b * q.l /0xFF * 0xFFFF / 0xFF));
}
public static implicit operator argb_s(rgbla_b q)
{
	return new argb_s((ushort)(q.r * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.g * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.b * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.a * q.l /0xFF * 0xFFFF / 0xFF));
}
public static implicit operator abgr_s(rgbla_b q)
{
	return new abgr_s((ushort)(q.r * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.g * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.b * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.a * q.l /0xFF * 0xFFFF / 0xFF));
}
public static implicit operator rgba_s(rgbla_b q)
{
	return new rgba_s((ushort)(q.r * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.g * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.b * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.a * q.l /0xFF * 0xFFFF / 0xFF));
}
public static implicit operator rgbla_s(rgbla_b q)
{
	return new rgbla_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF), (ushort)(q.l * 0xFFFF / 0xFF), (ushort)(q.a * 0xFFFF / 0xFF));
}
public static implicit operator bgra_s(rgbla_b q)
{
	return new bgra_s((ushort)(q.r * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.g * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.b * q.l /0xFF * 0xFFFF / 0xFF), (ushort)(q.a * q.l /0xFF * 0xFFFF / 0xFF));
}
public static explicit operator lum_s(rgbla_b q)
{
	return new lum_s((ushort)(q.d / rgbla_b.Sqrt3 * 0xFFFF / 0xFF));
}
public static explicit operator rgb_d(rgbla_b q)
{
	return new rgb_d((double)(q.r * q.l /0xFF * 1 / (double)0xFF), (double)(q.g * q.l /0xFF * 1 / (double)0xFF), (double)(q.b * q.l /0xFF * 1 / (double)0xFF));
}
public static explicit operator bgr_d(rgbla_b q)
{
	return new bgr_d((double)(q.r * q.l /0xFF * 1 / (double)0xFF), (double)(q.g * q.l /0xFF * 1 / (double)0xFF), (double)(q.b * q.l /0xFF * 1 / (double)0xFF));
}
public static implicit operator argb_d(rgbla_b q)
{
	return new argb_d((double)(q.r * q.l /0xFF * 1 / (double)0xFF), (double)(q.g * q.l /0xFF * 1 / (double)0xFF), (double)(q.b * q.l /0xFF * 1 / (double)0xFF), (double)(q.a * q.l /0xFF * 1 / (double)0xFF));
}
public static implicit operator abgr_d(rgbla_b q)
{
	return new abgr_d((double)(q.r * q.l /0xFF * 1 / (double)0xFF), (double)(q.g * q.l /0xFF * 1 / (double)0xFF), (double)(q.b * q.l /0xFF * 1 / (double)0xFF), (double)(q.a * q.l /0xFF * 1 / (double)0xFF));
}
public static implicit operator rgba_d(rgbla_b q)
{
	return new rgba_d((double)(q.r * q.l /0xFF * 1 / (double)0xFF), (double)(q.g * q.l /0xFF * 1 / (double)0xFF), (double)(q.b * q.l /0xFF * 1 / (double)0xFF), (double)(q.a * q.l /0xFF * 1 / (double)0xFF));
}
public static implicit operator rgbla_d(rgbla_b q)
{
	return new rgbla_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF), (double)(q.l * 1 / (double)0xFF), (double)(q.a * 1 / (double)0xFF));
}
public static implicit operator bgra_d(rgbla_b q)
{
	return new bgra_d((double)(q.r * q.l /0xFF * 1 / (double)0xFF), (double)(q.g * q.l /0xFF * 1 / (double)0xFF), (double)(q.b * q.l /0xFF * 1 / (double)0xFF), (double)(q.a * q.l /0xFF * 1 / (double)0xFF));
}
public static explicit operator lum_d(rgbla_b q)
{
	return new lum_d((double)(q.d / rgbla_b.Sqrt3 * 1 / (double)0xFF));
}
public static explicit operator rgb_f(rgbla_b q)
{
	return new rgb_f((float)(q.r * q.l /0xFF * 1 / (float)0xFF), (float)(q.g * q.l /0xFF * 1 / (float)0xFF), (float)(q.b * q.l /0xFF * 1 / (float)0xFF));
}
public static explicit operator bgr_f(rgbla_b q)
{
	return new bgr_f((float)(q.r * q.l /0xFF * 1 / (float)0xFF), (float)(q.g * q.l /0xFF * 1 / (float)0xFF), (float)(q.b * q.l /0xFF * 1 / (float)0xFF));
}
public static implicit operator argb_f(rgbla_b q)
{
	return new argb_f((float)(q.r * q.l /0xFF * 1 / (float)0xFF), (float)(q.g * q.l /0xFF * 1 / (float)0xFF), (float)(q.b * q.l /0xFF * 1 / (float)0xFF), (float)(q.a * q.l /0xFF * 1 / (float)0xFF));
}
public static implicit operator abgr_f(rgbla_b q)
{
	return new abgr_f((float)(q.r * q.l /0xFF * 1 / (float)0xFF), (float)(q.g * q.l /0xFF * 1 / (float)0xFF), (float)(q.b * q.l /0xFF * 1 / (float)0xFF), (float)(q.a * q.l /0xFF * 1 / (float)0xFF));
}
public static implicit operator rgba_f(rgbla_b q)
{
	return new rgba_f((float)(q.r * q.l /0xFF * 1 / (float)0xFF), (float)(q.g * q.l /0xFF * 1 / (float)0xFF), (float)(q.b * q.l /0xFF * 1 / (float)0xFF), (float)(q.a * q.l /0xFF * 1 / (float)0xFF));
}
public static implicit operator rgbla_f(rgbla_b q)
{
	return new rgbla_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF), (float)(q.l * 1 / (float)0xFF), (float)(q.a * 1 / (float)0xFF));
}
public static implicit operator bgra_f(rgbla_b q)
{
	return new bgra_f((float)(q.r * q.l /0xFF * 1 / (float)0xFF), (float)(q.g * q.l /0xFF * 1 / (float)0xFF), (float)(q.b * q.l /0xFF * 1 / (float)0xFF), (float)(q.a * q.l /0xFF * 1 / (float)0xFF));
}
public static explicit operator lum_f(rgbla_b q)
{
	return new lum_f((float)(q.d / rgbla_b.Sqrt3 * 1 / (float)0xFF));
}

        
	    
	    public rgbla_b Interpolate (rgbla_b b, double x)
	    {
			return new rgbla_b ((byte)(this.r + (b.r - this.r) * x),(byte)(this.g + (b.g - this.g) * x),(byte)(this.b + (b.b - this.b) * x),(byte)(this.l + (b.l - this.l) * x),(byte)(this.a + (b.a - this.a) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r *l/0xFF* r *l/0xFF+ g*l/0xFF * g*l/0xFF+ b*l/0xFF * b*l/0xFF);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 0xFF*0xFF*3);

        public rgbla_b Greyscale
        {
            get {
                byte d = (byte) (this.d / Sqrt3*0xFF);

                return new rgbla_b (d, d, d, a);
            }
        }

		
		
		
        

		public rgbla_b Invert
		{
			get {
				return new rgbla_b (0xFF - r,0xFF - g,0xFF - b,0xFF - l, a);
			}
		}

        
		public rgbla_b Normal
		{
			get {
				double d = this.d;
				return new rgbla_b((byte)(r/d*0xFF),(byte)(g/d*0xFF),(byte)(b/d*0xFF),(byte)(l/d*0xFF),a);
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("rgbla_b(");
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

