// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using Lightning.V1;

namespace Lightning
{
    public class SoftCall
    {
        public object? This;
        public MethodInfo? Method;
        public Object[]? Parameters;
        public Object? Return;
        public Type? CallType = null;

        public object? tag = null;

        public bool KnownValue = false;
        public Object? Value;

        public int debugIndex = -1;

        public String? Description = null;

        public virtual SoftCall Clone()
        {
            SoftCall R = new SoftCall(); 
            R.SetFields(Method, This, (object?[]?) Parameters?.Clone());
            R.Description = Description;
            return R;
        }
        
        public interface IRecorder
        {
            object DoCall(SoftCall call);

            MacroRecorder macroRecorder
            {
                get;
            }
        }

        public class MacroRecorder
        {
            public QuickList<SoftCall.List> Recordings = 
                new QuickList<SoftCall.List>();
            
            private bool _Recording;

            public object? This;

            public MacroRecorder(object? This)
            {
                this.This = This;
            }

            public int level = 0;
            
            public bool isRecording
            {
                get
                {
                    return _Recording;
                }
            }

            public void Record()
            {
                level++;
                SoftCall.List R = new List();
                R.This = This;
                
                Recordings.Add(R);
                _Recording = true;
            }

            public SoftCall.List Stop()
            {
                level--;
                SoftCall.List? Return = Recordings.PopTail();
                
                _Recording = Recordings.Head != null;

                return Return!;
            }
            public SoftCall.List Recording
            {
                get
                {
                    return Recordings.Tail!.Value;
                }
            }

            public void Add(SoftCall call)
            {
                Recording.Add(call);
            }
            
        }

        public SoftCall()
        {
        }

        makeCallDelegate? _delegate = null;
        
        public SoftCall(MethodInfo Method, object? This, params object?[]? Parameters)
        {
            SetFields(Method, This, Parameters);
        }
        
        public void SetFields(MethodInfo Method, object? This, object?[]? Parameters)
        {
            if (Method == null) throw new ArgumentNullException("The creation of a Call instance needs a method info");
            if (Parameters != null && Method.GetParameters().Count() != Parameters.Length) System.Diagnostics.Debugger.Break();

            this.Method = Method;
            this.Parameters = Parameters;
            this.This = This;
            CallType = Method.ReturnType;

            lock (makeCall)
            {
                if (!makeCall.TryGet(Method, ref _delegate))
                {
                    DynamicMethod dmMakeCall = new DynamicMethod("makeCall_" + Method.Name, typeof(object),
                        new Type[] { typeof(object), typeof(object[]) });

                    ILGenerator gen = dmMakeCall.GetILGenerator();
                    ParameterInfo[] par = Method.GetParameters();


                    if (!Method.IsStatic)
                    {
                        /*
                        Label P;

                        gen.Emit(OpCodes.Ldarg, 0);
                        gen.Emit(OpCodes.Ldnull);
                        gen.Emit(OpCodes.Ceq);

                        P = gen.DefineLabel();
                        gen.Emit(OpCodes.Brtrue, P);
                        */
                        gen.Emit(OpCodes.Ldarg, 0);
                        Type PType = Method.DeclaringType;
                        /* TODO */ // Verify correctness
                        //if (PType.IsValueType) gen.Emit(((PType.IsPrimitive || PType.IsEnum) ? OpCodes.Unbox_Any : OpCodes.Unbox), PType);
                        if (PType.IsValueType) gen.Emit(OpCodes.Unbox, PType);
                        
                    }

                    if (Parameters != null)
                    {
                        for (int I = 0; I < Parameters.Length; I++)
                        {
                            gen.Emit(OpCodes.Ldarg, 1);
                            gen.Emit(OpCodes.Ldc_I4, I);
                            gen.Emit(OpCodes.Ldelem, typeof(object));
                            //if (par[I].ParameterType.IsValueType) gen.Emit((par[I].ParameterType.IsPrimitive ? OpCodes.Unbox_Any : OpCodes.Unbox), par[I].ParameterType);
                            Type PType = par[I].ParameterType;
                            
                            /*TODO*/ //Verify cprrect behaviour with deliberate SoftCall definitions using value enum and struct
                            //now that parameter argument is on the stack if value or enum place directly on stack otherwise get pointer to struct
                            if (PType.IsValueType) gen.Emit(OpCodes.Unbox_Any, PType);
                        }
                    }

                    if (!Method.IsVirtual || Method.IsStatic) gen.Emit(OpCodes.Call, Method);
                    else gen.Emit(OpCodes.Callvirt, Method);


                    if (Method.ReturnType != typeof(void))
                    {
                        if (Method.ReturnType.IsValueType) gen.Emit(OpCodes.Box, Method.ReturnType);
                    }
                    else gen.Emit(OpCodes.Ldnull);

                    gen.Emit(OpCodes.Ret);

                    //if (This != null) EmitThis()
                    //for (int i=0; i<L; i++)
                    //{ Emit(arg1[i]; }

                    _delegate = (makeCallDelegate)dmMakeCall.CreateDelegate(typeof(makeCallDelegate))!;
                    makeCall[Method] = _delegate;
                }
            }
        }

