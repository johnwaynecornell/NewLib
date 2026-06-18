// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    [Serializable]
    public class Pair<A, B>
    {
        public A? a;
        public B? b;

        public Pair()
        {
            a = default(A); b = default(B);
        }

        public Pair(A? a, B? b)
        {
            this.a = a; this.b = b;
        }
    }

    public delegate B BasicDelegate<A, B>(A arg);
    public delegate B ReturnDelegate<B>();
    public delegate void VoidDelegate();
    public delegate void ArgumentDelegate<A>(A? arg);

    public delegate C Binary<A, B, C>(Pair<A, B> Arg);

    public class _Math
    {
        public static
            T? Average<T>(IEnumerable<T> Input, Binary<T, T, T> Addition, Binary<T, int, T> Division)
        {
            T? Register = default(T);
            bool Init = false;

            int Count = 0;

            foreach (T t in Input)
            {
                Count++;
                if (!Init) { Register = t; Init = true; }
                else
                {
                    Register = Addition(new Pair<T, T>(Register!, t));
                }
            }

            return Division(new Pair<T, int>(Register!, Count));
        }
    }
}