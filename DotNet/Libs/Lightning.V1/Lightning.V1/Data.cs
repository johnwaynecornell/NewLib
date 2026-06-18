// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Lightning
{
    public class Utils
    {
        public static IEnumerable<X> Chain<X>(X Begin, BasicDelegate<X, X> Read) where X : class
        {
            X x = Begin;

            while (x != null)
            {
                yield return x;
                x = Read(x);
            }
        }
    }

	namespace IO
	{
		public interface IStream
		{
			void Flush ();
			int Read (byte[] buffer, int offset, int count);

			long Seek (long offset, SeekOrigin origin);
			void SetLength (long value);
			void Write (byte[] buffer, int offset, int count);
			bool CanRead {
				get;

			}
			bool CanSeek {
				get;
			}
			bool CanWrite {
				get;
			}
			long Length {
				get;
			}
			long Position {
				get;
				set;
			}
			Stream Stream {
				get;
			}

			void Close();
		}

		public interface IDataStream : IStream
		{
			#region Read
			bool ReadUTFString(out String? val);
			bool ReadASCIString (out String? val);

			bool ReadASCI (out char val);
			bool ReadUTF (out char val);

			bool ReadBool(out bool val);
			bool ReadByte (out byte val);
			bool ReadShort(out short val);
			bool ReadInt (out int val);
			bool ReadLong (out long val);
			bool ReadUshort(out ushort val);
			bool ReadUint (out uint val);
			bool ReadUlong (out ulong val);

			bool ReadFloat(out float val);
			bool ReadDouble(out double val);

			#endregion

			#region Write
			void WriteUTFString(String val);
			void WriteASCIString (String val);

			void WriteASCI (char val);
			void WriteUTF (char val);

			void WriteBool(bool val);
			void WriteByte (byte val);
			void WriteShort(short val);
			void WriteInt (int val);
			void WriteLong (long val);
			void WriteUshort(ushort val);
			void WriteUint (uint val);
			void WriteUlong (ulong val);

			void WriteFloat(float val);
			void WriteDouble(double val);

			#endregion
		} 

		public class StreamProxy : Stream , IStream
		{
			public Stream outer;

			public StreamProxy(Stream outer)
			{
				this.outer = outer;

				DoRead = StandardRead;
				DoWrite = StandardWrite;

			}

			public override void Close ()
			{
				base.Close ();
				outer.Close ();
			}

			public delegate int ReadDelegate(byte[] buffer, int offset, int count);
			public delegate void WriteDelegate(byte[] buffer, int offset, int count);

			public ReadDelegate DoRead;
			public WriteDelegate DoWrite;

			#region implemented abstract members of Stream
			public override void Flush ()
			{
				outer.Flush ();
			}
			public int StandardRead (byte[] buffer, int offset, int count)
			{
				return outer.Read (buffer, offset, count);
			}

			public void StandardWrite (byte[] buffer, int offset, int count)
			{
				outer.Write (buffer, offset, count);
			}

			public override int Read (byte[] buffer, int offset, int count)
			{
				return DoRead (buffer, offset, count);
			}

			public override void Write (byte[] buffer, int offset, int count)
			{
				DoWrite (buffer, offset, count);
			}


			public override long Seek (long offset, SeekOrigin origin)
			{
				return outer.Seek (offset, origin);
			}
			public override void SetLength (long value)
			{
				outer.SetLength (value);
			}
			public override bool CanRead {
				get {
					return outer.CanRead;
				}
			}
			public override bool CanSeek {
				get {
					return outer.CanSeek;
				}
			}
			public override bool CanWrite {
				get {
					return outer.CanWrite;
				}
			}
			public override long Length {
				get {
					return outer.Length;
				}
			}
			public override long Position {
				get {
					return outer.Position;
				}
				set {
					outer.Position = value;
				}
			}
			#endregion

			#region IStream implementation

			public Stream Stream {
				get {
					return this;
				}
			}

			#endregion
		}

		public class DataStreamProxy : StreamProxy, IDataStream
		{
			bool byteSwap;

			byte[] buffer = new byte[16];
			byte[]? buffer2;

			protected bool tryRead(int Length)
			{
				if (byteSwap) {
					long p = Position;
					int c = Read (buffer2!, 0, Length);

					if (c != Length) {
						Position = p;
						return false;
					}

					for (int i=0; i<Length; i++) {
						buffer [i] = buffer2! [Length - 1 - i];
					}

					return true;

				} else {
					long p = Position;
					int c = Read (buffer, 0, Length);

					if (c != Length) {
						Position = p;
						return false;
					}

					return true;
				}

			}


			public DataStreamProxy(Stream outer, bool bigEndian) : base(outer)
			{
				byteSwap = machineBigEndian != bigEndian;

				if (byteSwap) {
					buffer2 = new byte[16];
				}

			}

			public static bool machineBigEndian
			{
				get {
					byte[] raw = new byte[] { 0, 0, 0, 1 };
					uint i = BitConverter.ToUInt32 (raw, 0);
					return i == 1;
				}
			}


			#region IDataStream implementation
			public bool ReadUTFString (out string? val)
			{
				throw new NotImplementedException ();
			}
			public bool ReadASCIString (out string? val)
			{
				val = null;
				long p;
				StringBuilder b = new StringBuilder ();

				bool done = false;

				if (Position == Length)
					return false;

				do {
					if (Position < Length) {

						char c;

						ReadASCI (out c);
						if (c == '\r') {
							p = Position;
							if (p < Length) {
								char c2;

								ReadASCI(out c2);
								if (c2 != '\n')
									Position = p;
							}

							done = true;
						} else if (c == '\n') {
							done = true;
						} else
							b.Append (c);
					} else
						done = true;
				} while (!done);

				val = b.ToString ();
				return true;
			}
			public bool ReadASCI (out char val)
			{
				val = (char)0;

				int b = ReadByte ();
				if (b == -1)
					return false;
				val = (char)b;
				return true;
			}
			public bool ReadUTF (out char val)
			{
				val = (char)0;

				long p = Position;
				StreamReader R = new StreamReader (this);
				int c = R.Read ();
				if (c == -1) {
					Position = p;
					return false;
				}

				val = (char)c; 
				return true;

			}
			public bool ReadBool (out bool val)
			{
				val = false;

				int r = ReadByte ();
				if (r == -1)
					return false;

				val = r != 0;
				return true;
			}
			public bool ReadByte (out byte val)
			{
				int r = ReadByte ();
				if (r == -1) {
					val = 0;
					return false;
				}

				val = (byte) r;
				return true;
			}
			public bool ReadShort (out short val)
			{
				if (!tryRead (2)) {
					val = 0;
					return false;
				}

				val = BitConverter.ToInt16 (buffer, 0);
				return true;
			}

			public bool ReadInt (out int val)
			{
				if (!tryRead (4)) {
					val = 0;
					return false;
				}

				val = BitConverter.ToInt32 (buffer, 0);
				return true;
			}
			public bool ReadLong (out long val)
			{
				if (!tryRead (8)) {
					val = 0;
					return false;
				}

				val = BitConverter.ToInt64 (buffer, 0);
				return true;
			}
			public bool ReadUshort (out ushort val)
			{
				if (!tryRead (2)) {
					val = 0;
					return false;
				}

				val = BitConverter.ToUInt16 (buffer, 0);
				return true;
			}
			public bool ReadUint (out uint val)
			{
				if (!tryRead (4)) {
					val = 0;
					return false;
				}

				val = BitConverter.ToUInt32 (buffer, 0);
				return true;
			}
			public bool ReadUlong (out ulong val)
			{
				if (!tryRead (8)) {
					val = 0;
					return false;
				}

				val = BitConverter.ToUInt64 (buffer, 0);
				return true;
			}
			public bool ReadFloat (out float val)
			{
				if (!tryRead (4)) {
					val = 0;
					return false;
				}

				val = BitConverter.ToSingle (buffer, 0);
				return true;
			}
			public bool ReadDouble (out double val)
			{
				if (!tryRead (8)) {
					val = 0;
					return false;
				}

				val = BitConverter.ToDouble (buffer, 0);
				return true;
			}

			public void WriteUTFString (string val)
			{
				StreamWriter w = new StreamWriter (this);
				w.WriteLine (val);
			}
			public void WriteASCIString (string val)
			{
				for (int i=0; i<val.Length; i++) {
					WriteByte ((byte)val [i]);
				}

				WriteByte ((byte)'\r');
				WriteByte ((byte)'\n');

			}
			public void WriteASCI (char val)
			{
				WriteByte ((byte)val);
			}
			public void WriteUTF (char val)
			{
				StreamWriter w = new StreamWriter (this);
				w.Write (val);


			}
			public void WriteBool (bool val)
			{
				WriteByte (val ? (byte) 1 : (byte) 0);
			}
			public void WriteShort (short val)
			{
				byte[] a = BitConverter.GetBytes (val);
				if (byteSwap)
					Array.Reverse (a);

				Write (a, 0, a.Length);
			}
			public void WriteInt (int val)
			{
				byte[] a = BitConverter.GetBytes (val);
				if (byteSwap)
					Array.Reverse (a);

				Write (a, 0, a.Length);
			}
			public void WriteLong (long val)
			{
				byte[] a = BitConverter.GetBytes (val);
				if (byteSwap)
					Array.Reverse (a);

				Write (a, 0, a.Length);
			}
			public void WriteUshort (ushort val)
			{
				byte[] a = BitConverter.GetBytes (val);
				if (byteSwap)
					Array.Reverse (a);

				Write (a, 0, a.Length);
			}
			public void WriteUint (uint val)
			{
				byte[] a = BitConverter.GetBytes (val);
				if (byteSwap)
					Array.Reverse (a);

				Write (a, 0, a.Length);
			}
			public void WriteUlong (ulong val)
			{
				byte[] a = BitConverter.GetBytes (val);
				if (byteSwap)
					Array.Reverse (a);

				Write (a, 0, a.Length);
			}
			public void WriteFloat (float val)
			{
				byte[] a = BitConverter.GetBytes (val);
				if (byteSwap)
					Array.Reverse (a);

				Write (a, 0, a.Length);
			}
			public void WriteDouble (double val)
			{
				byte[] a = BitConverter.GetBytes (val);
				if (byteSwap)
					Array.Reverse (a);

				Write (a, 0, a.Length);
			}
			#endregion
		}

	}


}
