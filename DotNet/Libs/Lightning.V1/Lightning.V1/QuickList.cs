// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

namespace Lightning
{
    public class QuickList<T> : IList<T>
    {
        public class Node
        {
            public Node? Prev;
            public Node? Next;
            public T Value = default!;
            public object? tag;

            public override string ToString()
            {
                string h = (Prev == null ? "_" : "↑") + (Next == null ? "_" : "↓");
                return $"{{{Value} {h}}}";
            }

            public Node SeekForward(Func<Node, bool> pred)
            {
                for (var n = this; n!=null; n = n.Next)
                    if (pred(n))
                        return n;
                return null;
            }
            public Node SeekBackward(Func<Node, bool> pred)
            {
                for (var n = this; n!=null; n = n.Prev)
                    if (pred(n))
                        return n;
                return null;
            }
        }
        
        public Node SeekForward(Func<Node,bool> pred, Node from=null)
        {
            if (from == null) from = Head;
            if (from == null) return null;
            return from.SeekForward(pred);
        }
        
        public Node SeekBackward(Func<Node,bool> pred, Node from=null)
        {
            if (from == null) return null;
            return from.SeekBackward(pred);
        }


        public class Cursor
        {
            public enum Direction
            {
                unset,
                forward,
                backward
            }

            public Direction direction;

            public Cursor(QuickList<T> list, Node? startNode = null, Direction dir = Direction.unset)
            {
                List = list;
                CurrentNode = startNode;
                direction = dir;
            }
            
            //Here we have a clone constructor borrowing parameters from the cursor passed
            public Cursor(Cursor other)
            {
                List = other.List;
                CurrentNode = other.CurrentNode;
                direction = other.direction;
            }
            
            public override string ToString()
            {
                string h = (Backward == null ? "_" : "←") + (Forward == null ? "_" : "→");
                return $"{{{Value} {h}}}";
            }
            
            //A syntactic member function to invoke the clone constructor
            public Cursor Clone()
            {
                return new Cursor(this);
            }
            
            public void Home()
            {
                if (direction == Direction.unset)
                    throw new Exception("direction of Cursor must be set to move cursor");
                CurrentNode = direction == Direction.forward ? List.Head : List.Tail;
            }

            public QuickList<T> List { get; }
            public Node? CurrentNode { get; set; }
            
            public Node? Forward
            {
                get
                {
                    if (direction == Direction.unset)
                        throw new Exception("direction of Cursor must be set to move cursor");

                    if (CurrentNode == null) return null;
                    return (direction == Direction.forward) ? CurrentNode.Next : CurrentNode.Prev;
                }
            }

            public Node? Backward
            {
                get
                {
                    if (direction == Direction.unset)
                        throw new Exception("direction of Cursor must be set to move cursor");

                    if (CurrentNode == null) return null;
                    return (direction == Direction.forward) ? CurrentNode.Prev : CurrentNode.Next;
                }
            }

            public bool Advance()
            {
                if (!this) return false;
                CurrentNode = Forward;
                return this;
            }

            public bool Retreat()
            {
                if (!this) return false;
                CurrentNode = Backward;
                return this;
            }
            
            public bool AdvanceSeek(Func<Node, bool> pred)
            {
                while (Advance()) if (pred(CurrentNode)) return true;
                return false;
            }

            public bool RetreatSeek(Func<Node, bool> pred)
            {
                while (Retreat())
                    if (pred(CurrentNode))
                        return true;
                return false;
            }
            public static Cursor operator ++(Cursor cur)
            {
                cur.Advance();
                return cur;
            }

            public static Cursor operator --(Cursor cur)
            {
                cur.Retreat();
                return cur;
            }

            public T? Value
            {
                get
                {
                    if (CurrentNode == null) return default(T);
                    return CurrentNode.Value;
                }

                set
                {
                    if (CurrentNode == null) throw new Exception("Attempt to set value on null CurrentNode");
                    CurrentNode.Value = value!;
                }
            }

            public bool IsEnd => CurrentNode == null; // Check if the cursor has reached the end of the list
            public T Current => CurrentNode!.Value; // Get the current value of the node

            public void RemoveNode(QuickList<T>.Node node)
            {
                if (node == null) return;

                bool removingCurrent = ReferenceEquals(CurrentNode, node);

                if (removingCurrent)
                {
                    Pop();
                    return;
                }
                
                List.RemoveNode(node);
            }

