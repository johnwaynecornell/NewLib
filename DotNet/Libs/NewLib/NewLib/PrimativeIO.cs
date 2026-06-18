// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;

namespace NewLib
{
    public class PrimativeIO
    {
        public Stream stream;
        public byte[] buffer = new byte[4096];
        public int buffer_pos = 0;
        public int Length = 0;
        
        public PrimativeIO(Stream stream)
        {
            this.stream = stream;
        }

        public void Fill()
        {
            int E = buffer.Length - Length;

            if (E == 0)
            {
                buffer_pos = 0;
                Length = 0;

                E = buffer.Length;
            }

            Length += stream.Read(buffer, buffer_pos, E);
        }
        
        public void Flush()
        {
            if (buffer_pos != 0)
            {
                stream.Write(buffer, 0, buffer_pos);
                buffer_pos = 0;
            }
        }

        public void doWrite(IntPtr mem, int size)
        {
            while (size > 0)
            {
                int wsize = buffer.Length - buffer_pos;
                if (wsize > size) wsize = size;
                
                Marshal.Copy(mem, buffer, buffer_pos, wsize);
                buffer_pos += wsize;
                size -= wsize;
                mem = IntPtr.Add(mem, wsize);

                if (buffer_pos == buffer.Length) Flush();
            }
        }
        
        public void doRead(IntPtr mem, int size)
        {
            while (size > 0)
            {
                if (buffer_pos == Length) Fill();

                int wsize = Length - buffer_pos;
                if (wsize > size) wsize = size;
                
                Marshal.Copy( buffer, buffer_pos, mem, wsize);
                buffer_pos += wsize;
                size -= wsize;
                mem = IntPtr.Add(mem, wsize);
            }
        }

        public void Write(object O)
        {
            if (O is String)
            {
                O = ASCIIEncoding.UTF8.GetBytes(O as String);
            }
            
            GCHandle hand = GCHandle.Alloc(O, GCHandleType.Pinned);
            int size;
            if (O is Array)
            {
                size = 0;
                
                Array a = O as Array;
                for (int d = 0; d < a.Rank; d++)
                {
                    int l = a.GetLength(d);
                    Write(l);
                    if (l != 0)
                    {
                        if (size == 0) size = Marshal.SizeOf(O.GetType().GetElementType());
                        size *= l;
                    }

                }
            } else size = Marshal.SizeOf(O);

            doWrite(hand.AddrOfPinnedObject(), size);
            
            hand.Free();
        }

        public void primRead(object O)
        {
            GCHandle hand = GCHandle.Alloc(O, GCHandleType.Pinned);
            int size;
            
            if (O is Array)
            {
                size = 0;
                
                Array a = O as Array;
                for (int d = 0; d < a.Rank; d++)
                {
                    int l = a.GetLength(d);

                    if (l != 0)
                    {
                        if (size == 0) size = Marshal.SizeOf(O.GetType().GetElementType());
                        size *= l;
                    }
                }
            } else size = Marshal.SizeOf(O);

            doRead(hand.AddrOfPinnedObject(), size);
            
            hand.Free();
        }
        
        public delegate object CreateDelegate();
        
        public Dictionary<Type, CreateDelegate> creators = new Dictionary<Type, CreateDelegate>
        {
            { typeof(bool), () => new bool()},
            { typeof(byte), () => new byte()},
            { typeof(sbyte), () => new sbyte()},
            { typeof(char), () => new char()},
            { typeof(decimal), () => new decimal()},
            { typeof(double), () => new double()},
            { typeof(float), () => new float()},
            { typeof(int), () => new int()},
            { typeof(uint), () => new uint()},
            { typeof(long), () => new long()},
            { typeof(ulong), () => new ulong()},
            { typeof(short), () => new short()},
            { typeof(ushort), () => new ushort()},
        };
        
        public static object[] EmptyObjectArray = new object[]{};
        
        public object Read(Type T)
        {
            Type RType;
            
            if (T == typeof(string)) 
            { 
                RType = typeof(String);
                T = typeof(byte[]);
            }
            else RType = T;
            
            object Ret;

            CreateDelegate c = null;
            
            if (T.IsArray)
            {
                int Rank = T.GetArrayRank();
                object[] dims = new object[Rank];

                Type[] args = new Type[Rank];
                for (int i = 0; i < Rank; i++)
                {
                    dims[i] = (int) Read(typeof(int));
                    args[i] = typeof(int);
                }
                
                ConstructorInfo ci = T.GetConstructor(args);

                Ret = ci.Invoke(dims);

                //if (Rank == 1) Ret = Array.CreateInstance(T, dims[0]);
                //else Ret = Array.CreateInstance(T, dims);
            } else if (creators.TryGetValue(T, out c))
            {
                Ret = c();
            } else if (T.IsValueType)
            {
                DynamicMethod dm = new DynamicMethod("create_"+T.Name, typeof(object), Type.EmptyTypes);
                ILGenerator gen = dm.GetILGenerator();
                LocalBuilder l = gen.DeclareLocal(T);
                gen.Emit(OpCodes.Ldloc, l);
                gen.Emit(OpCodes.Box, T);
                gen.Emit(OpCodes.Ret);

                c = (CreateDelegate) dm.CreateDelegate(typeof(CreateDelegate));
                creators[T] = c;
                //ValueType
                //ConstructorInfo CI = T.GetConstructor(Type.EmptyTypes);
                //Ret = CI.Invoke(EmptyObjectArray);

                Ret = c();
            } else throw new IOException("PrimativeIO only handles structures, not ("+T.FullName+")");

            primRead(Ret);
            if (RType == typeof(string)) Ret = ASCIIEncoding.UTF8.GetString((byte[]) Ret);
            return Ret;
        }
    }
}