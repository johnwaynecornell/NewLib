// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using Lightning;

namespace NewLib
{
    public class Spline_Vec3D_d
    {
        private List<Pair<double, double>> _x, _y, _z, _w;
        
        public Spline x, y, z, w;

        public Spline_Vec3D_d()
        {
            _x = new List<Pair<double, double>>();
            _y = new List<Pair<double, double>>();
            _z = new List<Pair<double, double>>();
            _w = new List<Pair<double, double>>();
        }

        public void Add(double x, Vec3D_d q)
        { 
            _x.Add(new Pair<double, double>(x, q.x));
            _y.Add(new Pair<double, double>(x, q.y));
            _z.Add(new Pair<double, double>(x, q.z));
            _w.Add(new Pair<double, double>(x, q.w));
        }

        public void Sort()
        {
            Comparison<Pair<double, double>> comparison = (pair, pair1) =>
            {
                if (pair.a < pair1.a) return -1;
                if (pair.a > pair1.a) return 1;
                return 0;
            };
            
            _x.Sort(comparison);
            _y.Sort(comparison);
            _z.Sort(comparison);
            _w.Sort(comparison);
        }

        public void Complete()
        {
            x = new Spline(_x);
            y = new Spline(_y);
            z = new Spline(_z);
            w = new Spline(_w);
        }

        public Vec3D_d Interpolate(double x)
        {
            return new Vec3D_d(this.x.Interpolate(x),
                this.y.Interpolate(x),
                this.z.Interpolate(x),
                this.w.Interpolate(x));
        }
    }
}