            public T Pop()
            {
                // Removes the current node from the list, advances the cursor
                // in the current Direction, and returns the removed value.
                if (CurrentNode == null) throw new Exception("Attempt to Pop() on null CurrentNode");

                T value = CurrentNode.Value;
                List.RemoveNode(CurrentNode);
                Advance();
                return value;
            }

            /// <summary>
            /// Inserts a new node so that it becomes the next value returned by <see cref="Pop"/>
            /// in the current <see cref="direction"/>. The cursor moves to the newly inserted node.
            ///
            /// Semantics when <see cref="CurrentNode"/> is not null:
            /// - If <see cref="direction"/> is <c>forward</c>, the node is inserted immediately
            ///   before the current node in the underlying list.
            /// - If <see cref="direction"/> is <c>backward</c>, the node is inserted immediately
            ///   after the current node in the underlying list.
            ///
            /// If the cursor is at the end (<c>CurrentNode == null</c>):
            /// - If the list is empty, a new head node is created.
            /// - If direction == forward, the node is appended after the tail.
            /// - If direction == backward, the node is inserted before the head.
            /// </summary>
            public void Push(T value)
            {
                if (direction == Direction.unset)
                    throw new Exception("direction of Cursor must be set to push");

                QuickList<T>.Node newNode;

                // Case 1: cursor is not at the end; we have a CurrentNode
                if (CurrentNode != null)
                {
                    if (direction == Direction.forward)
                    {
                        // Insert immediately before the current node.
                        newNode = List.InsertBefore(CurrentNode, value);
                    }
                    else // direction == Direction.backward
                    {
                        // Insert immediately after the current node.
                        newNode = List.InsertAfter(CurrentNode, value);
                    }
                }
                else
                {
                    // Case 2: cursor is at the logical end (CurrentNode == null)
                    // Stitch the new node into the list in a way that matches
                    // the traversal direction and move the cursor to it.

                    if (List.Head == null)
                    {
                        // Empty list: create the first node.
                        newNode = List.AddHead(value);
                    }
                    else if (direction == Direction.forward)
                    {
                        // We ran off the end while going forward (past Tail):
                        // append after Tail.
                        newNode = List.InsertAfter(List.Tail, value);
                    }
                    else // direction == Direction.backward
                    {
                        // We ran off the start while going backward (before Head):
                        // insert before Head.
                        newNode = List.InsertBefore(List.Head, value);
                    }
                }

                CurrentNode = newNode; 
            }
            
            public Cursor PushSequential(T value, Cursor? run=null)
            {
                if (run == null) run = Clone();
                run.PushAndAdvance(value);
                return run;
            }
            
            public void PushAndAdvance(T value)
            {
                Push(value);
                Advance();
            }
            
            public void Delete()
            {
                QuickList<T>.Node? self = CurrentNode;
                CurrentNode = Backward;
                if (self != null) List.RemoveNode(self);

            }

            // Take the current value and move to the next node
            public T Take()
            {
                T value = CurrentNode!.Value;
                Advance();
                return value;
            }

            public static implicit operator bool(Cursor? c)
            {
                return c != null && c.CurrentNode != null;
            }

            // Check if there are at least a certain number of nodes remaining
            public bool AtLeast(int number)
            {
                if (number == 0) return true;

                Node? current = CurrentNode;
                while (current != null)
                {
                    if (--number == 0) return true;
                    current = current.Next;
                }

                return false;
            }
        }

        // Methods to create new cursors
        public Cursor NewCursor(Cursor.Direction direction = Cursor.Direction.forward)
        {
            return new Cursor(this, (direction == Cursor.Direction.backward) ? Tail : Head, direction);
        }

        public Cursor NewCursor(Node? startingNode, Cursor.Direction direction = Cursor.Direction.forward) =>
            new Cursor(this, startingNode, direction);

        // Head and Tail pointers for the list
        public Node? Head;
        public Node? Tail;
        public object? tag = null;

        // Constructor
        public QuickList()
        {
            CompareDelegate = A => Object.ReferenceEquals(A.a, A.b);
        }

        // Constructor with head node
        public QuickList(Node? Head)
        {
            CompareDelegate = A => Object.ReferenceEquals(A.a, A.b);
            this.Head = Head;
            if (Head != null)
            {
                Head.Prev = null;

                Node tail = Head;
                while (tail.Next != null) tail = tail.Next;
                Tail = tail;
            }
        }