        /*public override string ToString()
        {
            String Return = Lightning.SpiderMonkey.Utils.GetTypeName(Method.ReturnType)
                + " " + Lightning.SpiderMonkey.Utils.GetTypeName(Method.DeclaringType) + ":"+Method.Name+"(" + (This != null ? This.ToString() : "") + ")"
                + "[";

            int i = 0;
            
            if (Parameters != null)
            foreach (Object o in Parameters)
            {
                Return += (i == 0 ? "" : ", ");

                Return += (o == null) ? "{null}" : o.ToString();
                i++;
            }

            Return += "]\n";

            return Return;
        }*/

        public string _ToString()
        {
            System.Text.StringBuilder Return = new System.Text.StringBuilder();

            QuickList<object> stack = new QuickList<object>();

            
            BasicDelegate<SoftCall, SoftCall?> getL = call =>
            {
                return call;
            };
            
            SoftCall? initialCall = getL(this);
            if (initialCall != null) stack.Add(initialCall);

            int Indent = 0;

            while (stack.Head != null)
            {
                object? _o = stack.PopHead();
                if (_o == null) continue;

                if (_o is VoidDelegate vd0)
                {
                    vd0();
                    
                } else if (_o is SoftCall.List l)
                {
                    QuickList<object>.Node? cur = null;
                    
                    VoidDelegate vdStart = new VoidDelegate(() =>
                    {
                        Return.Append(new String('\t', Indent) + "[\n");

                        Indent++;
                    });

                    cur = stack.AddHead(vdStart);

                    for (QuickList<SoftCall>.Node? n = l.Head; n != null; n = n.Next)
                    {
                        SoftCall? c = getL(n.Value);
                        if (c == null) continue;
                        
                        if (!(c is List))
                        {
                            cur = stack.InsertAfter(cur!,
                                new VoidDelegate(() => { Return.Append(new String('\t', Indent)); }));
                        }

                        
                        cur = stack.InsertAfter(cur!, c);

                        if (!(c is List))
                        {
                            cur = stack.InsertAfter(cur!, new VoidDelegate(() => { Return.Append("\n"); }));
                        }
                    }

                    VoidDelegate vdEnd = new VoidDelegate(() =>
                    {
                        Indent--;
                        Return.Append(new String('\t', Indent)+"]\n");
                    });

                    cur = stack.InsertAfter(cur!, vdEnd);
                    
                } else if (_o.GetType() == typeof(SoftCall))
                {
                    SoftCall  softCall = _o as SoftCall;
                    MethodInfo? Method = softCall.Method;
                    Object[]? Parameters = softCall.Parameters;

                    if (Method != null)
                    {
                        if (Method.ReturnType != typeof(void))
                        {
                            Return.Append(Method.ReturnType.Name);
                            Return.Append(" ");
                        }

                        Return.Append(Method.Name);
                    }
                    Return.Append("(");

                    int i = 0;

                    if (Parameters != null)
                        foreach (Object? o in Parameters)
                        {
                            if (i != 0) Return.Append(", ");

                            Return.Append((o == null) ? "null" : o.ToString());
                            i++;
                        }

                    Return.Append(")");

                    if (Method != null && Method.ReturnType != typeof(void))
                    {
                        Return.Append(" := ");
                        
                        Return.Append(softCall.Return == null ? "null" : softCall.Return.ToString());
                    }

                    if (!ReferenceEquals(softCall.Description, null))
                    {
                        Return.Append("\t");
                        Return.Append(softCall.Description);
                    }
                } else Return.Append(_o.ToString());
            }

            return Return.ToString();
        }

        public class CropEntry
        {
            public CropEntry? prev;
            public List? source;
            public QuickList<SoftCall>.Node? n = null;

            public SoftCall.List? L = new List();
        }
        
        public SoftCall? Crop()
        {
            if (!(this is List)) return this;

            List? l = this as List;
            if (l == null) return null;

            CropEntry entry = new CropEntry();
            entry.source = l;
            entry.n = l.Head;
            
            CropEntry? cur = entry;

            while (cur != null)
            {
                if (cur.n == null)
                {
                    if (cur.L?.Head != null)
                    {
                        SoftCall v;
                        
                        if (cur.L.Head == cur.L.Tail) v = cur.L.Head.Value;
                        else v = cur.L;

                        if (cur.prev == null) return v;

                        cur.prev.L?.Add(v);
                    }

                    cur = cur.prev;
                    continue;
                }

                if (cur.n!.Value is List)
                {
                    entry = new CropEntry();
                    entry.source = cur.n.Value as List;
                    entry.n = entry.source?.Head;

                    cur.n = cur.n.Next;

                    entry.prev = cur;
                    cur = entry;
                }
                else
                {
                    cur.L?.Add(cur.n.Value);
                    cur.n = cur.n.Next;
                }
                
            }

            return null;
        }

        public override string ToString()
        {
            return _ToString() ?? "";
        }

        public virtual Object? Invoke()
        {
            Invoke(This);
            return Return;
        }


