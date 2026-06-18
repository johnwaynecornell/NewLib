// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    public class OperationInProgressEception : Exception
    {
        public OperationInProgressEception(String Message)
            : base(Message)
        {
        }
    }

    public class VersaList : System.Collections.IList
    {
        public System.Threading.Mutex mutex = new System.Threading.Mutex();

        private System.Collections.Generic.List<Object> Storage = new List<object>();
        private volatile bool OperationInProgress = false;

        protected bool _EnumerationInProgress = false;

        public bool EnumerationInProgress
        {
            get
            {
                return _EnumerationInProgress;
            }
        }

        public delegate void ListChange(VersaList versaList, int Index, Object Value, int Disposition);

        public ListChange? ItemAdded;
        public ListChange? ItemRemoved;
        public ListChange? ItemModified;

        public virtual void AddItem(int Index, Object? Value)
        {
            mutex.WaitOne();
            System.Diagnostics.Debug.Print(
                String.Format("VersaList({0})  Add[{1}]={2}", this.GetHashCode(), Index,Value));

            if (OperationInProgress) throw new OperationInProgressEception(String.Format("VersaList({0}) --- A Callback can not modify list (Add)", this.GetHashCode()));
            OperationInProgress = true;

            Storage.Insert(Index, Value!);
            if (ItemAdded != null) ItemAdded(this, Index, Value!, 1);

            OperationInProgress = false;

            mutex.WaitOne();
            System.Diagnostics.Debug.Print(
                String.Format("VersaList({0}) ~Add[{1}]={2}", this.GetHashCode(), Index, Value));

            mutex.ReleaseMutex();
        }

        public virtual void RemoveItem(int Index, Object? Value)
        {
            mutex.WaitOne();
            if (OperationInProgress) throw new OperationInProgressEception(String.Format("VersaList({0}) --- A Callback can not modify list (Remove)", this.GetHashCode()));
            OperationInProgress = true;

            mutex.WaitOne();
            System.Diagnostics.Debug.Print(
                String.Format("VersaList({0})  Rem[{1}]={2}", this.GetHashCode(), Index, Value));

            //Storage.Insert(Index, Value);
            if (ItemRemoved != null) ItemRemoved(this, Index, Value!, -1);
            Storage.RemoveAt(Index);

            OperationInProgress = false;

            System.Diagnostics.Debug.Print(
                String.Format("VersaList({0}) ~Rem[{1}]={2}", this.GetHashCode(), Index, Value));

            mutex.ReleaseMutex();
        }

        public virtual void ModifyItem(int Index, Object? Value)
        {
            mutex.WaitOne();
            if (OperationInProgress) throw new OperationInProgressEception(String.Format("VersaList({0}) --- A Callback can not modify list (Modify)", this.GetHashCode()));
            OperationInProgress = true;

            System.Diagnostics.Debug.Print(
                String.Format("VersaList({0})  Mod[{1}]={2}", this.GetHashCode(), Index, Value));

            Storage[Index] = Value!;
            if (ItemModified != null) ItemModified(this, Index, Value!, 0);

            System.Diagnostics.Debug.Print(
                String.Format("VersaList({0}) ~Mod[{1}]={2}", this.GetHashCode(), Index, Value));

            mutex.ReleaseMutex();
        }

        #region IList Members
        public virtual int Add(object? value)
        {
            AddItem(Count, value!);
            return Count;
        }

        public virtual void Clear()
        {
            while (Count > 0) RemoveItem(Count - 1, this[Count - 1]);
        }
        public virtual bool Contains(object? value)
        {
            return Storage.Contains(value!);
        }
        public virtual int IndexOf(object? value)
        {
            return Storage.IndexOf(value!);
        }
        public virtual void Insert(int index, object? value)
        {
            AddItem(index, value);
        }
        public virtual bool IsFixedSize
        {
            get { return false; }
        }
        public virtual bool IsReadOnly
        {
            get { return false; }
        }
        public virtual void Remove(object? value)
        {
            RemoveItem(this.IndexOf(value), value);
        }
        public virtual void RemoveAt(int index)
        {
            RemoveItem(index, this[index]);
        }
        public virtual object? this[int index]
        {
            get
            {
                return Storage[index];
            }
            set
            {
                ModifyItem(index, this[index]);
            }
        }
        #endregion

        #region ICollection Members
        public virtual void CopyTo(Array array, int index)
        {
            foreach (Object o in this) array.SetValue(this[index], index++);
        }
        public virtual int Count
        {
            get { return Storage.Count; }
        }
        public virtual bool IsSynchronized
        {
            get { return true; }
        }
        public virtual object SyncRoot
        {
            get { return this; }
        }
        #endregion

        #region IEnumerable Members
        public virtual System.Collections.IEnumerator GetEnumerator()
        {
            this.mutex.WaitOne();
            this.OperationInProgress = true;
            foreach (Object o in Storage) yield return o;
            this.OperationInProgress = false;
            this.mutex.ReleaseMutex();
        }
        #endregion
    }

    public class VersaList<T> : VersaList, IList<T>
    {
        #region IList<T> Members

        public int IndexOf(T item)
        {
            return base.IndexOf(item);
        }

        public void Insert(int index, T item)
        {
            base.Insert(index, item);
        }


        public new T this[int index]
        {
            get
            {
                return (T)base[index]!;
            }
            set
            {
                base[index] = value;
            }
        }

        #endregion

        #region ICollection<T> Members

        public void Add(T item)
        {
            base.Add(item);
        }

        public bool Contains(T item)
        {
            return base.Contains(item);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            base.CopyTo(array, arrayIndex);
        }

        public bool Remove(T item)
        {
            if (Contains(item) == false) return false;
            base.Remove(item);
            return true;
        }

        #endregion

        #region IEnumerable<T> Members

        public new IEnumerator<T> GetEnumerator()
        {
            foreach (Object? o in (this as VersaList)) yield return (T)o!;
        }

        #endregion
    }

    public class AutoDict : System.Collections.IDictionary
    {
        public delegate Object ElementCreation(AutoDict ThisDict, Object Key);
        public Delegate? CreateNewElement;

        protected VersaList _Keys = null!;
        protected VersaList _Values = null!;

        protected System.Threading.Mutex mutex = null!;

        private bool IsChanging = false;

        public AutoDict()
        {
            Init();
        }

        public AutoDict(ElementCreation createNewElement)
            : this()
        {
            this.CreateNewElement = createNewElement;
        }

        protected virtual void Init()
        {
            _Keys = new VersaList();
            _Values = new VersaList();

            _Keys.ItemAdded += new VersaList.ListChange(VersaListChange);
            _Keys.ItemRemoved += new VersaList.ListChange(VersaListChange);

            _Values.ItemAdded += new VersaList.ListChange(VersaListChange);
            _Values.ItemRemoved += new VersaList.ListChange(VersaListChange);

            _Keys.mutex = _Values.mutex = mutex = new System.Threading.Mutex();
        }

        public void VersaListChange(VersaList list, int Index, Object o, int Disposition)
        {
            if (Disposition == -1)
            {
                System.Diagnostics.Debug.Print(
                    String.Format("{0} item ({1}={2}) removed\n",
                    list.GetHashCode(), Index, o));
                mutex.WaitOne();
                if (IsChanging) return;
                IsChanging = true;

                VersaList? Other = null;
                if (list == _Keys) Other = _Values;
                if (list == _Values) Other = _Keys;

                System.Diagnostics.Debug.Assert(Other != null);

                if (Disposition == -1) Other!.RemoveAt(Index);
                mutex.ReleaseMutex();
            }
        }

        #region IDictionary Members

        public void Add(object key, object? value)
        {
            mutex.WaitOne();
            _Keys.Add(key); _Values.Add(value);
            mutex.ReleaseMutex();
        }

        public void Clear()
        {
            mutex.WaitOne();
            while (_Keys.Count > 0) _Keys.RemoveAt(_Keys.Count - 1);
            mutex.ReleaseMutex();
        }

        public bool Contains(object? key)
        {
            return _Keys.Contains(key!);
        }

        public class BasicEnumerator : System.Collections.IDictionaryEnumerator
        {
            int Index = 0;

            public AutoDict dict;

            public BasicEnumerator(AutoDict dict)
            {
                this.dict = dict;
            }

            #region IDictionaryEnumerator Members

            public System.Collections.DictionaryEntry Entry
            {
                get
                {
                    System.Collections.DictionaryEntry entry = new System.Collections.DictionaryEntry(dict._Keys[Index]!, dict._Values[Index]);
                    return entry;
                }
            }

            public object Key
            {
                get { return dict._Keys[Index]!; }
            }

            public object? Value
            {
                get { return dict._Values[Index]; }
            }

            #endregion

            #region IEnumerator Members

            public object Current
            {
                get { return Index; }
            }

            public bool MoveNext()
            {
                return (Index++ < dict._Keys.Count);
            }

            public void Reset()
            {
                Index = 0;
            }

            #endregion
        }

        public System.Collections.IDictionaryEnumerator GetEnumerator()
        {
            System.Diagnostics.Debug.Assert(_Keys.Count == _Values.Count);
            return new BasicEnumerator(this);
        }

        public bool IsFixedSize
        {
            get { return false; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public System.Collections.ICollection Keys
        {
            get { return _Keys; }
        }

        public void Remove(object key)
        {
            _Keys.Remove(key);
        }

        public System.Collections.ICollection Values
        {
            get { return _Values; }
        }

        public virtual object? this[object key]
        {
            get
            {
                if (_Keys.Contains(key) == false) Add(key,CreateNewElement?.DynamicInvoke(new Object[] { this, key }));
                return _Values[_Keys.IndexOf(key)];
            }
            set
            {
                if (_Keys.Contains(key) == false) Add(key, value);
                _Values[_Keys.IndexOf(key)] = value;
            }
        }

        #endregion

        #region ICollection Members

        public void CopyTo(Array array, int index)
        {
            foreach (KeyValuePair<Object, Object> kv in this) array.SetValue(kv, index++);
        }

        public int Count
        {
            get { return _Keys.Count; }
        }

        public bool IsSynchronized
        {
            get { return true; }
        }

        public object SyncRoot
        {
            get { return this; }
        }

        #endregion

        #region IEnumerable Members

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();

        }

        #endregion
    }

    public class AutoDict<TKey, TValue> : AutoDict, IDictionary<TKey, TValue>
    {
        public new delegate TValue ElementCreation(AutoDict<TKey, TValue> ThisDict, TKey Key);

        #region IDictionary<TKey,TValue> Members

        protected override void Init()
        {
            _Keys = new VersaList<TKey>();
            _Values = new VersaList<TValue>();

            _Keys.ItemAdded += new VersaList.ListChange(VersaListChange);
            _Keys.ItemRemoved += new VersaList.ListChange(VersaListChange);

            _Values.ItemAdded += new VersaList.ListChange(VersaListChange);
            _Values.ItemRemoved += new VersaList.ListChange(VersaListChange);

            _Keys.mutex = _Values.mutex = mutex = new System.Threading.Mutex();

        }

        public AutoDict(ElementCreation elementCreation)
        {
            CreateNewElement = elementCreation;
        }

        void IDictionary<TKey, TValue>.Add(TKey key, TValue value)
        {
            base.Add(key!, value);
        }

        bool IDictionary<TKey, TValue>.ContainsKey(TKey key)
        {
            return base.Contains(key!);
        }

        ICollection<TKey> IDictionary<TKey, TValue>.Keys
        {
            get { return (ICollection<TKey>)_Keys; }
        }

        bool IDictionary<TKey, TValue>.Remove(TKey key)
        {
            if (_Keys.Contains(key!) == false) return false;
            base.Remove(key!);
            return true;
        }

        bool IDictionary<TKey, TValue>.TryGetValue(TKey key, out TValue value)
        {
            value = default(TValue)!;
            if (_Keys.Contains(key!) == false) return false;
            value = this[key];
            return true;
        }

        ICollection<TValue> IDictionary<TKey, TValue>.Values
        {
            get
            {
                return (ICollection<TValue>)_Values;
            }
        }

        public virtual TValue this[TKey key]
        {
            get
            {
                return (TValue)base[key!]!;
            }
            set
            {
                base[key!] = value;
            }
        }

        #endregion

        #region ICollection<KeyValuePair<TKey,TValue>> Members

        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
        {
            this[item.Key] = item.Value;

        }

        void ICollection<KeyValuePair<TKey, TValue>>.Clear()
        {
            while (Count > 0) _Keys.RemoveAt(Count - 1);
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
        {
            if (Contains(item.Key) == false) return false;

            return Object.Equals(this[item.Key], item.Value);
        }

        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            foreach (KeyValuePair<TKey, TValue> v in this) array[arrayIndex++] = v;
        }

        int ICollection<KeyValuePair<TKey, TValue>>.Count
        {
            get { return _Keys.Count; }
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly
        {
            get { return false; }
        }

        bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
        {
            mutex.WaitOne();
            if (_Keys.Contains(item.Key) == false) return false;
            if (Object.Equals(_Values[_Keys.IndexOf(item.Key)], item.Value) == false) return false;

            _Keys.RemoveAt(_Keys.IndexOf(item.Key));
            mutex.ReleaseMutex();
            return true;

        }

        #endregion

        #region IEnumerable<KeyValuePair<TKey,TValue>> Members

        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            for (int i = 0; i < _Keys.Count; i++)
            {
                yield return new KeyValuePair<TKey, TValue>((TKey)_Keys[i]!, (TValue)_Values[i]!);
            }
        }

        #endregion

        #region IEnumerable Members

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            foreach (KeyValuePair<TKey, TValue> v in this) yield return v;
        }

        #endregion

    }

    public class Tree<Key, Value> : AutoDict<Key, Tree<Key, Value>>
    {
        public Value? value;

        public Tree() : base(new AutoDict<Key,Tree<Key,Value>>.ElementCreation(newNode))
        {

        }

        public static Tree<Key, Value> newNode(AutoDict<Key, Tree<Key, Value>> Parent, Key For)
        {
            return new Tree<Key, Value>();
        }

    }

}