        // Constructor with enumerable source
        public QuickList(IEnumerable<T> Source)
        {
            if (typeof(T).GetInterface("IComparable") != null)
                CompareDelegate = A => ((IComparable)A.a!).CompareTo(A.b) == 0;
            else
                CompareDelegate = A => Object.ReferenceEquals(A.a, A.b);

            AddRange(Source);
        }

        // Unlink the list starting from a given node
        public QuickList<T> Unlink(Node n)
        {
            Tail = n.Prev;
            if (Head == n) Head = null;
            if (n.Prev != null) n.Prev.Next = null;
            n.Prev = null;
            return new QuickList<T>(n);
        }

        // Sorting methods
        public QuickList<T> Sort(BasicDelegate<Arg<T, T>, int> Comparator)
        {
            QuickList<QuickList<T>> Pile = new QuickList<QuickList<T>>();
            Node H = Head;
            int i = 0;

            if (H == null) return new QuickList<T>();

            while (H != null)
            {
                if (i == 0) Pile.Add(new QuickList<T>());
                Pile.Tail.Value.Add(H.Value);
                i++;
                if (i == 16) i = 0;
                H = H.Next;
            }

            foreach (QuickList<T> t in Pile) t.RawSort(Comparator);

            while (Pile.Head != Pile.Tail)
            {
                QuickList<QuickList<T>> Advance = new QuickList<QuickList<T>>();
                QuickList<QuickList<T>>.Node N = Pile.Head;

                while (N != null)
                {
                    QuickList<T> A = N.Value;
                    N = N.Next;

                    if (N != null)
                    {
                        QuickList<T> B = N.Value;
                        N = N.Next;
                        Advance.Add(Merge(A, B, Comparator));
                    }
                    else
                    {
                        Advance.Add(A);
                    }
                }

                Pile = Advance;
            }

            return Pile.Head!.Value;
        }

        public static QuickList<T> Merge(QuickList<T> A, QuickList<T> B, BasicDelegate<Arg<T, T>, int> Comparator)
        {
            Arg<T, T> arg = new Arg<T, T>();
            Node? a = A.Head;
            Node? b = B.Head;
            QuickList<T> Return = new QuickList<T>();

            while (a != null || b != null)
            {
                if (a == null)
                {
                    Return.Add(b!.Value);
                    b = b.Next;
                }
                else if (b == null)
                {
                    Return.Add(a.Value);
                    a = a.Next;
                }
                else
                {
                    arg.a = a.Value;
                    arg.b = b.Value;
                    int i = Comparator(arg);

                    if (i == 1)
                    {
                        Return.Add(arg.b!);
                        b = b.Next;
                    }
                    else
                    {
                        Return.Add(arg.a!);
                        a = a.Next;
                    }
                }
            }

            return Return;
        }

        public void RawSort(BasicDelegate<Arg<T, T>, int> Comparator)
        {
            Arg<T, T> A = new Arg<T, T>();
            Node? N = Head;
            while (N != null)
            {
                Node? n = N.Next;
                while (n != null)
                {
                    A.a = N.Value;
                    A.b = n.Value;
                    int i = Comparator(A);

                    if (i == 1)
                    {
                        T B = N.Value;
                        N.Value = n.Value;
                        n.Value = B;
                    }

                    n = n.Next;
                }

                N = N.Next;
            }
        }

        // Methods to get nodes
        public Node? GetNode(int Index)
        {
            Node? N = Head;
            for (int i = 0; i < Index; i++) N = N?.Next;
            return N;
        }

        public int IndexOf(T item)
        {
            Arg<T, T> CompareArg = new Arg<T, T>();
            Node? N = Head;
            for (int i = 0; N != null; i++)
            {
                CompareArg.a = N.Value;
                CompareArg.b = item;
                if (CompareDelegate != null && CompareDelegate(CompareArg)) return i;
                N = N.Next;
            }

            return -1;
        }

        public void Insert(int index, T item)
        {
            Node? n = Head;
            int i = 0;
            while (n != null)
            {
                if (i == index)
                {
                    InsertBefore(n, item);
                    return;
                }

                n = n.Next;
                i++;
            }

            Add(item);
        }

        public void RemoveAt(int index)
        {
            Node? node = GetNode(index);
            if (node != null) RemoveNode(node);
        }

