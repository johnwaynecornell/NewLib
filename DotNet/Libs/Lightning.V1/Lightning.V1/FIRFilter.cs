// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace Lightning
{
    public class FirFilter
    {
        int NumberOfTaps;
        double[] Coefficients = null!;
        double[] DelayLine;
        double Gain;
        public double CutOff1, CutOff2;

        private bool _On = false;

        public bool On
        {
            get
            {
                return _On;
            }

            set
            {
                _On = value;
            }
        }

        int BufferStart;
        WindowType w_type;

        public enum FilterType { LowPass, HighPass, BandPass, BandStop };
        public enum WindowType { Blackman, Hanning, Hamming };

        public FirFilter(FilterType f_type, WindowType w_type, int Taps, double CutOff1, double CutOff2, double Gain)
        {
            this.CutOff1 = CutOff1; this.CutOff2 = CutOff2;
            this.Gain = Gain;
            BufferStart = 0;
            NumberOfTaps = Taps;
            //Coefficients = new double[Taps];
            DelayLine = new double[Taps];
            int index;
            for (index = 0; index < DelayLine.Length; index++) DelayLine[index] = 0;
            this.w_type = w_type;

            switch (f_type)
            {
                case FilterType.BandPass: Coefficients = GenBP(CutOff1, CutOff2); break;
                case FilterType.BandStop: Coefficients = GenBS(CutOff1, CutOff2); break;
                case FilterType.HighPass: Coefficients = GenHP(CutOff1); break;
                case FilterType.LowPass: Coefficients = GenLP(CutOff1); break;
            }

        }

        private double[] GenLP(double CutOff)
        {
            int i;
            double[]? w = null;
            double[] sinc;

            sinc = this.GenSync(CutOff);

            switch (w_type)
            {
                case WindowType.Blackman:
                    w = wBlackman();
                    break;
                case WindowType.Hanning:
                    w = wHanning();
                    break;
                case WindowType.Hamming:
                    w = wHamming();
                    break;
                default:
                    break;
            }
            double[] h = new double[NumberOfTaps];
            // 3. Make lowpass filter
            for (i = 0; i < NumberOfTaps; i++) h[i] = sinc[i] * w![i];
            return h;
        }

        private double[] GenHP(double CutOff)
        {
            double[] h = GenLP(CutOff);
            int i;
            for (i = 0; i < NumberOfTaps; i++) h[i] *= -1.0;	// = 0 - h[i]            
            h[(NumberOfTaps - 1) / 2] += 1.0;	// = 1 - h[(N-1)/2]
            return h;
        }

        private double[] GenBS(double CutOff1, double CutOff2)
        {
            double[] h1, h2, h;

            h1 = GenLP(CutOff1);
            h2 = GenHP(CutOff2);

            h = new double[NumberOfTaps];

            int i;
            for (i = 0; i < NumberOfTaps; i++)
            {
                h[i] = h1[i] + h2[i];
            }
            return h;

        }

        private double[] GenBP(double CutOff1, double CutOff2)
        {
            double[] h = GenBS(CutOff1, CutOff2);

            int i;
            for (i = 0; i < NumberOfTaps; i++) h[i] *= -1.0;	// = 0 - h[i]
            h[(NumberOfTaps - 1) / 2] += 1.0;	// = 1 - h[(N-1)/2]
            return h;
        }


        private double[] GenSync(double CutOff)
        {
            int i;
            double M = NumberOfTaps - 1;
            double n;

            // Constants
            const double PI = 3.14159265358979323846;

            double[] sinc = new double[NumberOfTaps];

            // Generate sinc delayed by (N-1)/2
            for (i = 0; i < NumberOfTaps; i++)
            {
                if (i == M / 2.0) sinc[i] = 2.0 * CutOff;
                else
                {
                    n = (double)i - M / 2.0;
                    sinc[i] = Math.Sin(2.0 * PI * CutOff * n) / (PI * n);
                }
            }

            return sinc;
        }

        private double[] wBlackman()
        {
            double[] w;
            w = new double[NumberOfTaps];

            int i;
            double M = NumberOfTaps - 1;
            const double PI = 3.14159265358979323846;

            for (i = 0; i < NumberOfTaps; i++)
                w[i] = 0.42 - (0.5 * Math.Cos(2.0 * PI * (double)i / M)) +
                    (0.08 * Math.Cos(4.0 * PI * (double)i / M));

            return w;
        }

        private double[] wHanning()
        {
            double[] w;
            w = new double[NumberOfTaps];

            int i;
            double M = NumberOfTaps - 1;
            const double PI = 3.14159265358979323846;

            for (i = 0; i < NumberOfTaps; i++)
                w[i] = 0.5 * (1.0 - Math.Cos(2.0 * PI * (double)i / M));

            return w;
        }

        private double[] wHamming()
        {
            double[] w;
            w = new double[NumberOfTaps];

            int i;
            double M = NumberOfTaps - 1;
            const double PI = 3.14159265358979323846;

            for (i = 0; i < NumberOfTaps; i++)
                w[i] = 0.54 - (0.46 * Math.Cos(2.0 * PI * (double)i / M));

            return w;
        }


        //SAMPLE fir_circular(SAMPLE input, int NumberOfTaps, const SAMPLE h[], SAMPLE z[],
        //            int *p_BufferStart)         
        public double Filter(double input)
        {
            if (!On) return input;

            int ii;
            double accum;

            //input *= Gain;

            input = (input / 16384.0) * 3.14;

            // double sign;

            // sign = 1;// input > 0 ? 1.0 : -1.0;
            //input = Math.Abs(input);

            /* store input at the beginning of the delay line */
            DelayLine[BufferStart] = input;

            BufferStart++; BufferStart %= NumberOfTaps;

            /* calc FIR and shift data */
            accum = (double)0;
            for (ii = (NumberOfTaps - 1); ii >= 0; ii--)
            {
                accum += Coefficients[ii] * DelayLine[BufferStart];
                BufferStart++; BufferStart %= NumberOfTaps;

            }

            return (accum / Math.PI) * 16384.0;
        }


    }; // FirFilter
}


