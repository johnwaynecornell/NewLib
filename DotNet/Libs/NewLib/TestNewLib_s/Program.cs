// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using CrystalCatalystLibrary.net;
using NewLib;
using Lightning;

namespace TestNewLib_s
{
	class Program
	{
		[STAThread]
		public static void Main(string[] args)
		{
			// Initialize threading batch for parallel operations in NewLib
			_Threading.Batch.batch = new _Threading.Batch(Environment.ProcessorCount);

			Application.Init(args);
			MainWindow win = new MainWindow();

			win.wnd.Show(true);
			Application.Run();
			
			_Threading.Batch.batch.Exit();
		}
	}
}
