using System;
using System.Text;
using System.Runtime.InteropServices;

namespace NewLib
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct rgba_b
	{
	    public byte r;
        public byte g;
        public byte b;
        public byte a;
        
	
		public rgba_b(rgba_b a)
		{
		    this.r = a.r;
		    this.g = a.g;
		    this.b = a.b;
		    this.a = a.a;
		    
		}

		public rgba_b(int r,int g,int b,int a)
		{
		    this.r = (byte)r;
		    this.g = (byte)g;
		    this.b = (byte)b;
		    this.a = (byte)a;
		    
		}

        
        
		public rgba_b(int r,int g,int b)
		{
		    this.r = (byte)r;
		    this.g = (byte)g;
		    this.b = (byte)b;
		    this.a = 0xFF;
		}
        

		public rgba_b(Random rand)
		{
		    this.r = (byte) rand.Next(0x100);
        	this.g = (byte) rand.Next(0x100);
        	this.b = (byte) rand.Next(0x100);
        	this.a = (byte) rand.Next(0x100);
        	
		}

        
		public rgba_b(Random rand, int a)
		{
			this.r = (byte) rand.Next(0x100);
            this.g = (byte) rand.Next(0x100);
            this.b = (byte) rand.Next(0x100);
            this.a = (byte)a;
		}
		

		public static bool operator==(rgba_b A, rgba_b B)
		{
		
		    if (A.r != B.r) return false;
            if (A.g != B.g) return false;
            if (A.b != B.b) return false;
            if (A.a != B.a) return false;
            
			return true;
		}

		public static bool operator!=(rgba_b A, rgba_b B)
		{
			
			return !(A==B);
		}
			
		public override bool Equals (object obj)
		{
			if (obj == null)
				return false;
			
			if (GetType () != obj.GetType ())
				return false;
			return (rgba_b) obj == this;
		}

        
        
		
		
		public static rgba_b operator +(rgba_b a, byte b)
		{
			return new rgba_b (a.r + b,a.g + b,a.b + b,a.a + b);
		}

		public static rgba_b operator -(rgba_b a, byte b)
		{
			return new rgba_b (a.r - b,a.g - b,a.b - b,a.a - b);
		}

		public static rgba_b operator +(rgba_b a, rgba_b b)
		{
			return new rgba_b (a.r + b.r,a.g + b.g,a.b + b.b,a.a + b.a);
		}

		public static rgba_b operator -(rgba_b a, rgba_b b)
		{
			return new rgba_b (a.r - b.r,a.g - b.g,a.b - b.b,a.a - b.a);
		}
		
		public static rgba_b operator *(rgba_b a, byte b)
        {
            return new rgba_b (a.r * b,a.g * b,a.b * b,a.a * b);
        }

        public static rgba_b operator /(rgba_b a, byte b)
        {
            return new rgba_b (a.r / b,a.g / b,a.b / b,a.a / b);
        }

        public static rgba_b operator *(rgba_b a, rgba_b b)
        {
            return new rgba_b (a.r * b.r,a.g * b.g,a.b * b.b,a.a * b.a);
        }

        public static rgba_b operator /(rgba_b a, rgba_b b)
        {
            return new rgba_b (a.r / b.r,a.g / b.g,a.b / b.b,a.a / b.a);
        }
        
        public static explicit operator rgb_b(rgba_b q)
{
	return new rgb_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static explicit operator bgr_b(rgba_b q)
{
	return new bgr_b((byte)(q.r), (byte)(q.g), (byte)(q.b));
}
public static implicit operator argb_b(rgba_b q)
{
	return new argb_b((byte)(q.r), (byte)(q.g), (byte)(q.b), (byte)(q.a));
}
public static implicit operator abgr_b(rgba_b q)
{
	return new abgr_b((byte)(q.r), (byte)(q.g), (byte)(q.b), (byte)(q.a));
}
public static implicit operator rgbla_b(rgba_b q)
{
	double L=q.d;
	return new rgbla_b((byte)((q.r / L)), (byte)((q.g / L)), (byte)((q.b / L)), (byte)((L/Sqrt3)), (byte)((((q.a)))));
}
public static implicit operator bgra_b(rgba_b q)
{
	return new bgra_b((byte)(q.r), (byte)(q.g), (byte)(q.b), (byte)(q.a));
}
public static explicit operator lum_b(rgba_b q)
{
	return new lum_b((byte)(q.d / rgba_b.Sqrt3));
}
public static explicit operator rgb_s(rgba_b q)
{
	return new rgb_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static explicit operator bgr_s(rgba_b q)
{
	return new bgr_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF));
}
public static implicit operator argb_s(rgba_b q)
{
	return new argb_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF), (ushort)(q.a * 0xFFFF / 0xFF));
}
public static implicit operator abgr_s(rgba_b q)
{
	return new abgr_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF), (ushort)(q.a * 0xFFFF / 0xFF));
}
public static implicit operator rgba_s(rgba_b q)
{
	return new rgba_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF), (ushort)(q.a * 0xFFFF / 0xFF));
}
public static implicit operator rgbla_s(rgba_b q)
{
	double L=q.d;
	return new rgbla_s((ushort)((q.r / L) * 0xFFFF / 0xFF), (ushort)((q.g / L) * 0xFFFF / 0xFF), (ushort)((q.b / L) * 0xFFFF / 0xFF), (ushort)((L/Sqrt3) * 0xFFFF / 0xFF), (ushort)((((q.a))) * 0xFFFF / 0xFF));
}
public static implicit operator bgra_s(rgba_b q)
{
	return new bgra_s((ushort)(q.r * 0xFFFF / 0xFF), (ushort)(q.g * 0xFFFF / 0xFF), (ushort)(q.b * 0xFFFF / 0xFF), (ushort)(q.a * 0xFFFF / 0xFF));
}
public static explicit operator lum_s(rgba_b q)
{
	return new lum_s((ushort)(q.d / rgba_b.Sqrt3 * 0xFFFF / 0xFF));
}
public static explicit operator rgb_d(rgba_b q)
{
	return new rgb_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static explicit operator bgr_d(rgba_b q)
{
	return new bgr_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF));
}
public static implicit operator argb_d(rgba_b q)
{
	return new argb_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF), (double)(q.a * 1 / (double)0xFF));
}
public static implicit operator abgr_d(rgba_b q)
{
	return new abgr_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF), (double)(q.a * 1 / (double)0xFF));
}
public static implicit operator rgba_d(rgba_b q)
{
	return new rgba_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF), (double)(q.a * 1 / (double)0xFF));
}
public static implicit operator rgbla_d(rgba_b q)
{
	double L=q.d;
	return new rgbla_d((double)((q.r / L) * 1 / (double)0xFF), (double)((q.g / L) * 1 / (double)0xFF), (double)((q.b / L) * 1 / (double)0xFF), (double)((L/Sqrt3) * 1 / (double)0xFF), (double)((((q.a))) * 1 / (double)0xFF));
}
public static implicit operator bgra_d(rgba_b q)
{
	return new bgra_d((double)(q.r * 1 / (double)0xFF), (double)(q.g * 1 / (double)0xFF), (double)(q.b * 1 / (double)0xFF), (double)(q.a * 1 / (double)0xFF));
}
public static explicit operator lum_d(rgba_b q)
{
	return new lum_d((double)(q.d / rgba_b.Sqrt3 * 1 / (double)0xFF));
}
public static explicit operator rgb_f(rgba_b q)
{
	return new rgb_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static explicit operator bgr_f(rgba_b q)
{
	return new bgr_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF));
}
public static implicit operator argb_f(rgba_b q)
{
	return new argb_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF), (float)(q.a * 1 / (float)0xFF));
}
public static implicit operator abgr_f(rgba_b q)
{
	return new abgr_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF), (float)(q.a * 1 / (float)0xFF));
}
public static implicit operator rgba_f(rgba_b q)
{
	return new rgba_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF), (float)(q.a * 1 / (float)0xFF));
}
public static implicit operator rgbla_f(rgba_b q)
{
	double L=q.d;
	return new rgbla_f((float)((q.r / L) * 1 / (float)0xFF), (float)((q.g / L) * 1 / (float)0xFF), (float)((q.b / L) * 1 / (float)0xFF), (float)((L/Sqrt3) * 1 / (float)0xFF), (float)((((q.a))) * 1 / (float)0xFF));
}
public static implicit operator bgra_f(rgba_b q)
{
	return new bgra_f((float)(q.r * 1 / (float)0xFF), (float)(q.g * 1 / (float)0xFF), (float)(q.b * 1 / (float)0xFF), (float)(q.a * 1 / (float)0xFF));
}
public static explicit operator lum_f(rgba_b q)
{
	return new lum_f((float)(q.d / rgba_b.Sqrt3 * 1 / (float)0xFF));
}

        
	    
	    public rgba_b Interpolate (rgba_b b, double x)
	    {
			return new rgba_b ((byte)(this.r + (b.r - this.r) * x),(byte)(this.g + (b.g - this.g) * x),(byte)(this.b + (b.b - this.b) * x),(byte)(this.a + (b.a - this.a) * x));
		}

        
		public double d
		{
			get {
				return Math.Sqrt (r * r + g * g+ b * b);
			}
		}
        public static double Sqrt3=Math.Sqrt((double) 0xFF*0xFF*3);

        public rgba_b Greyscale
        {
            get {
                byte d = (byte) (this.d / Sqrt3*0xFF);

                return new rgba_b (d, d, d, a);
            }
        }

		public rgba_b Invert
		{
			get {
				return new rgba_b (0xFF - r,0xFF - g,0xFF - b, a);
			}
		}

        
		public rgba_b Normal
		{
			get {
				double d = this.d;
				return new rgba_b((byte)(r/d*0xFF),(byte)(g/d*0xFF),(byte)(b/d*0xFF),a);
			}
		}
		
		
		public override String ToString()
		{
		    StringBuilder R = new StringBuilder();
		    R.Append("rgba_b(");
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

