// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;

namespace Lightning
{
    public class CircularBuffer<Type> : IList<Type> where Type : IComparable
    {
        private Type[] Memory;

        int _Position = 0;
        int _Length = 0;

        public virtual int Position
        {
            get
            {
                return _Position;
            }

            set
            {
                //if (value < 0 || value >= Length) throw new OverflowException("Position set out of bounds");
                int P = value;

                while (P < 0) P += Length << 8;
                P %= Length;

                _Position = P;
            }
        }

        public virtual Type this[int Index]
        {
            get
            {
                int RealIndex = (Index + Position);
                
                while (RealIndex < 0) RealIndex += Length << 8;
                RealIndex %= Length;

                
                return Memory[RealIndex];
            }

            set
            {
                int RealIndex = (Index + Position);
                
                while (RealIndex < 0) RealIndex += Length << 8;
                RealIndex %= Length;
                
                Memory[RealIndex] = value;
            }
        }

        public int GrowSize = 8192;

        public CircularBuffer(int Size, int GrowSize)
        {
            this.GrowSize = GrowSize;

            Memory = new Type[Size - (Size % GrowSize) + GrowSize];
            Bounds = Size;            
        }

        public CircularBuffer(int Size)
        {
            Memory = new Type[Size - (Size % GrowSize) + GrowSize];
            Bounds = Size;            
        }

        public virtual int Length
        {
            get
            {
                return _Length;
            }

            set
            {
                if (value > Memory.Length)
                {
                    Type[] NewMemory = new Type[value - (value % GrowSize) + GrowSize];

                    for (int i = 0; i < Length; i++)
                    {
                        NewMemory[i] = this[i];
                    }
                }

                _Length = value;
            }
        }

        #region ICollection<Type> Members

        public virtual void Add(Type item)
        {
            if (Length < Bounds)
            {
                Length++;                
            }
            else
            {
                Position++;
            }

            this[Length - 1] = item;
        }

        public virtual void Clear()
        {
            _Length = 0;
        }        

        public virtual bool Contains(Type item)
        {
            if (IndexOf(item) != -1) return true;
            return false;
        }

        public virtual void CopyTo(Type[] array, int arrayIndex)
        {
            for (int i = 0; i < Length; i++) array[i] = this[i];

            throw new NotImplementedException();
        }

        public virtual int Count
        {
            get { return Length; }
        }

        public virtual bool IsReadOnly
        {
            get { return false; }
        }

        public virtual bool Remove(Type item)
        {
            int I = IndexOf(item);
            if (I == -1) return false;

            RemoveAt(I);
            return true;
        }

        #endregion

        #region IEnumerable<Type> Members

        public virtual IEnumerator<Type> GetEnumerator()
        {
            for (int i = 0; i < Length; i++)
            {
                yield return this[i];
            }
        }

        #endregion

        #region IEnumerable Members

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        #endregion

        #region IList<Type> Members

        public virtual int IndexOf(Type item)
        {
            for (int i = 0; i < Length; i++)
            {                
                if (Object.Equals(this[i], item)) return i;
            }
            return -1;            
        }

        private int _Bounds;

        public virtual int Bounds
        {
            get
            {
                return _Bounds;
            }

            set
            {
                _Bounds = value;
            }
        }

        public virtual void Insert(int index, Type item)
        {
            if (Length < Bounds)
            {
                this[Length] = item;
                Length++;
            }
            else
            {
                Position++;
                this[Position] = item;
            }
        }

        public virtual void RemoveAt(int index)
        {
            int I = index;
            Type[] NewMemory = new Type[Length - 1];
            for (int i = 0; i < Length; i++)
            {
                int Pos = i;
                if (i == I) Pos = -1; else if (i > I) Pos = i - 1;

                if (Pos != -1)
                {
                    NewMemory[Pos] = this[i];
                }
            }

            Memory = NewMemory;

            if (Position > Length) Position--;

            Length--;
        }

        #endregion
    }
}