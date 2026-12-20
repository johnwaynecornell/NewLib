// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.IO;
using Lightning;

namespace NewLib
{
    [Serializable]
    public class PathAdapter
    {
        [Serializable]
        public struct dPathEntry
        {
            public enum EType
            {
                Line = 0,
                Circle = 1,
                BezierBegin = 16384,
                BezierControl = 16385,
                BezierEnd = 16386,
            }
            
            public Pnt2D_d A;
            public Pnt2D_d B;

            public double r;

            public EType type;
            
            public bool invert;

            public IntPtr data;

            public dPathEntry(Pnt2D_d A, Pnt2D_d B, double r, bool point, bool invert, IntPtr data)
            {
                this.A = A;
                this.B = B;
                this.r = r;
                this.type = point ? EType.Circle : EType.Line;
                this.invert = invert;
                this.data = data;
            }
            
            public dPathEntry(Pnt2D_d A, Pnt2D_d B, double r, EType type, bool invert, IntPtr data)
            {
                this.A = A;
                this.B = B;
                this.r = r;
                this.type = type;
                this.invert = invert;
                this.data = data;
            }

        };
        [Serializable]
        public struct dpdata
        {
            public double mv;
            public double x;
            public double _x;
            public double _y;
            public int i;
        };
        
        public Vec2D_d last;
        public Mat2D_d inputMatrix;
        public Mat2D_d outputMatrix;

        public int pathMax;
        public int pathIndex;
        public dPathEntry [] path;

        int _preservePath;

        public PathAdapter()
        {
            ClearPath();
            inputMatrix = Mat2D_d.Identity;
            outputMatrix = Mat2D_d.Identity;

            pathMax = 1024;
            path = new dPathEntry[pathMax];

            last =  new Pnt2D_d(0,0);
        }

        struct expandEntry
        {
            public Pnt2D_d A;
            public double Index;

            public expandEntry(Pnt2D_d A, double Index)
            {
                this.A = A;
                this.Index = Index;
            }
        }

        public PathAdapter Expand(double detail)
        {
            if (!containsCurve) return this;
            
            PathAdapter R = new PathAdapter();
            R.inputMatrix = Mat2D_d.Identity;
            R.outputMatrix = outputMatrix;

            Mat2D_d reverse_output = outputMatrix.Inverse();

            List<Pnt2D_d> curve = null;
            
            for (int _i = 0; _i < pathIndex; _i++)
            {
                dPathEntry E = path[_i];
                if (E.type < dPathEntry.EType.BezierBegin)
                {
                    if (curve != null) throw new Exception("malformed path data");
                    R.AboutToAdd();
                    R.path[R.pathIndex] = E;
                    R.pathIndex++;
                } else if (E.type == dPathEntry.EType.BezierBegin)
                {
                    curve = new List<Pnt2D_d>();
                    curve.Add(E.A);
                } else if (E.type == dPathEntry.EType.BezierControl)
                {
                    curve.Add(E.A);
                } else if (E.type == dPathEntry.EType.BezierEnd)
                {
                    curve.Add(E.A);
                    Pnt2D_d[] points = curve.ToArray();

                    int eIndex = 0;
                    List<expandEntry> e = new List<expandEntry>();
                    
                    e.Insert(0, new expandEntry(outputMatrix * Pnt2D_d.bezier(points, 0.0), 0.0));
                    e.Insert(1, new expandEntry(outputMatrix * Pnt2D_d.bezier(points, 1.0), 1.0));

                    while (eIndex < e.Count - 1)
                    {
                        double d = (e[eIndex].A - e[eIndex + 1].A).length;
                        if (d > detail)
                        {
                            double q = (e[eIndex].Index + e[eIndex + 1].Index) / 2.0;
                            
                            e.Insert(eIndex+1, new expandEntry(outputMatrix *Pnt2D_d.bezier(points, q), q));
                        }
                        else eIndex++;
                    }
                    
                    R.MoveTo(reverse_output * e[0].A);
                    int i;
                    
                    for (i=1; i<e.Count; i++) R.LineTo(reverse_output * e[i].A);
                    curve = null;
                }
            }
            R.inputMatrix = inputMatrix;
            return R;
        }
        
