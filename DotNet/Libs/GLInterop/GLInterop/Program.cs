// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.IO;
using NewLib;

namespace GLInterop
{
	public class Shader : IDisposable
	{
		public uint Handle;

		public Shader(String Source, bool isVertex)
		{
			Handle = GL.Shader (Source, isVertex);

			if (Handle == 0)
				throw new IOException (System.Runtime.InteropServices.Marshal.PtrToStringAnsi(GL.TextError ()));
		}

		public virtual void Dispose()
		{
			GL.DeleteShader (Handle);
		}

		public static Shader ShaderFromPath(String Path, bool isVertex)
		{
			StreamReader R = new StreamReader (Path);
			String S = R.ReadToEnd ();

			R.Close ();

			return new Shader (S, isVertex);
		}
	}

	public class Program : IDisposable
	{
		public uint Handle;

		public Program (Shader Vertex, Shader Fragment)
		{
			Handle = GL.Program (Fragment.Handle, Vertex.Handle);
			
			if (Handle == 0)
				throw new IOException (System.Runtime.InteropServices.Marshal.PtrToStringAnsi(GL.TextError ()));
		}

		public void Use()
		{
			GL.UseProgram (Handle);
		}

		public virtual void Dispose()
		{
			GL.DeleteProgram (Handle);
		}

		public void Uniform(String Parameter, Vec2D_d v)
		{
			if (GL.UniformLocation (Handle, Parameter) <= -1)
				throw new ArgumentException (Parameter + " unknown");
			GL.UniformVertex3 (Handle, Parameter, ref v);
		}

		public void Uniform(String Parameter, Vec3D_d v)
		{if (GL.UniformLocation (Handle, Parameter) <= -1)
			throw new ArgumentException (Parameter + " unknown");

			GL.UniformVertex4 (Handle, Parameter, ref v);
		}

		public void Uniform(String Parameter, Pnt2D_d v)
		{
			if (GL.UniformLocation (Handle, Parameter) <= -1)
				throw new ArgumentException (Parameter + " unknown");
			GL.UniformVertex2 (Handle, Parameter, ref v);
		}

		public void Uniform(String Parameter, Pnt3D_d v)
		{if (GL.UniformLocation (Handle, Parameter) <= -1)
				throw new ArgumentException (Parameter + " unknown");

			GL.UniformVertex3 (Handle, Parameter, ref v);
		}

		
		public void Uniform(String Parameter, rgba_d v)
		{if (GL.UniformLocation (Handle, Parameter) <= -1)
			throw new ArgumentException (Parameter + " unknown");

			GL.UniformColor4 (Handle, Parameter, ref v);
		}


		public void Uniform(String Parameter, int v)
		{if (GL.UniformLocation (Handle, Parameter) <= -1)
			throw new ArgumentException (Parameter + " unknown");

			GL.Uniformi(Handle, Parameter, v);
		}

		public void Uniform(String Parameter, float v)
		{
			if (GL.UniformLocation (Handle, Parameter) <= -1)
				throw new ArgumentException (Parameter + " unknown");
			
			GL.Uniformf(Handle, Parameter, v);
		}


		public void Uniform(String Parameter, Mat3D_d M)
		{
			if (GL.UniformLocation (Handle, Parameter) <= -1)
				throw new ArgumentException (Parameter + " unknown");
			
			GL.LoadMatrix (Handle, Parameter, ref M);
		}

		public int UniformLocation(String Parameter)
		{
			return GL.UniformLocation (Handle, Parameter);
		}

		public int AttributeLocation(String Parameter)
		{
			return GL.AttributeLocation (Handle, Parameter);
		}
	}
}

