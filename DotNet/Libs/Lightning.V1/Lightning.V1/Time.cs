// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lightning
{
    public class Time
    {
        public enum TimeType
        {
            Absolute = 0, Relative = 1, Delta = 2
        }

        public Time? Base;
        public TimeType type;
        public double Value;

        public Time(Time? Base, TimeType type, double Value)
        {
            this.Base = Base;
            this.type = type;
            this.Value = Value;
        }

        public double GetValue(Time? BaseOverride)
        {
            Time? b = BaseOverride != null ? BaseOverride : Base;

            if (type== TimeType.Absolute) return Value;
            return Value + b!.GetValue(null);            
        }
        
        public static double time(VoidDelegate vd)
        {
            DateTime begin = DateTime.Now;
            vd();
            DateTime end = DateTime.Now;

            return (end - begin).TotalSeconds;
        }
    }
}
