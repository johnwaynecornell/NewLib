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
        public class Manager
        {
            public ManualResetEvent ShutdownEvent = new ManualResetEvent(false);
            public Mutex Guard = new Mutex();
            public List<Thread> Threads = new List<Thread>();
            public volatile bool ShutingDown = false;

            public ArgumentDelegate<Exception>? ExceptionHandler = null;

            public void Throw(Exception E)
            {
                if (ExceptionHandler != null) ExceptionHandler(E);
            }

            public Manager()
            {
                Thread.InitializeCurrent(this, null);
            }

            public List<ArgumentDelegate<Manager>> ShutdownList = new List<ArgumentDelegate<Manager>>();

            public void Shutdown()
            {
                Guard.WaitOne();
                ShutingDown = true;

                foreach (ArgumentDelegate<Manager> M in ShutdownList) M(this);

                ShutdownEvent.Set();

                foreach (Thread T in Threads)
                {
                    T.thread.Join();
                }

                Guard.ReleaseMutex();
            }

            public bool LaunchThread(Thread ToLaunch)
            {
                bool RC;

                while (!Guard.WaitOne(0)) System.Threading.Thread.Sleep(0);
                if (ShutingDown) RC = false;
                {
                    RC = true;
                    Threads.Add(ToLaunch);
                    ToLaunch.thread.Start();
                }
                Guard.ReleaseMutex();

                return RC;
            }
        }

        public class Thread : Suspendable , IWaitable
        {
            [System.Runtime.InteropServices.DllImport("Kernel32.dll")]
            public static extern int GetCurrentThreadId();

            public String Format(String S)
            {
                return "Thread [" + GetCurrentThreadId().ToString("X8") + "] " + S;
            }

            public System.Threading.Thread thread;
            public Manager manager;
            public Object? Identity;

            public Waitable WaitObject = new Waitable();

            public BasicDelegate<Arg<Thread, Object>, bool>? _Initialize;
            public BasicDelegate<Arg<Thread, Object>, bool>? _Body;
            public BasicDelegate<Arg<Thread, Object>, bool>? _Shutdown;

            public Object? Tag;

            public int Wait(System.Threading.WaitHandle Handle)
            {
                return Wait(-1, Handle);                
            }

            public int Wait(int Timeout, System.Threading.WaitHandle Handle)
            {
                WaitHandle[] Handles = new WaitHandle[1 + 2];
                Handles[0] = manager.ShutdownEvent;
                Handles[1] = this.ThreadShutdown;
                Handles[2] = Handle;

                return System.Threading.WaitHandle.WaitAny(Handles, Timeout) - 2;                
            }

            public int Wait(System.Threading.WaitHandle [] Handles)
            {
                return Wait(-1, Handles);                
            }

            public int Wait(int Timeout, System.Threading.WaitHandle[] Handles)
            {
                return Wait(Timeout, Handles);                
            }

            protected Thread(Manager manager, Object? Tag)
            {
                this.thread = System.Threading.Thread.CurrentThread;
                this.Tag = Tag;
                this.manager = manager;
            }

            public virtual void Join()
            {
                this.thread.Join();
            }

            public Thread(Manager manager,
                            Object? Tag,
                            BasicDelegate<Arg<Thread, Object>, bool>? _Initialize,
                            BasicDelegate<Arg<Thread, Object>, bool>? _Body,
                            BasicDelegate<Arg<Thread, Object>, bool>? _Shutdown)
            {
                thread = new System.Threading.Thread(new System.Threading.ThreadStart(Main));

                this.manager = manager;

                this._Initialize = _Initialize;
                this._Body = _Body;
                this._Shutdown = _Shutdown;

                this.Tag = Tag;
            }

            [ThreadStatic]
            public static Thread? Current;
            
            public static Thread InitializeCurrent(Manager manager, Object? Tag)
            {
                if (Current != null) return Current;

                Current = new Thread(manager, Tag);
                return Current;
            }

            public volatile bool ShutingDown = false;

            public System.Threading.ManualResetEvent ThreadShutdown = new ManualResetEvent(false);

            public void Shutdown()
            {
                ShutingDown = true;
                ThreadShutdown.Set();

                thread.Join();
            }

            public bool Start()
            {
                return manager.LaunchThread(this);
            }

            public void Main()
            {
                Current = this;

                try
                {

                    Arg<Thread, Object> CallArg = new Arg<Thread, object>(this, Tag);

                    if (_Initialize != null && !_Initialize(CallArg)) return;

                    bool Continue = true;

                    while (!manager.ShutingDown && Continue)
                    {
                        Continue = _Body!(CallArg);
                    }

                    if (_Shutdown != null && !_Shutdown(CallArg)) return;

                    Release();
                }
                catch (Exception E)
                {
                    manager.Throw(E); 
                }
            }

            public ManualResetEvent Awake = new ManualResetEvent(false);

            public int GenCount = 0;
            public int Target = -1;

            public override void DoSuspend()
            {
                Target++; 

                Awake.WaitOne();
                Awake.Reset();
            }

            public override bool Resume(WaitData Resumer)
            {
                if (base.Resume(Resumer))
                {
                    Awake.Set();

                    return true;
                }

                return false;
            }

            #region IWaitable Members

            bool Finished = false;

            protected List<ISuspendable> Suspended = new List<ISuspendable>();

            public virtual bool Enter(ISuspendable Suspendable)
            {
                if (Finished) return false;

                Suspended.Add(Suspendable);

                return true;
            }

            public virtual void Release()
            {
                Lock();

                Finished = true;

                foreach (ISuspendable s in Suspended) s.WaitableReleased(this);
                Suspended = new List<ISuspendable>();

                Unlock();
            }

            public virtual void RemoveWait(ISuspendable Suspendable)
            {
                Lock();

                Suspended.Remove(Suspendable);

                Unlock();
            }
            #endregion
        }
    }
}
