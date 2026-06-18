// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;

namespace NewLib
{
    public class FPSMonitor
    {
        public DateTime init = DateTime.Now;

        public double Expiration = 5;
        
        public List<double> samples = new List<double>();

        public double val = 0.0;

        public double Sample()
        {
            double t = (DateTime.Now - init).TotalSeconds;

            samples.Add(t);
            
            while (samples.Count > 1 && samples[0] + Expiration < t) samples.RemoveAt(0);

            if (samples.Count == 1) return 0.0;

            double cur = samples[0];
            double div = 0.0;
            double sum = 0.0;

            for (int i = 1; i < samples.Count; i++)
            {
                sum += samples[i] - cur;
                div++;
                cur = samples[i];
            }

            val = 1.0 / (sum / div);
            return val;
        }
    }
}