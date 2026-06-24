// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

using CrystalCatalystLibrary.net;
using NewLib;

namespace testGLInterop
{
    class MainClass
    {
        [STAThread]
        public static void Main (string[] args)
        {
            Vec3D_d t = new Vec3D_d(1,1,1);

            t = GeoOps.rotationToZ(t) * t;
			
			
            Application.Init (args);
            MainWindow win = new MainWindow ();
            win.wnd.Show (true);
            
            Application.Run ();
        }
    }
}