        public  PathAdapter(PrimativeIO IO)
        {
            PathAdapter Q = this;
            ulong ver = (ulong) IO.Read(typeof(ulong));
            if (ver == 0)
            {
                Q.inputMatrix = (NewLib.Mat2D_d)IO.Read(typeof(NewLib.Mat2D_d));
                Q.last = (NewLib.Vec2D_d)IO.Read(typeof(NewLib.Vec2D_d));
                Q.outputMatrix = (NewLib.Mat2D_d)IO.Read(typeof(NewLib.Mat2D_d));
                Q.path = (NewLib.PathAdapter.dPathEntry[])IO.Read(typeof(NewLib.PathAdapter.dPathEntry[]));
                Q.pathIndex = (System.Int32)IO.Read(typeof(System.Int32));
                Q.pathMax = (System.Int32)IO.Read(typeof(System.Int32));
            } else if (ver == 1)
            {
                Q.inputMatrix = (NewLib.Mat2D_d)IO.Read(typeof(NewLib.Mat2D_d));
                Q.last = (NewLib.Vec2D_d)IO.Read(typeof(NewLib.Vec2D_d));
                Q.outputMatrix = (NewLib.Mat2D_d)IO.Read(typeof(NewLib.Mat2D_d));
                Q.path = (NewLib.PathAdapter.dPathEntry[])IO.Read(typeof(NewLib.PathAdapter.dPathEntry[]));
                Q.pathIndex = (System.Int32)IO.Read(typeof(System.Int32));
                Q.pathMax = (System.Int32)IO.Read(typeof(System.Int32));
                
                Q.containsCurve = (bool)IO.Read(typeof(bool));
            } else throw new IOException("PathAdapter.Load : unrecognized version");

        }
        
        public void Save(PrimativeIO IO)
        {
            PathAdapter Q = this;

            IO.Write((ulong)1);
            IO.Write(Q.inputMatrix);
            IO.Write(Q.last);
            IO.Write(Q.outputMatrix);
            IO.Write(Q.path);
            IO.Write(Q.pathIndex);
            IO.Write(Q.pathMax);
            IO.Write(Q.containsCurve);
        }

        public void ClearPath()
        {
            _preservePath = 0;
            pathIndex = 0;

            last =  new Pnt2D_d(0,0);
        }

        public void MoveTo(Pnt2D_d A)
        {
            A = inputMatrix * A;
            last = A;
        }
        

        public void AboutToAdd()
        {
            if (pathIndex >= pathMax)
            {
                int newSize = pathMax;

                while (pathIndex >= newSize) newSize += 1024;
                
                dPathEntry [] _path = new dPathEntry[newSize];

                for (int i = 0; i < pathIndex; i++)
                {
                    _path[i] = path[i];
                }

                pathMax = newSize;
                path = _path;
            }
        }

        public void Circle(double r, bool Invert)
        {
            AboutToAdd();
            //System.Diagnostics.Debug.Assert(pathIndex < pathMax);

            path[pathIndex] = new dPathEntry(
                last, last, r, true, Invert, IntPtr.Zero);
            
            pathIndex++;

        }

        public void Circle(Pnt2D_d A, double r, bool Invert)
        {
            A = inputMatrix * A;

            AboutToAdd();
            
            path[pathIndex] = new dPathEntry (A, A, r, true, Invert, IntPtr.Zero);
        
            pathIndex++;

            last = A;
        }

        public void Line(Pnt2D_d A, Pnt2D_d B)
        {
            A = inputMatrix * A;
            B = inputMatrix * B;

            AboutToAdd();
            
            path[pathIndex] = new dPathEntry(A, B, 0, false, false, IntPtr.Zero);
            pathIndex++;

            last = B;

        }

