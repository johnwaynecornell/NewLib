// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    public class StopWatch
    {
        public double Begin;
        public Timer T;

        public StopWatch(Timer T)
        {
            this.T = T;
            Begin = T.Current;
        }

        public double Time
        {
            get
            {
                return T.Current - Begin;
            }
        }
    }

    public class Timer
    {        
        public static String[] Catagaries = new String[] { "Deci", "centi", "milli" };

        public String Format
        {
            get
            {
                double C = Current;
                if (C == 1.0) return "1 Second";
                if (C < 1.0)
                {
                    int i = 0;
                    while (C < 1.0 && i < 2)
                    {
                        C *= 10.0;
                        i++;
                    }

                    return C.ToString() + " " + Catagaries[i] + "seconds";
                }
                else return C.ToString() + " Seconds";
            }
        }
        
        public StopWatch GetStopWatch()
        {
            return new StopWatch(this);
        }

        public delegate void TimerDelegate();

        public DateTime Begin;
        public DateTime End;
        public double Sum = 0.0;

        public void Clear()
        {
            Sum = 0.0;
            Running = false;
        }

        public void Start()
        {
            if (Running) Stop();
            this.Begin = DateTime.Now;
            Running = true;
        }

        public void ClearAndStart()
        {
            if (Running) Stop();
            Clear();
            this.Begin = DateTime.Now;
            Running = true;
        }

        
        public double Stop()
        {
            End = DateTime.Now;
            Running = false;

            Sum += (End - Begin).TotalSeconds;
            return Sum;
        }

        public Exception? Exception;

        public Timer(DateTime Begin)
        {
            this.Begin = Begin;
            Running = true;
        }

        public Timer()
        {
        }

        public Timer(TimerDelegate RoutineToTime)
        {
            Exception = null;
            Start();
            try
            {
                RoutineToTime.Invoke();
            }
            catch (Exception E)
            {
                this.Exception = E;
            }

            Stop();
        }

        public static Timer Invoke(TimerDelegate RoutineToTime)
        {
            Timer T = new Timer(RoutineToTime);
            return T;
        }

        public bool Running = false;

        public double Current
        {
            get
            {
                if (!Running)
                {
                    return Sum;
                }

                return Sum + (DateTime.Now - Begin).TotalSeconds;
            }
        }

        public static double Time(VoidDelegate Delegate)
        {
            DateTime A = DateTime.Now;
            Delegate();
            DateTime B = DateTime.Now;

            return (B - A).TotalSeconds;
        }
    }
}
