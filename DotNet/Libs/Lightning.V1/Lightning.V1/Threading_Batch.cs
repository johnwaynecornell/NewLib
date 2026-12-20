// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Threading;

namespace Lightning
{
	public partial class _Threading
	{	
		public partial class Batch
		{
			public bool _Exit = false;
			public System.Threading.Thread[] Threads;
			protected int _Cores;

			// A slice can run without a payload and can complete without returning a value.
			public delegate object? BatchDelegate (long Start, long End, Entry entry, Object? Param);

			[ThreadStatic]
			public static Batch? batch;

			public class Entry
			{
				public BatchDelegate _delegate;
				public long Start;
				public long End;
				public Object? Param;
				public object? Return = null;

				public int index;
				public object[] entries;
				
				public Entry (int index, object[] entries, BatchDelegate _delegate, long Start, long End, Object? Param)
				{
					this._delegate = _delegate;
					this.Start = Start;
					this.End = End;

					this.index = index;
					this.entries = entries;

					this.Param = Param;

				}
			}

			public int Cores {
				get {
					return _Cores;
				}
			}

			public Batch (int Cores)
			{
				_Cores = Cores;
				Threads = new System.Threading.Thread[Cores];
				work = new object?[Cores];
				Complete = null!; // assigned in Run

				for (int i = 0; i < Threads.Length; i++) {
					Threads [i] = new System.Threading.Thread (ThreadProc);
					Threads[i].Name = "Batch_Thread" + i;
					Threads [i].Start ();
				}
			}

			public System.Threading.Barrier Complete;
			public System.Threading.ManualResetEvent Initiate = new System.Threading.ManualResetEvent (false);
			public Object?[] work;
			public int initiated;

			public void ThreadProc ()
			{
				batch = this;
				while (!_Exit) {
					Initiate.WaitOne ();
					if (_Exit)
						return;

					/*
					do {
						rc = Initiate.WaitOne (300);
					if (_Exit) return;
					} while (!rc);
*/
					if (Interlocked.Decrement (ref initiated) == 0)
						Initiate.Reset ();

					for (int i = 0; i < work.Length && !_Exit; i++) {
						Object? o = Interlocked.Exchange (ref work [i], null);
						if (o != null)
						{
							Entry? e = o as Entry;
							if (e != null) e.Return = e._delegate (e.Start, e.End, e, e.Param);
						}
					}

					//do {
					Complete.SignalAndWait ();

				}
			}

			public bool SERIAL_OVERIDE = false;
			
			public void Run ()
			{
				if (SERIAL_OVERIDE)
				{
					if (Interlocked.Decrement (ref initiated) == 0)
						Initiate.Reset ();

					for (int i = 0; i < work.Length && !_Exit; i++) {
						Object? o = Interlocked.Exchange (ref work [i], null);
						if (o != null)
						{
							Entry? e = o as Entry;
							if (e != null) e.Return = e._delegate (e.Start, e.End, e, e.Param);
						}
					}
				}
				else
				{
					Complete = new System.Threading.Barrier(Threads.Length + 1);

					initiated = Threads.Length;
					Initiate.Set();

					Complete.SignalAndWait();
				}
			}

			public void Exit ()
			{
				_Exit = true;
				Initiate.Set ();
				Join ();
			}

			public void Join ()
			{
				for (int i = 0; i < Threads.Length; i++) {
					Threads [i].Join ();
				}
			}

			public static object?[] one(BatchDelegate x, long a, long b, object? p)
			{
				object [] work = new object[1];
				Batch.Entry e;
				work[0] = e = new Batch.Entry (0, work, x, a, b, p);
				e.Return = x(a, b, e, p);
				return new object?[]{e.Return};
			}
			
			public static object?[] DistributeOnThreads (BatchDelegate x, object? p)
			{
				if (batch == null)
				{
					return one(x, 0, 0, p);
				}
				else {
					object?[] ret = new object?[batch.Cores];
					object [] work = new object[batch.Cores];
					object[] work2  = new object[work.Length];
					
					//long low = a;

					for (int i = 0; i < work.Length; i++) {
						work2[i] = work [i] = new Batch.Entry (i, work2, x, 0, 0, p);
					}

					batch.work = work;
					batch.Run ();

					for (int i = 0; i < work2.Length; i++) ret[i] = ((Entry) work2[i]).Return;
					return ret;

				}

			}

			
			public static object?[] Distribute (BatchDelegate x, long a, long b, object? p)
			{
				if (batch == null)
				{
					return one(x, a, b, p);
				}
				else {
					object?[] ret = new object?[batch.Cores];
					object [] work = new object[batch.Cores];
					object[] work2  = new object[work.Length];
					
					long sz = (long)Math.Ceiling ((b - a) / (double) work.Length);

					long low = a;

					for (int i = 0; i < work.Length; i++) {
						long high = low + sz;
						if (high > b)
							high = b;
						work2[i] = work [i] = new Batch.Entry (i, work2, x, low, high, p);
						low = high;
					}

					batch.work = work;
					batch.Run ();

					for (int i = 0; i < work2.Length; i++) ret[i] = ((Entry) work2[i]).Return;
					return ret;

				}

			}

			public static object?[] DistributeUneven (BatchDelegate x, long a, long b, object? p)
			{
				if (batch == null)
					return one (x, a, b, p);
				else {
					
					object [] work = new object[batch.Cores*3];
					object [] work2 = new object[work.Length];
					object?[] ret = new object?[work.Length];
					
					long sz = (long)Math.Ceiling ((b - a) / (double) work.Length);

					long low = a;

					for (int i = 0; i < work.Length; i++) {
						long high = low + sz;
						if (high > b)
							high = b;
						work2[i] = work [i] = new Batch.Entry (i, work2, x, low, high, p);
						low = high;
					}

					batch.work = work;
					batch.Run ();
					
					for (int i = 0; i < work2.Length; i++) ret[i] = ((Entry) work2[i]).Return;
					return ret;

				}
			}

			public static object?[] DistributeFull (BatchDelegate x, long a, long b, object? p)
			{
				if (batch == null)
					return one(x, a, b, p);
				else
				{
					long s = b - a;

					if (s > int.MaxValue)
						s = int.MaxValue;

					object[] work = new object[s];
					object[] work2 = new object[work.Length];
					object?[] ret = new object?[work.Length];

					long sz = (long) Math.Ceiling((b - a) / (double) work.Length);

					long low = a;

					for (int i = 0; i < work.Length; i++)
					{
						long high = low + sz;
						if (high > b)
							high = b;
						work2[i] = work[i] = new Batch.Entry(i, work2, x, low, high, p);
						low = high;
					}

					batch.work = work;
					batch.Run();
					
					for (int i = 0; i < work2.Length; i++) ret[i] = ((Entry) work2[i]).Return;
					return ret;
				}
			}
		}

	}

}