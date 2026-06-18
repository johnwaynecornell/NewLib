// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lightning
{
    public partial class _Threading
    {
        public partial class Batch
        {
            public static IList<T> BubbleSort<T>(IList<T> Inp, Comparison<T> comparison)
            {
                T[] C = Inp.ToArray();
                T[] B = new T[C.Length];
                T[] A = C; //new T[C.Length];

                int[] L = new int[C.Length];

                int Cores = (_Threading.Batch.batch == null) ? 1 : _Threading.Batch.batch.Cores;

                int[] arr = new int[C.Length];
                T[][] arrs = new T[2][];
                arrs[0] = C;
                arrs[1] = B;

                int sz = L.Length / Cores;
                if (L.Length % Cores != 0) sz++;

                bool needinit = true;

                //int gen = 0;

                T[][] scratch = new T[Cores][];

                for (int i = 0; i < Cores; i++)
                {
                    scratch[i] = new T[L.Length];
                }

                _Threading.Batch.BatchDelegate bd = (start, end, entry, param) =>
                {
                    int cap = 0;

                    int oo = 0;

                    {
                        oo = entry.index * sz;
                        cap = oo + sz;
                        if (cap > L.Length) cap = L.Length;

                        if (oo >= L.Length)
                        {
                            return null!;
                        }
                    }

                    if (needinit)
                        for (int i = oo; i < cap; i++)
                            L[i] = 1;

                    {
                        do
                        {
                            int o1;
                            int o2;

                            int o3;

                            o1 = oo;
                            o3 = oo;

                            for (int q = o1; q < cap; q++)
                            {
                                int x = q;
                                scratch[entry.index][x] = A[x];
                            }

                            while (o3 < cap)
                            {
                                int L1 = L[o1];
                                o2 = o1 + L1;

                                int L2 = (o2 >= cap) ? 0 : L[o2];

                                L[o1] = L1 + L2;

                                for (int P = 0; (L1 + L2) > 0; P++)
                                {
                                    T v;

                                    if (L2 == 0)
                                    {
                                        //v = arrs[arr[o1]][o1];
                                        v = scratch[entry.index][o1];
                                        o1++;
                                        L1--;
                                    }
                                    else if (L1 == 0)
                                    {
                                        //v = arrs[arr[o2]][o2];
                                        v = scratch[entry.index][o2];
                                        o2++;
                                        L2--;
                                    }
                                    else
                                    {
                                        T v1, v2;

                                        v1 = scratch[entry.index][o1];
                                        v2 = scratch[entry.index][o2];

                                        //v1 = use_old ? ov1 : arrs[arr[o1]][o1];
                                        //v2 = arrs[arr[o2]][o2];

                                        int cond = comparison(v1, v2);
                                        if (cond <= 0)
                                        {
                                            v = v1;
                                            o1++;
                                            L1--;
                                        }
                                        else
                                        {
                                            v = v2;
                                            o2++;
                                            L2--;
                                        }
                                    }

                                    //arr[o3] = (arr[o3] + 1) % 2;

                                    //arrs[arr[o3]][o3] = v;
                                    A[o3] = v;
                                    o3++;
                                }

                                o1 = o3;
                            }

                            //checkArray(_A, L, oo, cap, comparison);
                        } while ((oo + L[oo]) < cap);
                    }
                    return null!;
                };

                while (L[0] != L.Length)
                {
                    _Threading.Batch.DistributeOnThreads(bd, null!);

                    sz = L[0];
                    if (sz < L.Length) sz = sz << 1;

                    //gen++;
                    needinit = false;

                }

                for (int i = 0; i < A.Length; i++)
                {
                    Inp[i] = A[i]; //arrs[arr[i]][i];
                }

                return Inp;
            }
        }
    }
}