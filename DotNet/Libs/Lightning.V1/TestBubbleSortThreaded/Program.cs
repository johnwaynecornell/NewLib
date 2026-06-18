// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Lightning;
using Timer = Lightning.Timer;

namespace TestBubleSort_Threaded
{
    internal class Program
    {
        public static List<int> testSet()
        {
            List<int> src = new List<int>();

            Random rand = new Random(0);
            int l = rand.Next(1000000);
            
            for (int i = 0; i < l; i++)
            {
                src.Add(i);
            }
            
            for (int i = 0; i < src.Count >> 1; i++)
            {
                int a;
                int b;

                a = rand.Next(src.Count);
                
                do
                {
                    b = rand.Next(src.Count);
                } while (b == a);

                int tmp = src[a];
                src[a] = src[b];
                src[b] = tmp;
            }

            return src;
        }

        public static List<int> testSet2()
        {
            List<int> src = new List<int>();

            Random rand = new Random(0);
            int l = 100;
            
            for (int i = 0; i < l; i++)
            {
                src.Add(i);
            }
            
            for (int i = 0; i < src.Count >> 1; i++)
            {
                int a;
                int b;

                a = rand.Next(src.Count);
                
                do
                {
                    b = rand.Next(src.Count);
                } while (b == a);

                int tmp = src[a];
                src[a] = src[b];
                src[b] = tmp;
            }

            return src;
        }

        
        struct E<T>
        {
            //public int[] arr;
            public T[] _A;
            public T[] _B;
            //public T[][] arrs;
            
            public int offset;
            public int bound;
            /*
            public T this[int index]
            {
                get
                {
                    return arrs[arr[index]][index];
                }

                set
                {
                    arr[index] = (arr[index] + 1) % 2;
                    arrs[arr[index]][index] = value;
                }
            }*/
        }

        public static bool checkArray<T>(T[] A, int[] L, int o, int cap, Comparison<T> comparison)
        {
            bool rc = false;
            
            while (o<cap)
            {
                T m = A[o];

                int l = o+L[o];

                int invalid = -1;
                    
                Console.Write(" "+o+"-->"+l);
                    
                for (int i = o+1; i < l; i++)
                {
                    if (comparison(A[i], m) < 0)
                    {
                        invalid = i;
                        rc = true;
                        break;
                    }
                    m = A[i];
                }
                    
                if (invalid != -1) Console.Write("*"+invalid+"*");
                o = l;
            }
            Console.WriteLine();

            return rc;
        }
       /*
        *  public static List<T> BubbleSort<T>(IEnumerable<T> Inp, Comparison<T> comparison)
        {
            T[] C = Inp.ToArray();
            T[] B = new T[C.Length];
            T[] A = new T[C.Length];
            
            int[] L = new int[C.Length];

            int Cores = (_Threading.Batch.batch == null) ? 1 : _Threading.Batch.batch.Cores;
            
            E<T>[] dta = new E<T>[Cores];

            bool[] arr = new bool[C.Length];
            
            for (int i = 0; i < Cores; i++)
            {
                dta[i]._A = C;
                dta[i]._B = B;
                dta[i].offset = 0;
                dta[i].bound = 0;
            }
            
            int sz = L.Length / Cores;
            if (L.Length % Cores != 0) sz++;

            bool needinit = true;

            int gen = 0;
            
            _Threading.Batch.BatchDelegate bd = (start, end, entry, param) =>
            {
                int g = gen;
                
                T[] _A = dta[entry.index]._A;
                T[] _B = dta[entry.index]._B;
                
                int cap = 0;

                bool first = false;
                
                int oo = 0;
                //if (needinit)
                {
                    oo = entry.index * sz;
                    cap = oo + sz;
                    if (cap > _A.Length) cap = _A.Length;

                    first = true;

                    if (oo >= L.Length)
                    {
                        dta[entry.index].offset = -1;
                        return null;
                    }
                }

                if (needinit) for (int i = oo; i < cap; i++) L[i] = 1;
                
                //System.Console.WriteLine("oo = "+oo+" index = "+entry.index);

                
                //if (cap > L.Length) cap = L.Length;

                //int gen = 0;
                
                //while (true)
                {
                    do
                    {
                        int o1;
                        int o2;

                        int o3;

                        o1 = oo;
                        o3 = oo;

                        while (o3 < cap)
                        {
                            int L1 = L[o1];
                            o2 = o1 + L1;

                            int L2 = (o2 >= cap) ? 0 : L[o2];

                            L[o1] = L1 + L2;

                            for (int P = 0; (L1 + L2) > 0; P++)
                            {
                                if (L2 == 0)
                                {
                                    _B[o3] = _A[o1];
                                    o1++;
                                    L1--;
                                }
                                else if (L1 == 0)
                                {
                                    _B[o3] = _A[o2];
                                    o2++;
                                    L2--;
                                }
                                else
                                {
                                    int cond = comparison(_A[o1], _A[o2]);
                                    if (cond <= 0)
                                    {
                                        _B[o3] = _A[o1];
                                        //B[o3++] = A[o2];
                                        o1++;
                                        L1--;
                                    }
                                    else
                                    {
                                        _B[o3] = _A[o2];
                                        //B[o3++] = A[o1];
                                        o2++;
                                        L2--;
                                    }

                                    //o1++;
                                    //o2++;
                                }

                                o3++;
                            }

                            o1 = o3;
                        }

                        T[] tmp = _A;
                        _A = _B;
                        _B = tmp;

                        dta[entry.index]._A = _A;
                        dta[entry.index]._B = _B;
                        
//                        checkArray(_A, L, oo, cap, comparison);
                    } while ((oo + L[oo]) < cap);
                }
                
                //dta[entry.index].offset = oo;
                //dta[entry.index].bound = cap;

                return null;
            };

            while (L[0] != L.Length)
            {
                _Threading.Batch.DistributeOnThreads(bd, null);

                sz = L[0];
                if (sz < L.Length) sz = sz << 1;

                gen++;
                needinit = false;

                //A = dta[0]._A;

                //checkArray(A, L, 0, A.Length, comparison);

                for (int i = 0; i < dta.Length; i++)
                {
                    int o = dta[i].offset;
                    if (o != -1)
                        for (int x = o; x < dta[i].bound; x++)
                            A[x] = dta[i]._A[x];
                }

                if (L[0] != L.Length)
                {
                    C = (T[]) A.Clone();
                    for (int i = 0; i < Cores; i++)
                    {
                        dta[i]._A = C;
                        dta[i]._B = B;
                        dta[i].offset = 0;
                        dta[i].bound = 0;
                    }
                }
            }

            return new List<T>(A);

        }
       
        */
        public static IList<T> BubbleSort<T>(IList<T> Inp, Comparison<T> comparison)
        {
            T[] C = Inp.ToArray();
            T[] B = new T[C.Length];
            T[] A = C;//new T[C.Length];
            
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
            
            /*
            T[][] scratch = new T[Cores][];

            for (int i = 0; i < Cores; i++)
            {
                scratch[i] = new T[L.Length];
            }*/

            T[] scratch = new T[L.Length];
            
            _Threading.Batch.BatchDelegate bd = (start, end, entry, param) =>
            {
                //int g = gen;
                
                int cap = 0;

                bool first = false;
                
                int oo = 0;
                
                {
                    oo = entry.index * sz;
                    cap = oo + sz;
                    if (cap > L.Length) cap = L.Length;

                    first = true;

                    if (oo >= L.Length)
                    {
                        return null;
                    }
                }

                if (needinit) for (int i = oo; i < cap; i++) L[i] = 1;
                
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
                            scratch/*[entry.index]*/[x] = A[x];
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
                                    v = scratch/*[entry.index]*/[o1];
                                    o1++;
                                    L1--;
                                }
                                else if (L1 == 0)
                                {
                                    //v = arrs[arr[o2]][o2];
                                    v = scratch/*[entry.index]*/[o2];
                                    o2++;
                                    L2--;
                                }
                                else
                                {
                                    T v1, v2;
                                    
                                    v1 = scratch/*[entry.index]*/[o1];
                                    v2 = scratch/*[entry.index]*/[o2];

                                    //v1 = arrs[arr[o1]][o1];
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
                return null;
            };

            while (L[0] != L.Length)
            {
                _Threading.Batch.DistributeOnThreads(bd, null);

                sz = L[0];
                if (sz < L.Length) sz = sz << 1;

                //gen++;
                needinit = false;

            }

            /*
            for (int i = 0; i < A.Length; i++)
            {
                Inp[i] = A[i];//arrs[arr[i]][i];
            }*/

            return A;

        }
        
