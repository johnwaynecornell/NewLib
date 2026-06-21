using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct bgr_b
	{
	    public byte b;
        public byte g;
        public byte r;
        
	
		public bgr_b(bgr_b a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    
		}

		public bgr_b(int r,int g,int b)
		{
		    this.r = (byte)r;
		    this.g = (byte)g;
		    this.b = (byte)b;
		    
		}

        

		public bgr_b(Random rand)
		{
		    this.r = (byte) rand.Next(0x100);
        	this.g = (byte) rand.Next(0x100);
        	this.b = (byte) rand.Next(0x100);
        	
		}

        

		public static bool operator==(bgr_b A, bgr_b B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            
			return true;
		}

		public static bool operator!=(bgr_b A, bgr_b B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (bgr_b) obj == this;
		}

        
        
		
		
		public static bgr_b operator +(bgr_b a, byte b)
		{
			return new bgr_b (a.r + b,a.g + b,a.b + b);
		}

		public static bgr_b operator -(bgr_b a, byte b)
		{
			return new bgr_b (a.r - b,a.g - b,a.b - b);
		}

		public static bgr_b operator +(bgr_b a, bgr_b b)
		{
			return new bgr_b (a.r + b.r,a.g + b.g,a.b + b.b);
		}

		public static bgr_b operator -(bgr_b a, bgr_b b)
		{
			return new bgr_b (a.r - b.r,a.g - b.g,a.b - b.b);
		}
		
		public static bgr_b operator *(bgr_b a, byte b)
        {
            return new bgr_b (a.r * b,a.g * b,a.b * b);
        }

        public static bgr_b operator /(bgr_b a, byte b)
        {
            return new bgr_b (a.r / b,a.g / b,a.b / b);
        }

        public static bgr_b operator *(bgr_b a, bgr_b b)
        {
            return new bgr_b (a.r * b.r,a.g * b.g,a.b * b.b);
        }

        public static bgr_b operator /(bgr_b a, bgr_b b)
        {
            return new bgr_b (a.r / b.r,a.g / b.g,a.b / b.b);
        }
        
        public static implicit operator rgb_b(bgr_b q)
{
	return new rgb_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator argb_b(bgr_b q)
{
	return new argb_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator abgr_b(bgr_b q)
{
	return new abgr_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator rgba_b(bgr_b q)
{
	return new rgba_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator rgbla_b(bgr_b q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L)), (byte)((q.g / L)), (byte)((q.b / L)), (byte)((L/Sqrt3)));
}
public static implicit operator bgra_b(bgr_b q)
{
	return new bgra_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator lum_b(bgr_b q)
{
	return new lum_b((byte)(q.d / bgr_b.Sqrt3));
}
public static implicit operator rgb_s(bgr_b q)
{
	return new rgb_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator bgr_s(bgr_b q)
{
	return new bgr_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator argb_s(bgr_b q)
{
	return new argb_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator abgr_s(bgr_b q)
{
	return new abgr_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator rgba_s(bgr_b q)
{
	return new rgba_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator rgbla_s(bgr_b q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L) * 0xFFFF / 0xFF), (ushort)((q.g / L) * 0xFFFF / 0xFF), (ushort)((q.b / L) * 0xFFFF / 0xFF), (ushort)((L/Sqrt3) * 0xFFFF / 0xFF));
}
public static implicit operator bgra_s(bgr_b q)
{
	return new bgra_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator lum_s(bgr_b q)
{
	return new lum_s((ushort)(q.d / bgr_b.Sqrt3 * 0xFFFF / 0xFF));
}
public static implicit operator rgb_d(bgr_b q)
{
	return new rgb_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator bgr_d(bgr_b q)
{
	return new bgr_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator argb_d(bgr_b q)
{
	return new argb_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator abgr_d(bgr_b q)
{
	return new abgr_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator rgba_d(bgr_b q)
{
	return new rgba_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator rgbla_d(bgr_b q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L) * 1 / (double)0xFF), (double)((q.g / L) * 1 / (double)0xFF), (double)((q.b / L) * 1 / (double)0xFF), (double)((L/Sqrt3) * 1 / (double)0xFF));
}
public static implicit operator bgra_d(bgr_b q)
{
	return new bgra_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator lum_d(bgr_b q)
{
	return new lum_d((double)(q.d / bgr_b.Sqrt3 * 1 / (double)0xFF));
}
public static implicit operator rgb_f(bgr_b q)
{
	return new rgb_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator bgr_f(bgr_b q)
{
	return new bgr_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator argb_f(bgr_b q)
{
	return new argb_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator abgr_f(bgr_b q)
{
	return new abgr_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator rgba_f(bgr_b q)
{
	return new rgba_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator rgbla_f(bgr_b q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L) * 1 / (float)0xFF), (float)((q.g / L) * 1 / (float)0xFF), (float)((q.b / L) * 1 / (float)0xFF), (float)((L/Sqrt3) * 1 / (float)0xFF));
}
public static implicit operator bgra_f(bgr_b q)
{
	return new bgra_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator lum_f(bgr_b q)
{
	return new lum_f((float)(q.d / bgr_b.Sqrt3 * 1 / (float)0xFF));
}

        
	    
	    public bgr_b Interpolate (bgr_b b, double x)
	    {
			return new bgr_b ((byte)(this.r + (b.r - this.r) * x),(byte)(this.g + (b.g - this.g) * x),(byte)(this.b + (b.b - this.b) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 0xFF*0xFF*3);

        public bgr_b Greyscale
        {
            get {
                byte d = (byte) (this.d / Sqrt3*0xFF);

                return new bgr_b (d, d, d);
            }
        }

		
		
		
        

		public bgr_b Invert
		{
			get {
				return new bgr_b (0xFF - r,0xFF - g,0xFF - b);
			}
		}

        
		public bgr_b Normal
		{
			get {
				double d = this.d;
				return new bgr_b((byte)(r/d*0xFF),(byte)(g/d*0xFF),(byte)(b/d*0xFF));
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("bgr_b(");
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

