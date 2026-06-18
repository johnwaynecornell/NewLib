// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    public partial class _Threading
    {
        public interface IWaitable : ILockable
        {
            void Release();
            bool Enter(ISuspendable Suspendable);
            void RemoveWait(ISuspendable Suspendable);            
        }

        public class Waitable : Lockable, IWaitable
        {
            protected List<ISuspendable> Suspended = new List<ISuspendable>();

            public virtual bool Enter(ISuspendable Suspendable)
            {
                Suspended.Add(Suspendable);

                return true;
            }

            public virtual void Release()
            {
                Lock();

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
        }

        public class Barrier : Waitable
        {
            public int HighWater = 0;
            public int Count = 0;            

            public override bool Enter(ISuspendable Suspendable)
            {
                Lock();

                bool Hold;

                Hold = Count != 1;
                if (Hold) base.Enter(Suspendable);
                Release();

                Unlock();

                return Hold;
            }

            public override void Release()
            {
                bool Rl = false;

                Count--;
                if (Count == 0) { Count = HighWater; Rl = true; }

                if (Rl)
                {
                    base.Release();
                }
            }
        }
    }
}
