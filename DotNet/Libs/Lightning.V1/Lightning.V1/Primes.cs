// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    public class GrowArray<T>
    {
        public T[] Storage = new T[1024];
        public int Count=0;
        public GrowArray<T>? Next;
        public bool AutoGrow;

        public void Increase(int Size)
        {
            if (Size <= 1024) { if (Size >= Count) Count = Size; }
            else
            {
                if (Next == null)
                {
                    Next = new GrowArray<T>(AutoGrow);
                }

                Next.Increase(Size - 1024);
            }
        }

        public GrowArray(bool AutoGrow)
        {
            this.AutoGrow = AutoGrow;
        }

        public int Length
        {
            get
            {
                return Count + ((Next!=null) ? Next.Length : 0);
            }
        }

        public T this[int Index]
        {
            get
            {
                if (Index>=Length) throw new OverflowException();
                if (Index<1024) return Storage[Index];
                return Next![Index-1024];
            }

            set
            {
                if (Index >= Length)
                {
                    if (!AutoGrow) throw new OverflowException();
                    Increase(Index+1);
                }
                if (Index<1024) Storage[Index] = value;
                else Next![Index-1024] = value;
            }
        }
    }

    public class Primes
    {
        uint Position = 3;
        GrowArray<uint> Storage = new GrowArray<uint>(true);

        public static Primes Index = new Primes();

        public void FindNextPrime()
        {
            uint Top = ((uint) Math.Sqrt(Position))+1;
            bool Found;
            do
            {
                Found = true;
                for (int i=1; i<Storage.Length; i++)
                {
                    
                    if (Storage[i] > Top) break;
                    if (Position % Storage[i] == 0) { Found = false; break; }
                }

                if (Found) Storage[Storage.Length] = Position;
                
                Position++;
            } while (Found == false);
        }

        public Primes()
        {
            Storage[0] = 1;
            Storage[1] = 2;
        }

        public uint this[int Index]
        {
            get
            {
                while (Index >= Storage.Length)
                {
                    FindNextPrime();
                }

                return Storage[Index];


            }
        }
    }
}
