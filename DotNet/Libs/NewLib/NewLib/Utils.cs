// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Reflection;

namespace NewLib
{
    public class Utils
    {
        public static String SecondsToHMS(double Time)
        {
            int M = (int) (Time / 60);
            Time -= M * 60;

            int H = (int) (M / 60);
            M -= H * 60;

            int D = (int) (H / 24);
            H -= D * 24;

            return String.Format("{0:00}:{1:00}:{2:00}:{3:00.000000}", D, H, M, Time);
        }
        
        public static String CallerPath => Path.GetDirectoryName(Assembly.GetCallingAssembly().Location);
        public static String CallerPathName => Path.GetFileName(Assembly.GetCallingAssembly().Location);
    }
}