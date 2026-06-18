// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

namespace Lightning
{
    public partial class _Threading
    {
        /*
        public class Barrier
        {
            public int Arrived = 0;

            public volatile int Count;
            public volatile int Clients;

            public long Exit;

            public System.Threading.ManualResetEvent E = new System.Threading.ManualResetEvent(false);

            public System.Threading.Mutex Guard = new System.Threading.Mutex();

            public Dictionary<System.Threading.Thread, int> Responces;

            public Barrier(int Count)
            {
                this.Count = Count;
                this.Clients = Count;

                Responces = new Dictionary<System.Threading.Thread, int>();
            }

            public int Tail = 0;
            public int Gen = 0;

            public void Increase()
            {
                Guard.WaitOne();
                this.Count++;
                this.Clients++;
                Guard.ReleaseMutex();
            }

            public bool Decrease()
            {
                bool C = false;

                Guard.WaitOne();

                Count--;
                if (Count == 0) { C = true; }

                //if (!C) Tail++;

                Guard.ReleaseMutex();

                if (C)
                {
                    Guard.WaitOne();

                    E.Set();

                    Guard.ReleaseMutex();
                }

                return C;
            }

            public bool Arrive()
            {
                bool C = false;

                Guard.WaitOne();

                int G = Gen;

                if (Count == Clients)
                {
                    E.Reset();
                }

                Count--;
                if (Count == 0) { C = true; Count = Clients; }

                if (!C) Tail++;

                Guard.ReleaseMutex();

                if (!C)
                {
                    if (_Threading.Thread.Current.Wait(E) == -1)
                    {
                        return false;
                    }

                    Guard.WaitOne();

                    Tail--;

                    Guard.ReleaseMutex();

                    bool Continue;
                    do
                    {
                        Continue = true;
                        Guard.WaitOne();

                        if (Gen != G)
                        {
                            Continue = false;
                        }
                        else System.Threading.Thread.Sleep(0);

                        Guard.ReleaseMutex();

                    } while (Continue);
                }
                else
                {
                    Guard.WaitOne();

                    E.Set();

                    Guard.ReleaseMutex();

                    bool Continue;
                    do
                    {
                        Continue = true;
                        Guard.WaitOne();

                        if (Tail == 0)
                        {
                            Gen++;
                            Continue = false;
                        }
                        else System.Threading.Thread.Sleep(0);

                        Guard.ReleaseMutex();

                    } while (Continue);
                }

                return true;
            }
         
        }*/
    }
}