        public T this[int Index]
        {
            get { return GetNode(Index)!.Value; }
            set { GetNode(Index)!.Value = value; }
        }

        public Node RemoveNode(Node N)
        {
            if (N.Prev == null) Head = N.Next;
            else N.Prev.Next = N.Next;

            if (N.Next == null) Tail = N.Prev;
            else N.Next.Prev = N.Prev;

            return N;
        }

        public Node? RemoveTail()
        {
            Node? N = Tail;
            if (Tail != null) Tail = Tail.Prev;
            if (Tail == null) Head = null;
            else Tail.Next = null;
            return N;
        }

        public void AddRange(IEnumerable<T> Range)
        {
            foreach (T t in Range) Add(t);
        }

        public Node? RemoveHead()
        {
            Node? N = Head;
            if (Head != null) Head = Head.Next;
            if (Head == null) Tail = null;
            else Head.Prev = null;
            return N;
        }

        public virtual IEnumerator<T> GetEnumerator()
        {
            Node? N = Head;
            while (N != null)
            {
                yield return N.Value;
                N = N.Next;
            }
        }

        public Node Add(T Value)
        {
            Node N = new QuickList<T>.Node();
            N.Value = Value;

            if (Tail == null) Head = Tail = N;
            else
            {
                Tail.Next = N;
                N.Prev = Tail;
                Tail = N;
            }

            return N;
        }

        public Node AddNode(Node N)
        {
            N.Next = N.Prev = null;

            if (Tail == null) Head = Tail = N;
            else
            {
                Tail.Next = N;
                N.Prev = Tail;
                Tail = N;
            }

            return N;
        }

        public void Clear()
        {
            Head = Tail = null;
        }

        public Node AddHead(T Value)
        {
            Node N = new QuickList<T>.Node();
            N.Value = Value;

            if (Head == null) Head = Tail = N;
            else
            {
                Head.Prev = N;
                N.Next = Head;
                Head = N;
            }

            return N;
        }

        public Node AddNodeHead(Node N)
        {
            N.Next = N.Prev = null;

            if (Head == null) Head = Tail = N;
            else
            {
                Head.Prev = N;
                N.Next = Head;
                Head = N;
            }

            return N;
        }

        public T? PopHead()
        {
            Node? N = Head;
            if (N == null) throw new IndexOutOfRangeException("Nothing at Head");
            Head = Head?.Next;
            if (Head == null) Tail = Head;
            else Head.Prev = null;
            return N.Value;
        }

        public T? PopTail()
        {
            Node? N = Tail;
            if (N == null) throw new IndexOutOfRangeException("Nothing at Tail");
            Tail = Tail?.Prev;
            if (Tail == null) Head = Tail;
            else Tail.Next = null;
            return N.Value;
        }

        public Node? PopNodeHead()
        {
            Node? N = Head;
            if (N == null) throw new IndexOutOfRangeException("Nothing at Head");
            Head = Head?.Next;
            if (Head == null) Tail = Head;
            else Head.Prev = null;
            return N;
        }

        public Node? PopNodeTail()
        {
            Node? N = Tail;
            if (N == null) throw new IndexOutOfRangeException("Nothing at Tail");
            Tail = Tail?.Prev;
            if (Tail == null) Head = Tail;
            else Tail.Next = null;
            return N;
        }

        public BasicDelegate<Arg<T, T>, bool> CompareDelegate;

        public Node? GetNode(T Value)
        {
            Arg<T, T> CompareArg = new Arg<T, T>();
            for (Node? n = Head; n != null; n = n.Next)
            {
                CompareArg.a = n.Value;
                CompareArg.b = Value;
                if (CompareDelegate(CompareArg)) return n;
            }

            return null;
        }

        public bool Empty => Head == null;

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        public T? Find(BasicDelegate<T, bool> Pred)
        {
            foreach (T t in this)
                if (Pred(t))
                    return t;
            return default(T);
        }

        public Node? FindNode(BasicDelegate<Node, bool> Pred)
        {
            for (Node? N = Head; N != null; N = N.Next)
                if (Pred(N))
                    return N;
            return null;
        }

        void ICollection<T>.Add(T item) => Add(item);

        public bool Contains(T Member)
        {
            Arg<T, T> a = new Arg<T, T>();
            for (Node n = Head; n != null; n = n.Next)
            {
                a.a = Member;
                a.b = n.Value;
                if (CompareDelegate(a)) return true;
            }

            return false;
        }

