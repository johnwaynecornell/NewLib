// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using Lightning;

namespace TestThreading
{
    class Program
    {
	    public static int longHashInt32(ulong hash)
	    {
		    return (int) ((uint) ((~(hash >> 32))&0xFFFFFFFF) + (uint) (hash&0xFFFFFFFF));
	    }

	    public class A
	    {
		    public string test { get; set; } = "testing";
		    public int i { get; set; } = 5;
	    }

	    public class B
	    {
		    public int i { get; set; } = 6;
		    public Rectangle R { get; set; }= new Rectangle( 5, 6, 7, 8 );
		    
	    }
	    
        static void Main(string[] args)
        {
	        A _a = new A();
	        B _b = new B();

	        byte[] buff = new byte[] { 1, 2, 3, 4, 5 };
	        
	        
	        StreamWriter W = new StreamWriter("test.tmp");
	        SerializeJsonMulti.Serialize(_a, W);
	        SerializeJsonMulti.Serialize(_b, W);
	        SerializeJsonMulti.Serialize(null, W);
	        SerializeJsonMulti.Serialize(buff, W);
			W.Close();

			_a = null;
			_b = null;
			buff = null;

			StreamReader R = new StreamReader("test.tmp");
			_a = (A)SerializeJsonMulti.Deserialize(R);
			_b = (B)SerializeJsonMulti.Deserialize(R);
			object _c = SerializeJsonMulti.Deserialize(R);
			buff = (byte[]) SerializeJsonMulti.Deserialize(R);
			R.Close();
			
			Hash h = new PJW_Hash();

			String S = "hello";
			
			ulong c = h.hash(0, "System.Reflection.AssemblyTitleAttribute");
			ulong c2 = h.hash(0, "System.Reflection.AssemblyDescriptionAttribute");

			int b = longHashInt32(c);
			int b2 = longHashInt32(c2);
			
			TestC ();
		}



		static void TestC()
		{
			Spline t = new Spline(new List<Pair<double, double>>{new Pair<double,double>(0.0,1), new Pair<double,double>(0.25,0), new Pair<double,double>(0.5,1), new Pair<double,double>(0.75,1), new Pair<double,double>(1.0,0)});
		
			double y1 = t.Interpolate (0.125);
			double y2 = t.Interpolate (0.125, 0);
		
			int[] inp = new int[]{0, 1,2,3,4,5,6,7,8,9,10};
			int[] outp = new int[inp.Length];

			int dif = 1 - inp.Length - inp.Length % 2;

			for (int i = 0; i < inp.Length; i++) {
				int index = i << 1;
				if (index >= inp.Length)
					index += dif;

				outp [i] = inp [index];
			}
		}

        public static bool ThreadBody(Arg<_Threading.Thread, Object> Arg)
        {
            _Threading.Barrier b = (_Threading.Barrier) Arg.b;

            for (int i = 0; i < 10000; i++) 
            {
                _Threading.Thread.Current.Suspend(b);
            }

            return false;
        }

    }
}