        public static void Main(string[] args)
        {
            
            List<String> Test = new List<string>
            {
                "AE", "AB","AC","AD"
            };

            BubbleSort(Test, (s, s1) => { return String.Compare(s, s1); });
            
            
            Timer timer = new Timer();
            Timer timer2 = new Timer();
            
            _Threading.Batch.batch = new _Threading.Batch(3);
            //_Threading.Batch.batch.SERIAL_OVERIDE = true;
            
            //foreach (List<int> src in set)
            {
                List<int> src = testSet2();
                List<int> targ;

                targ = new List<int>(src);

                BubbleSort<int>(targ, (A, B) =>
                {
                    if (A < B) return -1;
                    if (A > B) return 1;
                    return 0;
                });

            }

            _Threading.Batch.batch.Exit();

            List<List<int>> set = new List<List<int>>();
            List<List<int>> validation_set = new List<List<int>>();

            for (int i = 0; i < 100; i++)
            {
                set.Add(testSet());
            }

            foreach (List<int> src in set)
            {
                List<int> targ; 
                targ = new List<int>(src);
                timer.Start();

                targ.Sort((A, B) =>
                {
                    if (A < B) return -1;
                    if (A > B) return 1;
                    return 0;
                });
                
                validation_set.Add(targ);
                timer.Stop();
                
            }

            Console.WriteLine("Mono, "+timer.Format);

            for (int Cores = 1; Cores <= 10; Cores+=1)
            {
                //if (Cores % 3 != 0)
                {
                    if (Cores == 1) _Threading.Batch.batch = null;
                    else _Threading.Batch.batch = new _Threading.Batch(Cores);

                    timer2 = new Timer();

                    int V = 0;
                    
                    foreach (List<int> src in set)
                    {
                        List<int> targ;
                        int[] _targ;
                        
                        targ = new List<int>(src);
                        timer2.Start();

                        _targ = (int[]) BubbleSort<int>(targ, (A, B) =>
                        {
                            if (A < B) return -1;
                            if (A > B) return 1;
                            return 0;
                        });
                        
                        timer2.Stop();

                        for (int i = 0; i < src.Count; i++)
                        {
                            if (_targ[i] != validation_set[V][i]) Debugger.Break();
                        }

                        V++;
                    }

                    
                    
                    
                    if (Cores != 1)
                    {
                        _Threading.Batch.batch.Exit();
                        _Threading.Batch.batch = null;
                    }

                    Console.WriteLine("HomeBrew(" + Cores + "), " + timer2.Format);
                }
            }

        }
    }
}