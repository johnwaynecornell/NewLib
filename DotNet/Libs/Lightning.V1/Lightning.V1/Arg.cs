// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace Lightning
{
    [Serializable]
    public class Arg<A>
    {
        public A? a;
        public Arg()
        {
        }

        public Arg(A? a)
            : base()
        {
            this.a = a;
        }

    }

    [Serializable]
    public class Arg<A, B> : Arg<A>
    {
        public B? b;
        public Arg()
        {
        }

        public Arg(A? a, B? b)
            : base()
        {
            this.a = a;
            this.b = b;
        }

    }

    [Serializable]
    public class Arg<A, B, C> : Arg<A, B>
    {
        public C? c;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D> : Arg<A, B, C>
    {
        public D? d;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E> : Arg<A, B, C, D>
    {
        public E? e;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F> : Arg<A, B, C, D, E>
    {
        public F? f;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G> : Arg<A, B, C, D, E, F>
    {
        public G? g;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H> : Arg<A, B, C, D, E, F, G>
    {
        public H? h;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I> : Arg<A, B, C, D, E, F, G, H>
    {
        public I? i;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J> : Arg<A, B, C, D, E, F, G, H, I>
    {
        public J? j;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K> : Arg<A, B, C, D, E, F, G, H, I, J>
    {
        public K? k;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L> : Arg<A, B, C, D, E, F, G, H, I, J, K>
    {
        public L? l;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M> : Arg<A, B, C, D, E, F, G, H, I, J, K, L>
    {
        public M? m;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M>
    {
        public N? n;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N>
    {
        public O? o;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O>
    {
        public P? p;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P>
    {
        public Q? q;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q>
    {
        public R? r;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R>
    {
        public S? s;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r, S? s)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
            this.s = s;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S>
    {
        public T? t;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r, S? s, T? t)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
            this.s = s;
            this.t = t;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T>
    {
        public U? u;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r, S? s, T? t, U? u)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
            this.s = s;
            this.t = t;
            this.u = u;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U>
    {
        public V? v;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r, S? s, T? t, U? u, V? v)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
            this.s = s;
            this.t = t;
            this.u = u;
            this.v = v;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V>
    {
        public W? w;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r, S? s, T? t, U? u, V? v, W? w)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
            this.s = s;
            this.t = t;
            this.u = u;
            this.v = v;
            this.w = w;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W>
    {
        public X? x;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r, S? s, T? t, U? u, V? v, W? w, X? x)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
            this.s = s;
            this.t = t;
            this.u = u;
            this.v = v;
            this.w = w;
            this.x = x;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X>
    {
        public Y? y;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r, S? s, T? t, U? u, V? v, W? w, X? x, Y? y)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
            this.s = s;
            this.t = t;
            this.u = u;
            this.v = v;
            this.w = w;
            this.x = x;
            this.y = y;
        }

    }

    [Serializable]
    public class Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z> : Arg<A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y>
    {
        public Z? z;
        public Arg()
        {
        }

        public Arg(A? a, B? b, C? c, D? d, E? e, F? f, G? g, H? h, I? i, J? j, K? k, L? l, M? m, N? n, O? o, P? p, Q? q, R? r, S? s, T? t, U? u, V? v, W? w, X? x, Y? y, Z? z)
            : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
            this.e = e;
            this.f = f;
            this.g = g;
            this.h = h;
            this.i = i;
            this.j = j;
            this.k = k;
            this.l = l;
            this.m = m;
            this.n = n;
            this.o = o;
            this.p = p;
            this.q = q;
            this.r = r;
            this.s = s;
            this.t = t;
            this.u = u;
            this.v = v;
            this.w = w;
            this.x = x;
            this.y = y;
            this.z = z;
        }

    }

}