        public void LineTo(Pnt2D_d A)
        {
            A = inputMatrix * A;

            AboutToAdd();
            path[pathIndex] = new dPathEntry(
                last, A, 0, false, false, IntPtr.Zero);
            pathIndex++;

            last = A;
        }

        public void BezierBegin()
        {
            AboutToAdd();
            path[pathIndex] = new dPathEntry(
                last, last, 0, dPathEntry.EType.BezierBegin, false, IntPtr.Zero);
            pathIndex++;

            containsCurve = true;

        }
        
        public void BezierBegin(Pnt2D_d A)
        {
            A = inputMatrix * A;
            
            AboutToAdd();
            path[pathIndex] = new dPathEntry(
                A, A, 0, dPathEntry.EType.BezierBegin, false, IntPtr.Zero);
            pathIndex++;
            containsCurve = true;
            
            last = A;
        }
        
        public void BezierControl(Pnt2D_d A)
        {
            A = inputMatrix * A;
            
            AboutToAdd();
            path[pathIndex] = new dPathEntry(
                A, A, 0, dPathEntry.EType.BezierControl, false, IntPtr.Zero);
            pathIndex++;
        }
        
        public void BezierEnd(Pnt2D_d A)
        {
            A = inputMatrix * A;
            
            AboutToAdd();
            path[pathIndex] = new dPathEntry(
                A, A, 0, dPathEntry.EType.BezierEnd, false, IntPtr.Zero);
            pathIndex++;
            
            last = A;
        }

        public void Bezier(Pnt2D_d[] points)
        {
            int i;
            
            BezierBegin(points[0]);

            for (i = 1; i < points.Length - 1; i++)
            {
                BezierControl(points[i]);
            }
            
            BezierEnd(points[i]);
        }
        
        void pathApply(double v, double _x, ref dpdata d, int i, double __x, double __y)
        {
            if (Math.Abs(Math.Abs(v) - Math.Abs(d.mv)) < .00001)
            {
                if (Math.Abs(_x) < Math.Abs(d.x))
                {
                    {
                        d.mv = v;
                        d.i = i;
                        d.x = _x;
                        d._x = __x;
                        d._y = __y;
                    }
                }
            }
            else if (Math.Abs(v) < Math.Abs(d.mv))
            {
                d.mv = v;
                d.i = i;
                d.x = _x;
                d._x = __x;
                d._y = __y;
            }
        }

        public delegate void OutlineDelegate(int I, Pnt2D_d A, Pnt2D_d B);

        public void Outline(OutlineDelegate del)
        {
            for (int i = 0; i < pathIndex; i++)
            {
                dPathEntry pe = path[i];

                Pnt2D_d A = outputMatrix * pe.A;
                Pnt2D_d B = outputMatrix * pe.B;

                if (pe.type == dPathEntry.EType.Line)
                {
                    del(i, A, B);
                    
                }
                else if (pe.type == dPathEntry.EType.Circle)
                {
                    double x1 = A.x;
                    double y1 = A.y;
                    
                    double r = (outputMatrix * new Vec2D_d(pe.r, pe.r)).length;

                    Pnt2D_d a = new Pnt2D_d(), b;
                    
                    for (double Th = 0.0; Th < Math.PI * 2; Th += Math.PI * 2.0 / 16.0)
                    {
                        b = new Pnt2D_d(x1+Math.Cos(Th) * r, y1 + Math.Sin(Th)*r);

                        if (Th != 0) del(i, a, b);
                        a = b;
                    }
                }

            }

        }

        public bool containsCurve = false;