        public delegate object? makeCallDelegate(object? This, object[]? parameters);

        /* TODO */ // place in [MethodInfo] Dictionary
        protected static QuickDict<MethodInfo, makeCallDelegate> makeCall =
            new QuickDict<MethodInfo, makeCallDelegate>();
        
        public virtual Object? Invoke(object? This)
        {
            Return = _delegate!(This, Parameters);
            return Return;
        }

        public virtual Object? InvokeRaw(object? This)
        {
            Return = Method!.Invoke(This, Parameters);
            return Return;
        }

        
        public class List : SoftCall, System.Collections.Generic.IList<SoftCall>
        {
            public QuickList<SoftCall> Storage = new QuickList<SoftCall>();

            public static void Assert(bool cond)
            {
                if (!cond) throw new Exception();
            }

            public QuickList<SoftCall>.Node? Head
            {
                get => Storage.Head;
            }

            public QuickList<SoftCall>.Node? Tail
            {
                get => Storage.Tail;
            }
            
            public override SoftCall Clone()
            {
                QuickList<object> o = new ();
                FunctionStack fs = new FunctionStack();
                fs.AddHandler<SoftCall>(c=>true, (stack, call, parameters, status) =>
                {
                    if (call is List)
                    {
                        fs.add_objects(null, new FunctionStack.stack_call((functionStack, objects) =>
                        {
                            List R = new List();
                            object e;
                            do
                            {
                                e = o.PopHead();
                                if (e is SoftCall) R.Storage.AddHead(e as SoftCall);
                                else if (!(e is SentinelObject)) throw new Exception("Unallowed in list");
                            } while (e is SentinelObject == false);

                            o.AddHead(R);
                            return true;
                        }));
                        fs.add_range(null, call as List);
                        o.AddHead(new SentinelObject("list", null));
                    } else o.AddHead(call.Clone());
                    
                    status.Success = true;
                    return true;
                });

                using (fs.stateScope(new FunctionStack.State()))
                {
                    fs.add_objects(null, this);
                    fs.process();
                    if (o.Count != 1) throw new Exception($"1 object expecte on stack got {o.Count}");

                    return (SoftCall)o.Head.Value;
                }
            }

            /*
            public override string ToString()
            {
                int i = 0;
                StringBuilder Return = new StringBuilder();
                Return.Append("[\n");
                foreach (SoftCall call in this)
                {
                    //if (i != 0) Return += ", ";
                    Return.Append(call.ToString());
                    Return.Append("\n");
                    i++;
                }

                Return.Append("]");
                return Return.ToString();
            } */

            /* TODO */ //flatten

            public List Flatten()
            {
                List R = new List();

                R.Add(this);

                for (QuickList<SoftCall>.Node? n = R.Head; n != null; n = n.Next)
                {
                    if (n.Value is SoftCall.List)
                    {
                        QuickList<SoftCall>.Node? cur = n;
                        SoftCall.List? l = n.Value as SoftCall.List;

                        for (QuickList<SoftCall>.Node? n2 = l?.Head; n2 != null; n2 = n2.Next)
                        {
                            cur = R.Storage.InsertAfter(cur!, n2.Value);
                        }

                        R.Storage.RemoveNode(n);
                    }
                }

                return R;
            }
            
            public override Object? Invoke(object? This)
            {
                foreach (SoftCall C in this)
                    C.Invoke(This);

                return null;
            }

            public override Object? InvokeRaw(object? This)
            {
                foreach (SoftCall C in this)
                    C.InvokeRaw(This);

                return null;
            }
            
            #region System.Collections.Generic.IList<Call> Members

            public int IndexOf(SoftCall item)
            {
                return Storage.IndexOf(item);
            }

            public void Insert(int index, SoftCall? item)
            {
                Assert(item != null);
                Storage.Insert(index, item!);
            }

            public void RemoveAt(int index)
            {
                Storage.RemoveAt(index);
            }

            public SoftCall this[int index]
            {
                get { return Storage[index]!; }
                set
                {
                    Assert(value != null);

                    Storage[index] = value!;
                }
            }

            #endregion

            #region ICollection<Call> Members

            public void Add(SoftCall? item)
            {
                Assert(item != null);
                Storage.Add(item!);
            }

            public void Clear()
            {
                Storage.Clear();
            }

            public bool Contains(SoftCall item)
            {
                return Storage.Contains(item);
            }

            public void CopyTo(SoftCall[] array, int arrayIndex)
            {
                Storage.CopyTo(array, arrayIndex);
            }

            public int Count
            {
                get { return Storage.Count; }
            }

            public bool IsReadOnly
            {
                get { return false; }
            }

            public bool Remove(SoftCall item)
            {
                return Storage.Remove(item);
            }

            #endregion

            #region System.Collections.Generic.IEnumerable<Call> Members

            public System.Collections.Generic.IEnumerator<SoftCall> GetEnumerator()
            {
                return Storage.GetEnumerator();
            }

            #endregion

            #region IEnumerable Members

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return Storage.GetEnumerator();
            }

            #endregion
        }
    }

}