// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections;
using System.Collections.Generic;

namespace NewLib
{
    public class InheritableList<T>: IList<T>
    {
        private List<T> backing = new List<T>();
        
        public virtual IEnumerator<T> GetEnumerator()
        {
            return backing.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public virtual void Add(T item)
        {
            backing.Add(item);
        }

        public virtual void Clear()
        {
            backing.Clear();
        }

        public virtual bool Contains(T item)
        {
            return backing.Contains(item);
        }

        public virtual void CopyTo(T[] array, int arrayIndex)
        {
            backing.CopyTo(array, arrayIndex);
        }

        public virtual bool Remove(T item)
        {
            return backing.Remove(item);
        }

        public virtual int Count
        {
            get { return backing.Count; }
            
        }

        public virtual bool IsReadOnly
        {
            get
            {
                return false;                
            }

        }
        public virtual int IndexOf(T item)
        {
            return backing.IndexOf(item);
        }

        public virtual void Insert(int index, T item)
        {
            backing.Insert(index, item);
        }

        public virtual void RemoveAt(int index)
        {
            backing.RemoveAt(index);
        }

        public virtual T this[int index]
        {
            get { return backing[index]; }
            set { backing[index] = value; }
        }
    }
}