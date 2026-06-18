// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace NewLib
{
    public class StdIO : IDisposable
    {
        public StreamReader In;
        public StreamWriter Out;

        public static StdIO _std;

        public static StdIO std
        {
            get
            {
                if (_std == null) _std = new StdIO();
                return _std;
            }
        }

        public StdIO()
        {
            In = new StreamReader(new FileStream("/dev/stdin", FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
            Out = new StreamWriter(new FileStream("/dev/stdout", FileMode.Open, FileAccess.Write, FileShare.ReadWrite));
            Out.AutoFlush = true;
        }

        public bool EndOfStream
        {
            get { return In.EndOfStream; }
        }

        private bool _Closed;

        public bool Closed
        {
            get { return _Closed; }
        }

        public void Close()
        {
            if (_Closed) return;
            In.Close();
            Out.Close();

            In = null;
            Out = null;

            _Closed = true;
        }

        ~StdIO()
        {
            Dispose(false);
        }

        public virtual int Peek()
        {
            return In.Peek();
        }

        public virtual int Read()
        {
            return In.Read();
        }

        public virtual int Read(char[] buffer, int index, int count)
        {
            return In.Read(buffer, index, count);
        }

        [System.Runtime.InteropServices.ComVisible(false)]
        public virtual System.Threading.Tasks.Task<int> ReadAsync(char[] buffer, int index, int count)
        {
            return In.ReadAsync(buffer, index, count);
        }

        public virtual int ReadBlock(char[] buffer, int index, int count)
        {
            return In.ReadBlock(buffer, index, count);
        }

        [System.Runtime.InteropServices.ComVisible(false)]
        public virtual System.Threading.Tasks.Task<int> ReadBlockAsync(char[] buffer, int index, int count)
        {
            return In.ReadBlockAsync(buffer, index, count);
        }

        public virtual string ReadLine()
        {
            return In.ReadLine();
        }

        [System.Runtime.InteropServices.ComVisible(false)]
        public virtual System.Threading.Tasks.Task<string> ReadLineAsync()
        {
            return In.ReadLineAsync();
        }

        public virtual string ReadToEnd()
        {
            return In.ReadToEnd();
        }

        [System.Runtime.InteropServices.ComVisible(false)]
        public virtual System.Threading.Tasks.Task<string> ReadToEndAsync()
        {
            return In.ReadToEndAsync();
        }

        public virtual bool AutoFlush
        {
            get { return Out.AutoFlush; }
            set { Out.AutoFlush = value; }
        }

        public virtual IFormatProvider FormatProvider
        {
            get { return Out.FormatProvider; }
        }

        public virtual void Flush()
        {
            Out.Flush();
        }

        public static IEnumerable<String> enumStdin()
        {
            while (!std.EndOfStream) yield return std.ReadLine();
        }

        
        [System.Runtime.InteropServices.ComVisible(false)]
        public virtual System.Threading.Tasks.Task FlushAsync()
        {
            return Out.FlushAsync();
        }



        [ComVisible(false)]
        public virtual System.Threading.Tasks.Task WriteAsync(char[] buffer, int index, int count)
        {
            return Out.WriteAsync(buffer, index, count);
        }

        [ComVisible(false)]
        public virtual System.Threading.Tasks.Task WriteLineAsync()
        {
            return Out.WriteLineAsync();
        }

        [ComVisible(false)]
        public virtual System.Threading.Tasks.Task WriteLineAsync(char value)
        {
            return Out.WriteLineAsync(value);
        }

        [ComVisible(false)]
        public virtual System.Threading.Tasks.Task WriteLineAsync(string value)
        {
            return Out.WriteLineAsync(value);
        }

        [ComVisible(false)]
        public virtual System.Threading.Tasks.Task WriteLineAsync(char[] buffer, int index, int count)
        {
            return Out.WriteLineAsync(buffer, index, count);
        }


        public virtual void Write(char value)
        {
            Out.Write(value);
        }

        public virtual void Write(char[] buffer)
        {
            Out.Write(buffer);
        }

        public virtual void Write(char[] buffer, int index, int count)
        {
            Out.Write(buffer, index, count);
        }


        public virtual void Write(bool value)
        {
            Out.Write(value);
        }

        public virtual void Write(int value)
        {
            Out.Write(value);
        }

        public virtual void Write(uint value)
        {
            Out.Write(value);
        }

        public virtual void Write(long value)
        {
            Out.Write(value);
        }

        public virtual void Write(ulong value)
        {
            Out.Write(value);
        }

        public virtual void Write(float value)
        {
            Out.Write(value);
        }

        public virtual void Write(double value)
        {
            Out.Write(value);
        }

        public virtual void Write(Decimal value)
        {
            Out.Write(value);
        }

        public virtual void Write(string value)
        {
            Out.Write(value);
        }

        public virtual void Write(object value)
        {
            Out.Write(value);
        }

        public virtual void Write(string format, object arg0)
        {
            Out.Write(format, arg0);
        }

        public virtual void Write(string format, object arg0, object arg1)
        {
            Out.Write(format, arg0, arg1);
        }

        public virtual void Write(string format, object arg0, object arg1, object arg2)
        {
            Out.Write(format, arg0, arg1, arg2);
        }

        public virtual void Write(string format, params object[] arg)
        {
            Out.Write(format, arg);
        }

        public virtual void WriteLine()
        {
            Out.WriteLine();
        }

        public virtual void WriteLine(char value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(char[] buffer)
        {
            Out.WriteLine(buffer);
        }

        public virtual void WriteLine(char[] buffer, int index, int count)
        {
            Out.WriteLine(buffer, index, count);
        }

        public virtual void WriteLine(bool value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(int value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(uint value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(long value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(float value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(double value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(Decimal value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(string value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(object value)
        {
            Out.WriteLine(value);
        }

        public virtual void WriteLine(string format, object arg0)
        {
            Out.WriteLine(format, arg0);
        }

        public virtual void WriteLine(string format, object arg0, object arg1)
        {
            Out.WriteLine(format, arg0, arg1);
        }

        public virtual void WriteLine(string format, object arg0, object arg1, object arg2)
        {
            Out.WriteLine(format, arg0, arg1, arg2);
        }

        public virtual void WriteLine(string format, params object[] arg)
        {
            Out.WriteLine(format, arg);
        }

        [ComVisible(false)]
        public virtual System.Threading.Tasks.Task WriteAsync(char value)
        {
            return Out.WriteAsync(value);
        }

        [ComVisible(false)]
        public virtual System.Threading.Tasks.Task WriteAsync(string value)
        {
            return Out.WriteAsync(value);
        }

        [ComVisible(false)]
        public System.Threading.Tasks.Task WriteAsync(char[] buffer)
        {
            return Out.WriteAsync(buffer);
        }

        [ComVisible(false)]
        public System.Threading.Tasks.Task WriteLineAsync(char[] buffer)
        {
            return Out.WriteLineAsync(buffer);
        }

        private void ReleaseUnmanagedResources()
        {
            // TODO release unmanaged resources here
        }

        private void Dispose(bool disposing)
        {
            ReleaseUnmanagedResources();
            if (disposing)
            {
                In?.Dispose();
                Out?.Dispose();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}