        public dpdata Nearest(Pnt2D_d interest)
        {
            double x = interest.x;
            double y = interest.y;

            dpdata d = new dpdata();
            d.mv = Double.PositiveInfinity;
            d.i = -1;
            
            for (int i = 0; i < pathIndex; i++)
            {
                dPathEntry pe = path[i];

                Pnt2D_d A = outputMatrix * pe.A;
                Pnt2D_d B = outputMatrix * pe.B;

                if (pe.type == dPathEntry.EType.Line)
                {
                    double x1 = A.x;
                    double y1 = A.y;

                    double xd = B.x - x1;
                    double yd = B.y - y1;

                    double th = -Math.Atan2(yd, xd);

                    if (th < 0) th += Math.PI * 2;

                    double cs = Math.Cos(th);
                    double sn = Math.Sin(th);
                    
                    double _sqrt = Math.Sqrt(xd * xd + yd * yd);

                    double xx = x - x1;
                    double yy = y - y1;
                    
                    {
                    
                        double __x = xx * cs - yy * sn;
                        double __y = yy * cs + xx * sn;

                        double _x = __x;
                        double _y = __y;

                        if ((_x >= 0) && (_x <= _sqrt))
                        {
                            _x = 0;
                        }
                        else if (_x < 0)
                        {
                            _x = _x;
                        }
                        else if (_x > _sqrt)
                        {
                            _x -= _sqrt;
                        }

                        double v = (_x == 0) ? Math.Abs(_y) : Math.Sqrt(_x * _x + _y * _y);

                        if (_y < 0) v *= -1;
                        
                        if (_x < 0) __x = 0;
                        if (_x > 0) __x = _sqrt;

                        pathApply(v, _x, ref d, i, __x, __y);
                    }
                }
                else
                {
                    double x1 = A.x;
                    double y1 = A.y;

                    double xx = x - x1;
                    double yy = y - y1;

                    double r = (outputMatrix * new Vec2D_d(pe.r, pe.r)).length;

                    double v = (r - Math.Sqrt(xx * xx + yy * yy)) * (pe.invert ? -1 : 1);

                    double _x = 0.0;

                    pathApply(v, _x, ref d, i, 0, 0);
                }

            }

            return d;
        }
        
        public void Nearest(Pnt2D_d interest, out int I,out double X, out double _v)
        {

            dpdata d = Nearest(interest);
            
            I = d.i;
            X = d._x;
            _v = d.mv;

        }

        public dpdata[,] Compute(int Width, int Height)
        {
            dpdata[,] ret = new dpdata[Height,Width];
            
            _Threading.Batch.Distribute((long low, long high, _Threading.Batch.Entry entry, object? dta) =>
            {
                for (int y = (int) low; y < high; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        ret[y, x] = Nearest(new Pnt2D_d(x, y));
                    }
                }

                return null;
            }, 0, Height, null);

            return ret;
        }
        
        public void BoundingBox(out Pnt2D_d topLeft, out Pnt2D_d bottomRight)
        {
            topLeft.x = topLeft.y = double.PositiveInfinity;
            bottomRight.x = bottomRight.y = -double.PositiveInfinity;

            for (int i = 0; i < pathIndex; i++)
            {
                dPathEntry pe = path [i];

                double x1, y1, x2, y2;
                
                if (pe.type == dPathEntry.EType.Line)
                {
                    x1 = pe.A.x;
                    y1 = pe.A.y;

                    x2 = pe.B.x;
                    y2 = pe.B.y;
                }
                else
                {
                    x1 = pe.A.x - pe.r;
                    y1 = pe.A.y - pe.r;

                    x2 = pe.A.x + pe.r;
                    y2 = pe.A.y + pe.r;
                }
                
                if (x1 < topLeft.x) topLeft.x = x1;
                if (x1 > bottomRight.x) bottomRight.x = x1;

                if (y1 < topLeft.y) topLeft.y = y1;
                if (y1 > bottomRight.y) bottomRight.y = y1;

                if (x2 < topLeft.x) topLeft.x = x2;
                if (x2 > bottomRight.x) bottomRight.x = x2;

                if (y2 < topLeft.y) topLeft.y = y2;
                if (y2 > bottomRight.y) bottomRight.y = y2;
            }
        }

    }
}