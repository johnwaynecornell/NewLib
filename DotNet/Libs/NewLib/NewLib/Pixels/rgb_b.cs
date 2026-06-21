using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgb_b
	{
	    public byte r;
        public byte g;
        public byte b;
        
	
		public rgb_b(rgb_b a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    
		}

		public rgb_b(int r,int g,int b)
		{
		    this.r = (byte)r;
		    this.g = (byte)g;
		    this.b = (byte)b;
		    
		}

        

		public rgb_b(Random rand)
		{
		    this.r = (byte) rand.Next(0x100);
        	this.g = (byte) rand.Next(0x100);
        	this.b = (byte) rand.Next(0x100);
        	
		}

        

		public static bool operator==(rgb_b A, rgb_b B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            
			return true;
		}

		public static bool operator!=(rgb_b A, rgb_b B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (rgb_b) obj == this;
		}

        
        
		
		
		public static rgb_b operator +(rgb_b a, byte b)
		{
			return new rgb_b (a.r + b,a.g + b,a.b + b);
		}

		public static rgb_b operator -(rgb_b a, byte b)
		{
			return new rgb_b (a.r - b,a.g - b,a.b - b);
		}

		public static rgb_b operator +(rgb_b a, rgb_b b)
		{
			return new rgb_b (a.r + b.r,a.g + b.g,a.b + b.b);
		}

		public static rgb_b operator -(rgb_b a, rgb_b b)
		{
			return new rgb_b (a.r - b.r,a.g - b.g,a.b - b.b);
		}
		
		public static rgb_b operator *(rgb_b a, byte b)
        {
            return new rgb_b (a.r * b,a.g * b,a.b * b);
        }

        public static rgb_b operator /(rgb_b a, byte b)
        {
            return new rgb_b (a.r / b,a.g / b,a.b / b);
        }

        public static rgb_b operator *(rgb_b a, rgb_b b)
        {
            return new rgb_b (a.r * b.r,a.g * b.g,a.b * b.b);
        }

        public static rgb_b operator /(rgb_b a, rgb_b b)
        {
            return new rgb_b (a.r / b.r,a.g / b.g,a.b / b.b);
        }
        
        public static implicit operator bgr_b(rgb_b q)
{
	return new bgr_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator argb_b(rgb_b q)
{
	return new argb_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator abgr_b(rgb_b q)
{
	return new abgr_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator rgba_b(rgb_b q)
{
	return new rgba_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator rgbla_b(rgb_b q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L)), (byte)((q.g / L)), (byte)((q.b / L)), (byte)((L/Sqrt3)));
}
public static implicit operator bgra_b(rgb_b q)
{
	return new bgra_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator lum_b(rgb_b q)
{
	return new lum_b((byte)(q.d / rgb_b.Sqrt3));
}
public static implicit operator rgb_s(rgb_b q)
{
	return new rgb_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator bgr_s(rgb_b q)
{
	return new bgr_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator argb_s(rgb_b q)
{
	return new argb_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator abgr_s(rgb_b q)
{
	return new abgr_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator rgba_s(rgb_b q)
{
	return new rgba_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator rgbla_s(rgb_b q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L) * 0xFFFF / 0xFF), (ushort)((q.g / L) * 0xFFFF / 0xFF), (ushort)((q.b / L) * 0xFFFF / 0xFF), (ushort)((L/Sqrt3) * 0xFFFF / 0xFF));
}
public static implicit operator bgra_s(rgb_b q)
{
	return new bgra_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator lum_s(rgb_b q)
{
	return new lum_s((ushort)(q.d / rgb_b.Sqrt3 * 0xFFFF / 0xFF));
}
public static implicit operator rgb_d(rgb_b q)
{
	return new rgb_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator bgr_d(rgb_b q)
{
	return new bgr_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator argb_d(rgb_b q)
{
	return new argb_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator abgr_d(rgb_b q)
{
	return new abgr_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator rgba_d(rgb_b q)
{
	return new rgba_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator rgbla_d(rgb_b q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L) * 1 / (double)0xFF), (double)((q.g / L) * 1 / (double)0xFF), (double)((q.b / L) * 1 / (double)0xFF), (double)((L/Sqrt3) * 1 / (double)0xFF));
}
public static implicit operator bgra_d(rgb_b q)
{
	return new bgra_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator lum_d(rgb_b q)
{
	return new lum_d((double)(q.d / rgb_b.Sqrt3 * 1 / (double)0xFF));
}
public static implicit operator rgb_f(rgb_b q)
{
	return new rgb_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator bgr_f(rgb_b q)
{
	return new bgr_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator argb_f(rgb_b q)
{
	return new argb_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator abgr_f(rgb_b q)
{
	return new abgr_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator rgba_f(rgb_b q)
{
	return new rgba_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator rgbla_f(rgb_b q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L) * 1 / (float)0xFF), (float)((q.g / L) * 1 / (float)0xFF), (float)((q.b / L) * 1 / (float)0xFF), (float)((L/Sqrt3) * 1 / (float)0xFF));
}
public static implicit operator bgra_f(rgb_b q)
{
	return new bgra_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator lum_f(rgb_b q)
{
	return new lum_f((float)(q.d / rgb_b.Sqrt3 * 1 / (float)0xFF));
}

        
	    
	    public rgb_b Interpolate (rgb_b b, double x)
	    {
			return new rgb_b ((byte)(this.r + (b.r - this.r) * x),(byte)(this.g + (b.g - this.g) * x),(byte)(this.b + (b.b - this.b) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 0xFF*0xFF*3);

        public rgb_b Greyscale
        {
            get {
                byte d = (byte) (this.d / Sqrt3*0xFF);

                return new rgb_b (d, d, d);
            }
        }

		
		
		
        

		public rgb_b Invert
		{
			get {
				return new rgb_b (0xFF - r,0xFF - g,0xFF - b);
			}
		}

        
		public rgb_b Normal
		{
			get {
				double d = this.d;
				return new rgb_b((byte)(r/d*0xFF),(byte)(g/d*0xFF),(byte)(b/d*0xFF));
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("rgb_b(");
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