        public bool ContainsNode(Node? N)
        {
            for (Node? n = Head; n != null; n = n.Next)
            {
                if (n == N) return true;
            }

            return false;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            Node? n = Head;
            int i = arrayIndex;
            while (n != null)
            {
                array[i] = n.Value;
                n = n.Next;
                i++;
            }
        }

        public bool Remove(T item)
        {
            Arg<T, T> a = new Arg<T, T>();
            Node? n = Head;
            while (n != null)
            {
                a.a = n.Value;
                a.b = item;
                if (CompareDelegate(a))
                {
                    RemoveNode(n);
                    return true;
                }

                n = n.Next;
            }

            return false;
        }

        public int Count
        {
            get
            {
                Node? n = Head;
                int i = 0;
                while (n != null)
                {
                    n = n.Next;
                    i++;
                }

                return i;
            }
        }

        public bool IsReadOnly => false;

        public void LinkTail(Node Source)
        {
            Node? newTail = Source;
            while (newTail.Next != null) newTail = newTail.Next;

            if (Tail == null)
            {
                Head = Source;
            }
            else
            {
                Tail.Next = Source;
                Source.Prev = Tail;
            }

            Tail = newTail;
        }

        public Node InsertNodeAfter(Node? Source, Node N)
        {
            if (Source == null) return AddNodeHead(N);

            N.Prev = Source;
            N.Next = Source.Next;
            if (N.Next != null) N.Next.Prev = N;
            else Tail = N;
            Source.Next = N;

            return N;
        }

        public Node InsertAfter(Node? Source, T Value)
        {
            if (Source == null) return AddHead(Value);

            Node N = new Node { Value = Value };
            return InsertNodeAfter(Source, N);
        }

        public Node InsertNodeBefore(Node? Source, Node N)
        {
            if (Source == null) return AddNodeHead(N);

            N.Next = Source;
            N.Prev = Source.Prev;
            if (N.Prev != null) N.Prev.Next = N;
            else Head = N;
            Source.Prev = N;

            return N;
        }

        public Node InsertBefore(Node? Source, T Value)
        {
            if (Source == null) return AddHead(Value);

            Node N = new Node { Value = Value };
            return InsertNodeBefore(Source, N);
        }

        public void TransferFrom_Tail(QuickList<T> source)
        {
            if (source.Head == null) return;
            Node? tail = Tail;

            if (tail == null)
            {
                Head = source.Head;
                Tail = source.Tail;
            }
            else
            {
                Tail = source.Tail;
                tail.Next = source.Head;
                source.Head.Prev = tail;
            }

            source.Head = source.Tail = null;
        }
    }

    public class FastList<T> : IEnumerable<T> where T : class
    {
        public class Node
        {
            public Node? Prev;
            public Node? Next;
            public T Value = null!;
        }

        public Node Head = null!;
        public Node Tail = null!;

        public FastList()
        {
            /*
            if (!Cache.ContainsKey(typeof(T)))
            {
                if (typeof(T).GetInterface("IComparable") != null) CompareDelegate = A => (A.a as IComparable).CompareTo(A.b) == 0;
                else */
            CompareDelegate = A => Object.ReferenceEquals(A.a, A.b);
            /*
                Cache[typeof(T)] = CompareDelegate;
            }
            else CompareDelegate = (BasicDelegate<Arg<T, T>, bool>)Cache[typeof(T)];
             */
        }

        public FastList(IEnumerable<T> Source)
        {
            if (typeof(T).GetInterface("IComparable") != null)
                CompareDelegate = A => ((IComparable)A.a!).CompareTo(A.b) == 0;
            else CompareDelegate = A => Object.ReferenceEquals(A.a, A.b);
            AddRange(Source);
        }

        public Node? GetNode(int Index)
        {
            Node? N = Head;
            for (int i = 0; i < Index; i++) N = N?.Next;
            return N;
        }

        public T this[int Index]
        {
            get { return GetNode(Index)!.Value; }

            set { GetNode(Index)!.Value = value; }
        }

        public Node RemoveNode(Node N)
        {
            if (N.Prev == null) Head = N.Next;
            else N.Prev.Next = N.Next;

            if (N.Next == null) Tail = N.Prev;
            else N.Next.Prev = N.Prev;

            return N;
        }

