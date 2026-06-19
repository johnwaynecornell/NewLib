// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Reflection;
using CrystalCatalystLibrary.net;
using Lightning;
using NewLib;

namespace TestNewLib
{
	class MainClass
	{
		public static void Main(string[] args)
		{
			CodeWriter cw = new CodeWriter();
			
			cw.WriteLine("using System");
			cw.WriteLine("using System.Reflection;");
			cw.WriteLine("using Gtk;");
			cw.WriteLine("using Lightning.V1;");
			cw.WriteLine("using NewLib;");

			cw.WriteLine("namespace TestNewLib");
			cw.scope_in();
			
			cw.WriteLine("class MainClass");
			cw.scope_in();
			cw.WriteLine("public static void Main(string[] args)");
			cw.scope_in();
			cw.WriteLine("CodeWriter cw = new CodeWriter();");
			cw.scope_out();
			cw.scope_out();
			cw.scope_out();

			Console.WriteLine(cw.ToString());
			
			
			
			_Threading.Batch.batch = new _Threading.Batch(8);

			double[,] a = new double [,]{ { 100, 2, 3}, 
				                          { 200, 4, 3 }};

			double z = Nth.Interpolate<double>(a, new double[]{1, 1.5}, (A, B, q) => { return A + (B - A) * q;});

			DateTime _B = DateTime.Now;
			//testMatrices();
			DateTime _E = DateTime.Now;
			
			Console.WriteLine((_E-_B).TotalSeconds);


			double[,] test = new double[,] { { 12, 24, 36 }, { 0, 2, 3 } };

			double v = Nth.Interpolate<double>(test, new double[] { .5, 2 }, (A, B, x) =>
			{
				if (x == 0) return A;
				return A + (B - A) * x;
			});


			Application.Init(args);
			MainWindow win = new MainWindow ();
			//FilterWindow win = new FilterWindow();

			win.wnd.Show(true);
			Application.Run();
			
			_Threading.Batch.batch.Exit ();
		}
		public static void testMatrices()
		{
			Mat3D_d Q = Mat3D_d.Identity;

			Random rand = new Random(0);
			
			bool condition = true;

			for (int i = 0; i < 100000; i++)
			{
				int op = rand.Next(4);

				if (op < 3)
				{
					double th = rand.NextDouble() * Math.PI * 2.0;
					Mat3D_d t;
					
					if (op ==0) t = Mat3D_d.rotate_xy(th);
					else if (op ==1) t = Mat3D_d.rotate_yz(th);
					else t = Mat3D_d.rotate_zx(th);

					Q = t * Q;
				} else if (op == 3)
				{
					double x = (rand.NextDouble()-.5)*2.0 * 10;
					double y = (rand.NextDouble()-.5)*2.0 * 10;
					double z = (rand.NextDouble()-.5)*2.0 * 10;
					
					Q = Mat3D_d.translate(x,y,z) * Q;
				}

				Mat3D_d I = Q.Inverse();
				Mat3D_d R = Q * I;
				
				foreach (FieldInfo f in I.GetType().GetFields())
				{
					if (f.Name.Equals("Identity")) continue;
					
					double A = (double) f.GetValue(Mat3D_d.Identity);
					double B = (double) f.GetValue(R);

					double q = Math.Abs(B - A);

					if (q > .0000001)
					{
						condition = false;
					}
				}

				Vec3D_d v = new Vec3D_d((rand.NextDouble() - .5) * 2.0 * 10, (rand.NextDouble() - .5) * 2.0 * 10,
					(rand.NextDouble() - .5) * 2.0 * 10, rand.Next(2)==0 ? 1 : 0);

				Vec3D_d v2 = Q * v;
				Vec3D_d v3 = I * v2;

				Vec3D_d d = v3 - v;

				if (Math.Abs(v3.w - v.w) > .00000001)
				{
					condition = false;
				}
				if (d.length > .00000001)
				{
					condition = false;
				}

				if (Math.Sign(v.x) != Math.Sign(v3.x))
				{
					condition = false;
				}
				
				if (Math.Sign(v.y) != Math.Sign(v3.y))
				{
					condition = false;
				}
				
				if (Math.Sign(v.z) != Math.Sign(v3.z))
				{
					condition = false;
				}
				


			}
		}
	}
}
