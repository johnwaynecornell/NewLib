// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using NewLib;

namespace GLInterop
{
	public struct Element
	{
		public class Count : Attribute
		{
			public int count;

			public Count(int count)
			{
				this.count = count;
			}
		}

		public class DataType : Attribute
		{
			public Gl.e_DataType type;

			public DataType(Gl.e_DataType type)
			{
				this.type = type;
			}
		}

		public class Location : Attribute
		{
			public String loc;

			public Location(String loc)
			{
				this.loc = loc;
			}
		}

		public static Buffer GetBuffer(Program P, VAO Vao, Type T)
		{
			Vao.Bind ();

			Buffer B = new Buffer ();

			FieldInfo [] fields = T.GetFields ();

			foreach (FieldInfo f in fields) {
				Element.DataType d = f.GetCustomAttribute<Element.DataType> ();
				Element.Count c = f.GetCustomAttribute<Element.Count> ();
				Element.Location l = f.GetCustomAttribute<Element.Location> ();

				if (d != null) {
					int o = P.AttributeLocation (l.loc);

					if (o != -1) {
						B.EnableAttrib (o);
						GL.VertexAttribPointer ((uint) o, c.count, (int) d.type, false, Marshal.SizeOf (T), (IntPtr)Marshal.OffsetOf (T, f.Name));
					}

				}

			}

			return B;

			/*
			 GLInterop.Buffer B = new GLInterop.Buffer ();
		B.Data (verts, verts.Length * System.Runtime.InteropServices.Marshal.SizeOf(typeof(vertex)));

		Lightning.TranslucentZen.Vec2D_d[] v2 = new Vec2D_d[o.Count];
		Lightning.TranslucentZen.Vec3D_d[] n = new Vec3D_d[o.Count];

		for (int i = 0; i < v2.Length; i++) {
			v2 [i] = o [i].textel;
			n [i] = o [i].norm;
		}

		GLInterop.Buffer B2 = new GLInterop.Buffer ();
		B2.Data (v2, v2.Length * System.Runtime.InteropServices.Marshal.SizeOf(typeof(Lightning.TranslucentZen.Vec2D_d)));

		GLInterop.Buffer B3 = new GLInterop.Buffer ();
		B3.Data (n, n.Length * System.Runtime.InteropServices.Marshal.SizeOf(typeof(Lightning.TranslucentZen.Vec3D_d)));

		Trick T = new Trick ();

		B.EnableAttrib (0);
		gl.VertexAttribPointer (0, 4, (Gl._enum) (int) Gl.e_DataType.DOUBLE, (Gl._boolean) 0, System.Runtime.InteropServices.Marshal.SizeOf(typeof(vertex)), T);

		B2.EnableAttrib (1);

		gl.VertexAttribPointer (1, 2, (Gl._enum) (int) Gl.e_DataType.DOUBLE, (Gl._boolean) 0, System.Runtime.InteropServices.Marshal.SizeOf(typeof(Lightning.TranslucentZen.Vec2D_d)), T);

		B3.EnableAttrib (2);

		gl.VertexAttribPointer (2, 3, (Gl._enum) (int) Gl.e_DataType.DOUBLE, (Gl._boolean) 0, System.Runtime.InteropServices.Marshal.SizeOf(typeof(Lightning.TranslucentZen.Vec3D_d)), T);

			 */
		}
	}

	[Serializable]
	public struct BasicVertex
	{
		[Element.DataType(Gl.e_DataType.DOUBLE), Element.Count(4), Element.Location("inPosition")]
		public Vec3D_d Position;

		[Element.DataType(Gl.e_DataType.DOUBLE), Element.Count(3), Element.Location("inNormal")]
		public Pnt3D_d Normal;

		[Element.DataType(Gl.e_DataType.DOUBLE), Element.Count(4), Element.Location("inColor")]
		public rgba_d Color;

		[Element.DataType(Gl.e_DataType.DOUBLE), Element.Count(2), Element.Location("inTextel")]
		public Pnt2D_d Textel;

		public BasicVertex(Vec3D_d Position, Pnt3D_d Normal, rgba_d Color, Pnt2D_d Textel)
		{
			this.Position = Position;
			this.Normal = Normal;
			this.Color = Color;
			this.Textel = Textel;
		}
		
		public BasicVertex(BasicVertex S)
		{
			Position = S.Position;
			Normal = S.Normal;
			Color = S.Color;
			Textel = S.Textel;
		}

		public BasicVertex Clone()
		{
			return new BasicVertex(this);
		}
	}
}

