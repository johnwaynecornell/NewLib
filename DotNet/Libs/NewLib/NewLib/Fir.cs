// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace NewLib
{
    public class FIR
	{
		public enum PassType {LPF, HPF, BPF, NOTCH};
		public enum WindowType {NONE, KAISER, SINC, HANNING, HAMMING, BLACKMAN,
			FLATTOP, BLACKMAN_HARRIS, BLACKMAN_NUTTALL, NUTTALL,
			KAISER_BESSEL, TRAPEZOID, GAUSS, SINE, TEST };

		public const double M_2PI = Math.PI * 2.0;
		public const double M_PI = Math.PI;

		public double[] FirCoeff;
		public double[] Reg;
		public int RegIndex = 0;

		public FIR()
		{
		}	


		public int _NumTaps;
		public PassType _passType;
		public double _omegaC;
		public double _bW;
		public WindowType _windowType;
		public double _winBeta;

		public int NumTaps;
		public PassType passType;
		public double omegaC;
		public double bW;
		public WindowType windowType;
		public double winBeta;

		public void Setup(int NumTaps, PassType PassType, double OmegaC, double BW, WindowType WindowType, double WinBeta)
		{
			if (Reg != null && NumTaps == this.Reg.Length && PassType == this.passType && OmegaC == this.omegaC && BW == this.bW && WindowType == this.windowType &&
				WinBeta == this.winBeta)
				return;

			this.NumTaps = NumTaps;
			this.passType = PassType;
			this.omegaC = OmegaC;
			this.bW = BW;
			this.windowType = WindowType;
			this.winBeta = WinBeta;
		}

		public virtual void Update()
		{
			if (NumTaps == _NumTaps && passType == _passType && omegaC == _omegaC && bW == _bW && windowType == _windowType && winBeta == _winBeta)
				return;

			this._NumTaps = NumTaps;
			this._passType = passType;
			this._omegaC = omegaC;
			this._bW = bW;
			this._windowType = windowType;
			this._winBeta = winBeta;

			//int NumTaps = FirCoeff.Length;

			if (FirCoeff == null || FirCoeff.Length != NumTaps) FirCoeff = new double[NumTaps];
			if (Reg == null || Reg.Length != NumTaps) {
				Reg = new double[NumTaps];
				RegIndex = 0;
			}

			int j;
			double Arg, OmegaLow, OmegaHigh;

			switch(passType)
			{
			case PassType.LPF:
				for(j=0; j<NumTaps; j++)
				{
					Arg = (double)j - (double)(NumTaps-1) / 2.0;
					FirCoeff[j] = omegaC * Sinc(omegaC * Arg * M_PI);
				}
				break;

			case PassType.HPF:
				if(NumTaps % 2 == 1) // Odd tap counts
				{
					for(j=0; j<NumTaps; j++)
					{
						Arg = (double)j - (double)(NumTaps-1) / 2.0;
						FirCoeff[j] = Sinc(Arg * M_PI) - omegaC * Sinc(omegaC * Arg * M_PI);
					}
				}

				else  // Even tap counts
				{
					for(j=0; j<NumTaps; j++)
					{
						Arg = (double)j - (double)(NumTaps-1) / 2.0;
						if(Arg == 0.0)FirCoeff[j] = 0.0;
						else FirCoeff[j] = Math.Cos(omegaC * Arg * M_PI) / M_PI / Arg  + Math.Cos(Arg * M_PI);
					}
				}
				break;

				case PassType.BPF:
				OmegaLow  = omegaC - bW/2.0;
				OmegaHigh = omegaC + bW/2.0;
				for(j=0; j<NumTaps; j++)
				{
					Arg = (double)j - (double)(NumTaps-1) / 2.0;
					if(Arg == 0.0)FirCoeff[j] = 0.0;
					else FirCoeff[j] =  ( Math.Cos(OmegaLow * Arg * M_PI) - Math.Cos(OmegaHigh * Arg * M_PI) ) / M_PI / Arg ;
				}
				break;

				case PassType.NOTCH:  // If NumTaps is even for Notch filters, the response at Pi is attenuated.
				OmegaLow  = omegaC - bW/2.0;
				OmegaHigh = omegaC + bW/2.0;
				for(j=0; j<NumTaps; j++)
				{
					Arg = (double)j - (double)(NumTaps-1) / 2.0;
					FirCoeff[j] =  Sinc(Arg * M_PI) - OmegaHigh * Sinc(OmegaHigh * Arg * M_PI) - OmegaLow * Sinc(OmegaLow * Arg * M_PI);
				}
				break;
			}

			// WindowData can be used to window data before an FFT. When used for FIR filters we set
			// Alpha = 0.0 to prevent a flat top on the window and 
			// set UnityGain = false to prevent the window gain from getting set to unity.
			WindowData(FirCoeff, windowType, 0.0, winBeta, false);

		}

		// This gets used with the Kaiser window.
		double Bessel(double x)
		{
			double Sum=0.0, XtoIpower;
			int i, j, Factorial;
			for(i=1; i<10; i++)
			{
				XtoIpower = Math.Pow(x/2.0, (double)i);
				Factorial = 1;
				for(j=1; j<=i; j++)Factorial *= j;
				Sum += Math.Pow(XtoIpower / (double)Factorial, 2.0);
			}
			return(1.0 + Sum);
		}

		//-----------------------------------------------------------------------------

		// This gets used with the Sinc window and various places in the BasicFIR function.
		double Sinc(double x)
		{
			if(x > -1.0E-5 && x < 1.0E-5)return(1.0);
			return(Math.Sin(x)/x);
		}

		void WindowData(double []Data, WindowType WindowType, double Alpha, double Beta, bool UnityGain)
		{
			int N = Data.Length;

			if(WindowType == WindowType.NONE) return;

			int j, M, TopWidth;
			double dM;
			double []WinCoeff;

			if(WindowType == WindowType.KAISER ||  WindowType == WindowType.FLATTOP )Alpha = 0.0;

			if(Alpha < 0.0)Alpha = 0.0;
			if(Alpha > 1.0)Alpha = 1.0;

			if(Beta < 0.0)Beta = 0.0;
			if(Beta > 10.0)Beta = 10.0;

			WinCoeff  = new double[N+2];
			/*if(WinCoeff == NULL)
			{
				ShowMessage("Failed to allocate memory in FFTFunctions::WindowFFTData() ");
				return;
			}*/

			TopWidth = (int)( Alpha * (double)N );
			if(TopWidth%2 != 0)TopWidth++;
			if(TopWidth > N)TopWidth = N;
			M = N - TopWidth;
			dM = M + 1;


			// Calculate the window for N/2 points, then fold the window over (at the bottom).
			// TopWidth points will be set to 1.
			if(WindowType == WindowType.KAISER)
			{
				double Arg;
				for(j=0; j<M; j++)
				{
					Arg = Beta * Math.Sqrt(1.0 - Math.Pow( ((double)(2*j+2) - dM) / dM, 2.0) );
					WinCoeff[j] = Bessel(Arg) / Bessel(Beta);
				}
			}

			else if(WindowType == WindowType.SINC)  // Lanczos
			{
				for(j=0; j<M; j++)WinCoeff[j] = Sinc((double)(2*j+1-M)/dM * M_PI );
				for(j=0; j<M; j++)WinCoeff[j] = Math.Pow(WinCoeff[j], Beta);
			}

			else if(WindowType == WindowType.SINE)  // Hanning if Beta = 2
			{
				for(j=0; j<M/2; j++)WinCoeff[j] = Math.Sin((double)(j+1) * M_PI / dM);
				for(j=0; j<M/2; j++)WinCoeff[j] = Math.Pow(WinCoeff[j], Beta);
			}

			else if(WindowType == WindowType.HANNING)
			{
				for(j=0; j<M/2; j++)WinCoeff[j] = 0.5 - 0.5 * Math.Cos((double)(j+1) * M_2PI / dM);
			}

			else if(WindowType == WindowType.HAMMING)
			{
				for(j=0; j<M/2; j++)
					WinCoeff[j] = 0.54 - 0.46 * Math.Cos((double)(j+1) * M_2PI / dM);
			}

			else if(WindowType == WindowType.BLACKMAN)
			{
				for(j=0; j<M/2; j++)
				{
					WinCoeff[j] = 0.42
						- 0.50 * Math.Cos((double)(j+1) * M_2PI / dM)
							+ 0.08 * Math.Cos((double)(j+1) * M_2PI * 2.0 / dM);
				}
			}


			// See: http://www.bth.se/fou/forskinfo.nsf/0/130c0940c5e7ffcdc1256f7f0065ac60/$file/ICOTA_2004_ttr_icl_mdh.pdf
			else if(WindowType == WindowType.FLATTOP)
			{
				for(j=0; j<=M/2; j++)
				{
					WinCoeff[j] = 1.0
						- 1.93293488969227 * Math.Cos((double)(j+1) * M_2PI / dM)
							+ 1.28349769674027 * Math.Cos((double)(j+1) * M_2PI * 2.0 / dM)
							- 0.38130801681619 * Math.Cos((double)(j+1) * M_2PI * 3.0 / dM)
							+ 0.02929730258511 * Math.Cos((double)(j+1) * M_2PI * 4.0 / dM);
				}
			}

			else if(WindowType == WindowType.BLACKMAN_HARRIS)
			{
				for(j=0; j<M/2; j++)
				{
					WinCoeff[j] = 0.35875
						- 0.48829 * Math.Cos((double)(j+1) * M_2PI / dM)
							+ 0.14128 * Math.Cos((double)(j+1) * M_2PI * 2.0 / dM)
							- 0.01168 * Math.Cos((double)(j+1) * M_2PI * 3.0 / dM);
				}
			}

			else if(WindowType == WindowType.BLACKMAN_NUTTALL)
			{
				for(j=0; j<M/2; j++)
				{
					WinCoeff[j] = 0.3535819
						- 0.4891775 * Math.Cos((double)(j+1) * M_2PI / dM)
							+ 0.1365995 * Math.Cos((double)(j+1) * M_2PI * 2.0 / dM)
							- 0.0106411 * Math.Cos((double)(j+1) * M_2PI * 3.0 / dM);
				}
			}

			else if(WindowType == WindowType.NUTTALL)
			{
				for(j=0; j<M/2; j++)
				{
					WinCoeff[j] = 0.355768
						- 0.487396 * Math.Cos((double)(j+1) * M_2PI / dM)
							+ 0.144232 * Math.Cos((double)(j+1) * M_2PI * 2.0 / dM)
							- 0.012604 * Math.Cos((double)(j+1) * M_2PI * 3.0 / dM);
				}
			}

			else if(WindowType == WindowType.KAISER_BESSEL)
			{
				for(j=0; j<=M/2; j++)
				{
					WinCoeff[j] = 0.402
						- 0.498 * Math.Cos(M_2PI * (double)(j+1) / dM)
							+ 0.098 * Math.Cos(2.0 * M_2PI * (double)(j+1) / dM)
							+ 0.001 * Math.Cos(3.0 * M_2PI * (double)(j+1) / dM);
				}
			}

			else if(WindowType == WindowType.TRAPEZOID) // Rectangle for Alpha = 1  Triangle for Alpha = 0
			{
				int K = M/2;
				if(M%2 == 1)K++;
				for(j=0; j<K; j++)WinCoeff[j] = (double)(j+1) / (double)K;
			}


			// This definition is from http://en.wikipedia.org/wiki/Window_function (Gauss Generalized normal window)
			// We set their p = 2, and use Alpha in the numerator, instead of Sigma in the denominator, as most others do.
			// Alpha = 2.718 puts the Gauss window response midway between the Hanning and the Flattop (basically what we want).
			// It also gives the same BW as the Gauss window used in the HP 89410A Vector Signal Analyzer.
			// Alpha = 1.8 puts it quite close to the Hanning.
			else if(WindowType == WindowType.GAUSS)
			{
				for(j=0; j<M/2; j++)
				{
					WinCoeff[j] = ((double)(j+1) - dM/2.0) / (dM/2.0) * 2.7183;
					WinCoeff[j] *= WinCoeff[j];
					WinCoeff[j] = Math.Exp(-WinCoeff[j]);
				}
			}
			/*
			else // Error.
			{
				ShowMessage("Incorrect window type in WindowFFTData");
				delete[] WinCoeff;
				return;
			}
			*/
			// Fold the coefficients over.
			for(j=0; j<M/2; j++)WinCoeff[N-j-1] = WinCoeff[j];

			// This is the flat top if Alpha > 0. Cannot be applied to a Kaiser or Flat Top.
			if(WindowType != WindowType.KAISER &&  WindowType != WindowType.FLATTOP)
			{
				for(j=M/2; j<N-M/2; j++)WinCoeff[j] = 1.0;
			}

			// This will set the gain of the window to 1. Only the Flattop window has unity gain by design. 
			if(UnityGain)
			{
				double Sum = 0.0;
				for(j=0; j<N; j++)Sum += WinCoeff[j];
				Sum /= (double)N;
				if(Sum != 0.0)for(j=0; j<N; j++)WinCoeff[j] /= Sum;
			}

			// Apply the window to the data.
			for(j=0; j<N; j++)Data[j] *= WinCoeff[j];

			//delete[] WinCoeff;

		}

		public double proc(double inp)
		{
			RegIndex ++;
			RegIndex %= Reg.Length;

			Reg [RegIndex] = inp;

			double y = 0.0;

			for (int i=0; i<FirCoeff.Length; i++) {
				int x = RegIndex - i;
				while (x<0)
					x += Reg.Length;

				y += FirCoeff [i] * Reg [x];
			}

			return y;
		}
	}
}