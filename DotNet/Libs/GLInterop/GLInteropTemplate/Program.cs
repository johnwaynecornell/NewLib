// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using CrystalCatalystLibrary.net;
using NewLib;

namespace GLInteropTemplate
{
	class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            Application.Init(args);
            MainWindow win = new MainWindow();
            win.wnd.Show(true);
            Application.Run();
        }
    }
}