        public Node? RemoveTail()
        {
            Node? N = Tail;
            if (Tail != null) Tail = Tail.Prev;
            if (Tail == null) Head = null;
            else Tail.Next = null;
            return N;
        }

        public void AddRange(IEnumerable<T> Range)
        {
            foreach (T t in Range) Add(t);
        }


        public Node RemoveHead()
        {
            Node? N = Head;
            if (Head != null) Head = Head.Next;
            if (Head == null) Tail = null;
            else Head.Prev = null;

            return N!;
        }

        public IEnumerator<T> GetEnumerator()
        {
            Node? N = Head;
            while (N != null)
            {
                yield return N.Value;
                N = N.Next;
            }
        }

        public Node Add(T Value)
        {
            Node N = new FastList<T>.Node();
            N.Value = Value;

            if (Tail == null) Head = Tail = N;
            else
            {
                Tail.Next = N;
                N.Prev = Tail;
                Tail = N;
            }

            return N;
        }


        public Node AddHead(T Value)
        {
            Node N = new FastList<T>.Node();
            N.Value = Value;

            if (Head == null) Head = Tail = N;
            else
            {
                Head.Prev = N;
                N.Next = Head;
                Head = N;
            }

            return N;
        }

        public BasicDelegate<Arg<T, T>, bool> CompareDelegate;
        public Arg<T, T> CompareArg = new Arg<T, T>();

        public Node? GetNode(T Value)
        {
            for (Node? n = Head; n != null; n = n.Next)
            {
                CompareArg.a = n.Value;
                CompareArg.b = Value;
                if (CompareDelegate(CompareArg)) return n;
            }

            return null;
        }

        public bool Empty
        {
            get { return Head == null; }
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public T? Find(BasicDelegate<T, bool> Pred)
        {
            foreach (T t in this)
                if (Pred(t))
                    return t;

            return default(T);
        }

        public bool Contains(T Member)
        {
            Arg<T, T> a = new Arg<T, T>();

            for (Node? n = Head; n != null; n = n.Next)
            {
                a.a = n.Value;
                a.b = Member;
                if (CompareDelegate(a)) return true;
            }

            return false;
        }

        public Node InsertAfter(Node Source, T Value)
        {
            Node N = new FastList<T>.Node();
            N.Value = Value;

            N.Prev = Source;
            N.Next = Source.Next;

            if (N.Next != null) N.Next.Prev = N;
            else Tail = N;

            Source.Next = N;

            return N;
        }

        public Node InsertBefore(Node Source, T Value)
        {
            Node N = new FastList<T>.Node();
            N.Value = Value;

            N.Next = Source;
            N.Prev = Source.Prev;

            if (N.Prev != null) N.Prev.Next = N;
            else Head = N;

            Source.Prev = N;

            return N;
        }


    }

    public class QuickDict<A, B> : FastList<QuickDict<A, B>.Element>
    {
        public class Element
        {
            public int Hash;
            public A Key = default!;
            public B Value = default!;
        }

        public void Add(A Key, B Value)
        {
            int H = Key!.GetHashCode();

            Element E = new QuickDict<A, B>.Element();
            E.Hash = H;
            E.Key = Key;
            E.Value = Value;

            Add(E);
        }

        public void Remove(A Key)
        {
            int H = Key!.GetHashCode();

            for (Node? n = Head; n != null; n = n.Next)
            {
                if (n.Value.Hash == H)
                {
                    RemoveNode(n);
                    return;
                }

            }

            throw new KeyNotFoundException();
        }

        public bool TryGet(A Key, ref B Result)
        {
            int H = Key!.GetHashCode();

            for (Node? n = Head; n != null; n = n.Next)
            {
                Element e = n.Value;
                if (e.Hash == H)
                {
                    Result = e.Value;
                    return true;
                }
            }

            return false;
        }

        public B this[A Key]
        {
            get
            {
                int H = Key!.GetHashCode();

                for (Node? n = Head; n != null; n = n.Next)
                {
                    Element e = n.Value;
                    if (e.Hash == H) return e.Value;

                }

                throw new KeyNotFoundException();
            }

            set
            {
                int H = Key!.GetHashCode();

                for (Node? n = Head; n != null; n = n.Next)
                {
                    Element e = n.Value;
                    if (e.Hash == H)
                    {
                        e.Value = value;
                        return;
                    }
                }

                Add(Key, value);
            }
        }
    }
}
