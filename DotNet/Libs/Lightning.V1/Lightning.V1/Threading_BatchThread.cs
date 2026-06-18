// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Lightning
{
    public partial class _Threading
    {
        public class Hive
        {
            public class Block
            {
                public int ItemsRemaining;
                public Hive MyHive;

                public Item.ItemCompletion ItemCompletion;

                public Block(Hive MyHive, BlockCompletion Completion,
                    int[] Dimensions, Delegate Work, params Object[] Parameters)
                {
                    ItemCompletion = new Item.ItemCompletion(ItemComplete);
                    this.MyHive = MyHive;
                    this.BlockCompletionDelegate = Completion;

                    WorkItems = Array.CreateInstance(typeof(Item), Dimensions);

                    int[] D = new int[Dimensions.Length];

                    int l = 0;

                    for (l = 0; l < D.Length; l++)
                        D[l] = 0;

                    do
                    {
                        Object[] IParameters = new Object[Parameters.Length + 2];

                        IParameters[0] = Dimensions;
                        IParameters[1] = new int[Dimensions.Length];

                        for (int ii = 0; ii < Dimensions.Length; ii++)
                        {
                            ((int[])IParameters[1])[ii] = D[ii];
                        }

                        for (int ii = 0; ii < Parameters.Length; ii++)
                        {
                            IParameters[2 + ii] = Parameters[ii];
                        }

                        Item I = new Item(ItemCompletion, null, this, Work, IParameters);

                        WorkItems.SetValue(I, D);

                        l = 0;

                    inc:
                        D[l]++;
                        if (D[l] >= Dimensions[l])
                        {
                            D[l] = 0;
                            l++;

                            if (l < Dimensions.Length) goto inc;
                        }

                    } while (l < Dimensions.Length);
                }

                public Array WorkItems;

                public virtual void Enqueue()
                {
                    ItemsRemaining = WorkItems.Length;

                    foreach (Object O in WorkItems)
                    {
                        MyHive.EnqueueWorkItem((O as Item)!);
                    }
                }

                public delegate void BlockCompletion(Block Completed);
                public BlockCompletion? BlockCompletionDelegate;
                public AutoResetEvent BlockCompletionEvent = new AutoResetEvent(false);


                public void ItemComplete(Item Completed)
                {
                    int C = System.Threading.Interlocked.Add(ref ItemsRemaining, -1);
                    if (C == 0)
                    {
                        if (BlockCompletionDelegate != null)
                            BlockCompletionDelegate(this);
                        BlockCompletionEvent.Set();
                    }
                }
            }

            private Queue<WorkerThread> AvailableThreads = new Queue<WorkerThread>();

            public void Dispatch(Item.ItemCompletion Completion, Object Tag,
                Delegate Work, params Object[] Params)
            {
                Item I = new Item();

                I.CompletionDelegate = Completion;
                I.Tag = Tag;
                I.Parameters = Params;
                I.Work = Work;

                EnqueueWorkItem(I);
            }

            public class Item
            {
                public VoidDelegate? Enter;
                public Object? Tag;
                public Object? Return;
                public Object[]? Parameters;
                public Delegate? Work;

                public delegate void ItemCompletion(Item Source);

                public ItemCompletion? CompletionDelegate;

                public Item()
                {
                }

                public Item(ItemCompletion Completion, VoidDelegate? Enter, Object? Tag, Delegate? Work, Object[]? Parameters)
                {
                    this.CompletionDelegate = Completion;
                    this.Enter = Enter;
                    this.Tag = Tag;
                    this.Work = Work;
                    this.Parameters = Parameters;
                }
            }

            private Queue<Item> WorkItems = new Queue<Item>();

            public void EnqueueWorkItems(IEnumerable<Item> Items)
            {
                foreach (Item I in Items)
                {
                    if (I == null) throw new ArgumentException("null Work Item enqueued");

                    HiveCommand.HiveAllocate Allocate = new HiveCommand.HiveAllocate(this, I);
                    EnqueueCommand(Allocate);
                }
            }

            public void EnqueueWorkItem(Item Item)
            {
                if (Item == null) throw new ArgumentException("null Work Item enqueued");

                HiveCommand.HiveAllocate Allocate = new HiveCommand.HiveAllocate(this, Item);
                EnqueueCommand(Allocate);
            }

            public class WorkerThread : Thread
            {
                public Hive Hive;
                public Item? CurrentWorkItem;

                public delegate void Callback();

                public volatile int Busy = 0;

                public ManualResetEvent Cycle;                

                WaitHandle[] Handles = new WaitHandle[3];

                public WorkerThread(Manager manager, Hive Hive) : base(manager, null, null, null, null)
                {
                    this.Hive = Hive;                    
                    this.Cycle = new ManualResetEvent(false);

                    this._Body = new BasicDelegate<Arg<Thread, object>, bool>(Body);

                    Handles[0] = manager.ShutdownEvent;
                    Handles[1] = Hive._Shutdown;
                    Handles[2] = Cycle;
                }

                public virtual void Free()
                {
                    CurrentWorkItem = null;
                    Hive.Free(this);
                }

                public bool Body(Arg<Thread, Object> A)
                {
                    int I = WaitHandle.WaitAny(Handles);
                
                    if (I < 2) return false;

                    if (CurrentWorkItem != null)
                    {
                        if (CurrentWorkItem.Enter != null) CurrentWorkItem.Enter();
                        CurrentWorkItem.Return = CurrentWorkItem.Work?.DynamicInvoke(CurrentWorkItem.Parameters);
                        if (CurrentWorkItem.CompletionDelegate != null) CurrentWorkItem.CompletionDelegate(CurrentWorkItem);
                    }
                    Cycle.Reset();
                    Free();                    

                    return true;
                
                }
            }

            public List<WorkerThread> Threads = new List<WorkerThread>();

            protected virtual void Free(WorkerThread Thread)
            {
                HiveCommand.HiveFree Free = new HiveCommand.HiveFree(this, Thread);
                EnqueueCommand(Free);
            }

            public abstract class HiveCommand
            {
                public Hive MyHive;

                public HiveCommand(Hive MyHive)
                {
                    this.MyHive = MyHive;
                }

                public abstract void Execute();

                public class HiveFree : HiveCommand
                {
                    public WorkerThread Thread;

                    public HiveFree(Hive MyHive, WorkerThread MyThread)
                        : base(MyHive)
                    {
                        this.Thread = MyThread;
                    }

                    public override void Execute()
                    {
                        MyHive.AvailableThreads.Enqueue(Thread);
                        //MyHive.CommandReady.Set();
                    }
                }

                public class HiveAllocate : HiveCommand
                {
                    public Item Item;

                    public HiveAllocate(Hive MyHive, Item Item)
                        : base(MyHive)
                    {
                        this.Item = Item;
                    }

                    public override void Execute()
                    {
                        MyHive.WorkItems.Enqueue(Item);
                        MyHive.ItemReady.Set();
                    }
                }
            }

            public ManualResetEvent _Shutdown = new ManualResetEvent(false);
            public AutoResetEvent CommandReady = new AutoResetEvent(false);

            public AutoResetEvent ItemReady = new AutoResetEvent(false);

            public Mutex CommandsGaurd = new Mutex();
            public Queue<HiveCommand> Commands = new Queue<HiveCommand>();

            public virtual void EnqueueCommand(HiveCommand Command)
            {
                CommandsGaurd.WaitOne();
                Commands.Enqueue(Command);
                CommandsGaurd.ReleaseMutex();

                CommandReady.Set();

            }

            public WaitHandle[] Handles;
           
            public void Dispatch()
            {
                bool Complete;

                do
                {
                    HiveCommand? Command = null;
                    CommandsGaurd.WaitOne();

                    if (Commands.Count > 0)
                    {
                        Command = Commands.Dequeue();
                    }

                    CommandsGaurd.ReleaseMutex();

                    if (Command != null)
                    {
                        Complete = false;
                        Command.Execute();
                    }
                    else Complete = true;

                } while (!Complete);
            }

            protected virtual void PopulateThreads()
            {
                CommandsGaurd.WaitOne();
                while (AvailableThreads.Count > 0 &&
                    WorkItems.Count > 0)
                {
                    WorkerThread Thread = AvailableThreads.Dequeue();
                    Item Item = WorkItems.Dequeue();

                    Thread.CurrentWorkItem = Item;
                    Thread.Cycle.Set();
                }
                CommandsGaurd.ReleaseMutex();
            }

            public bool _Monitor(Arg<_Threading.Thread, Object> Arg)
            {
                int i = WaitHandle.WaitAny(Handles);
                if (i < 2) return false;

                EventRespond(Handles[i]);

                return true;
            }

            public virtual bool EventRespond(WaitHandle Handle)
            {
                if (Handle == CommandReady)
                {
                    Dispatch();
                    ItemReady.Set();
                    return true;
                }

                if (Handle == ItemReady)
                {
                    PopulateThreads();
                    return true;
                }

                return false;
            }

            public _Threading.Thread Monitor;

            public virtual WaitHandle[] WaitHandles()
            {
                WaitHandle[] Handles = new WaitHandle[4];

                Handles[0] = manager.ShutdownEvent;
                Handles[1] = _Shutdown;
                Handles[2] = CommandReady;
                Handles[3] = ItemReady;

                return Handles;
            }

            public virtual void Initialize()
            {
                Monitor = new _Threading.Thread(manager, null, null, new BasicDelegate<Arg<Thread, object>, bool>(_Monitor), null);

                Handles = WaitHandles();

                //Monitor = new Thread(new ThreadStart(_Monitor));
                Monitor.Start();                

                for (int i = 0; i < Workers; i++)
                {
                    WorkerThread T = GetWorkerThread(manager, this);
                    Threads.Add(T);
                    AvailableThreads.Enqueue(T);
                    T.Start();
                }
            }

            public virtual void Shutdown()
            {
                _Shutdown.Set();
                Monitor.Join();
            }

            public Hive(Manager manager)
            {
                this.manager = manager;
                this.Workers = 16;
                this.Handles = null!;
                this.Monitor = null!;
            }

            public virtual WorkerThread GetWorkerThread(Manager manager, Hive hive)
            {
                return new WorkerThread(manager, this);
            }

            public int Workers;
            public Manager manager;

            public Hive(Manager manager, int Workers)
            {
                this.Workers = Workers;
                this.manager = manager;               
                this.Handles = null!;
                this.Monitor = null!;
            }

        }
    }
}