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
        public class WaitData
        {
            public IEnumerable<IWaitable> Waits = null!;
            public bool Any;
        }

        public interface ILockable
        {
            void Lock();
            void Unlock();
        }

        public interface ISuspendable : ILockable
        {
            void Suspend(WaitData[] Datum);
            void Suspend(IEnumerable<IWaitable> WaitList, bool Any);
            void Suspend(IWaitable WaitingFor);
            void DoSuspend();
            
            bool Resume(WaitData Resumer);

            void WaitableReleased(IWaitable waitable);

            void IntLock();
            void IntUnlock();

        }

        public class Lockable : ILockable
        {
            public Mutex Guard = new Mutex();
            public int ID;

            public virtual void Lock()
            {
                Guard.WaitOne();
                ID = Thread.GetCurrentThreadId();
            }

            public virtual void Unlock()
            {
                ID = 0;
                Guard.ReleaseMutex();
            }

        }

        public abstract class Suspendable : Lockable, ISuspendable
        {
            protected Mutex IntGuard = new Mutex();

            public virtual void IntLock()
            {
                IntGuard.WaitOne();
            }

            public virtual void IntUnlock()
            {
                IntGuard.ReleaseMutex();
            }

            
            public class WaitState
            {
                public WaitData? data;
                public List<IWaitable> NonFufilled = new List<IWaitable>();
            }

            protected bool PendSuspend = false;
            public WaitData? resumer;

            protected List<WaitState> waits = new List<WaitState>();

            public abstract void DoSuspend();
            public virtual bool Resume(WaitData Resumer)
            {
                return true;
            }

            public virtual void WaitableReleased(IWaitable waitable)
            {
                Lock();

                resumer = null;

                WaitState? Released = null;

                foreach (WaitState s in waits)
                {
                    if (s.NonFufilled.Contains(waitable))
                    {
                        s.NonFufilled.Remove(waitable);
                        if (s.NonFufilled.Count == 0) { Released = s; break; }
                    }
                }
                /*
                if (Released != null)
                {
                    waits = new List<WaitState>();                    
                }
                */
                Unlock();

                if (Released != null && Released.data != null) Resume(Released.data);
                else
                {
                }
            }

            public virtual void CancelWaits()
            {
                Lock();

                List<IWaitable> Locked = new List<IWaitable>();

                foreach (WaitState s in waits)
                {
                    if (s.data != resumer)
                    {
                        foreach (IWaitable w in s.NonFufilled)
                        {
                            w.Lock();
                            Locked.Add(w);
                        }
                    }
                }

                foreach (IWaitable w in Locked) w.RemoveWait(this);
                foreach (IWaitable w in Locked) w.Unlock();

                Unlock();
            }

            public virtual void Suspend(WaitData[] Datum)
            {                
                PendSuspend = true;                

                CancelWaits();
                waits = new List<WaitState>();
                resumer = null;

                foreach (WaitData d in Datum)
                {
                    foreach (IWaitable s in d.Waits)
                    {
                        s.Lock();
                    }
                }

                int I = 0;

                foreach (WaitData d in Datum)
                {
                    WaitState w = new WaitState();
                    w.data = d;
                    w.NonFufilled = new List<IWaitable>(d.Waits);

                    foreach (IWaitable s in d.Waits)
                    {
                        if (!s.Enter(this)) w.NonFufilled.Remove(s);
                        if (resumer != null) break;
                    }

                    if (w.NonFufilled.Count > 0) I++;

                    if (resumer != null) break;
                    waits.Add(w);
                }

                foreach (WaitData d in Datum)
                {
                    foreach (IWaitable s in d.Waits)
                    {
                        s.Unlock();
                    }
                }

                PendSuspend = false;

                if (I != 0)
                {                    
                    DoSuspend();                    
                }
                
                
            }

            public virtual void Suspend(IEnumerable<IWaitable> WaitList, bool Any)
            {
                WaitData d = new WaitData();
                d.Waits = WaitList;
                d.Any = Any;

                Suspend(new WaitData[] { d });
            }
            
            public virtual void Suspend(IWaitable WaitingFor)
            {
                WaitData d = new WaitData();
                d.Waits = new List<IWaitable>{WaitingFor};
                d.Any = true;

                Suspend(new WaitData[] { d });
            }
                                 
        }
    }
}
