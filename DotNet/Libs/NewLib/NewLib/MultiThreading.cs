// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System.Threading;

namespace NewLib
{
    public class MultiThreadingFactory
    {
        public delegate _Event EventDelegate();
        public delegate _Mutex MutexDelegate();

        public EventDelegate Event;
        public MutexDelegate Mutex;

        public MultiThreadingFactory(EventDelegate Event, MutexDelegate Mutex)
        {
            this.Event = Event;
            this.Mutex = Mutex;
        }

        public static MultiThreadingFactory MultiThreadingNet = new MultiThreadingFactory(()=>new _EventNet(), () => new _MutexNet());
    }
    
    
    public abstract class _Event
    {
        public virtual void Set(bool set)
        {
            
        }

        public virtual void Wait()
        {
            
        }
    }
    
    public class _EventNet : _Event
    {
        public ManualResetEvent _event;

        public _EventNet()
        {
            _event = new ManualResetEvent(false);
        }

        public override void Set(bool set)
        {
            if (set) _event.Set();
            else _event.Reset();
            //base.Set(set);
        }

        public override void Wait()
        {
            _event.WaitOne();
        }
    }
    
    public abstract class _Mutex
    {
        public virtual void Lock()
        {
            
        }
        
        public virtual void UnLock()
        {
            
        }
    }

    public class _MutexNet : _Mutex
    {
        public Mutex mutex;
        
        public _MutexNet()
        {
            mutex = new Mutex(false);
        }
        
        public override void Lock()
        {
            mutex.WaitOne();
        }
        
        public override void UnLock()
        {
            mutex.ReleaseMutex();
        }
    }
 
    
    
}