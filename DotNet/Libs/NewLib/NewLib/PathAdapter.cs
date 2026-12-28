// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Lightning;

namespace NewLib
{
    [Serializable]
    public partial class PathAdapter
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

        public PathAdapter() : this(1024) { }

        private PathAdapter(int capacity)
        {
            ClearPath();
            inputMatrix = Mat2D_d.Identity;
            outputMatrix = Mat2D_d.Identity;

            pathMax = capacity;
            path = new dPathEntry[pathMax];

            last =  new Pnt2D_d(0,0);
        }

        /// <summary>
        /// Replaces curves with directed line segments. Detail is measured in output
        /// coordinates and bounds both each curve chord and the control hull's
        /// distance from that chord. Straight primitives are retained unchanged.
        /// </summary>
        /// <remarks>Returns this when no curves exist. Changing outputMatrix after
        /// expansion can invalidate the approximation tolerance.</remarks>
        public PathAdapter Expand(double detail) => Expand(detail, detail);

        /// <summary>Expand curves using a finite-chord control-hull tolerance in
        /// output coordinates, optionally with a separate maximum chord length.
        /// Null removes the length constraint. Existing lines and circles are unchanged.</summary>
        /// <remarks>For finite affine geometry the curve and chord are within detail
        /// of one another (in unsigned distance, subject to numerical precision).
        /// Direction, nearest index and local coordinates can differ between approximations.
        /// Returns this for expanded geometry; set final output scale before expansion.</remarks>
        public PathAdapter Expand(double detail, double? maxSegmentLength) =>
            Expand(detail, maxSegmentLength, int.MaxValue);

        /// <summary>As above, with a caller-supplied total output primitive budget.
        /// Throws rather than returning partial geometry when the budget is exceeded.</summary>
        public PathAdapter Expand(double detail, double? maxSegmentLength, int maximumPrimitives)
        {
            if (!double.IsFinite(detail) || detail <= 0)
                throw new ArgumentOutOfRangeException(nameof(detail));
            if (maxSegmentLength is double max && (!double.IsFinite(max) || max <= 0))
                throw new ArgumentOutOfRangeException(nameof(maxSegmentLength));
            if (maximumPrimitives <= 0)
                throw new ArgumentOutOfRangeException(nameof(maximumPrimitives));
            if (IsExpanded)
            {
                if (pathIndex > maximumPrimitives) throw new InvalidOperationException("Expansion primitive limit exceeded.");
                return this;
            }

            PathAdapter result = new PathAdapter { outputMatrix = outputMatrix,
                inputMatrix = inputMatrix, last = last };
            List<Pnt2D_d>? curve = null;
            for (int i = 0; i < pathIndex; i++)
            {
                var entry = path[i];
                switch (entry.type)
                {
                    case dPathEntry.EType.Line:
                    case dPathEntry.EType.Circle:
                        if (curve != null) throw new InvalidOperationException("Malformed curve.");
                        CheckBudget();
                        result.AboutToAdd();
                        result.path[result.pathIndex++] = entry;
                        break;
                    case dPathEntry.EType.BezierBegin:
                        if (curve != null) throw new InvalidOperationException("Malformed curve.");
                        curve = new List<Pnt2D_d> { entry.A };
                        break;
                    case dPathEntry.EType.BezierControl:
                    case dPathEntry.EType.BezierEnd:
                        if (curve == null) throw new InvalidOperationException("Malformed curve.");
                        curve.Add(entry.A);
                        if (entry.type == dPathEntry.EType.BezierEnd)
                        {
                            int budget = 1 << 20;
                            ExpandCurve(curve.ToArray(), 0, ref budget);
                            curve = null;
                        }
                        break;
                    default:
                        throw new InvalidOperationException("Unknown path primitive.");
                }
            }
            if (curve != null) throw new InvalidOperationException("Unterminated curve.");
            return result;

            void CheckBudget()
            {
                if (result.pathIndex >= maximumPrimitives)
                    throw new InvalidOperationException("Expansion primitive limit exceeded.");
            }

            void ExpandCurve(Pnt2D_d[] points, int depth, ref int budget)
            {
                var a = outputMatrix * points[0];
                var b = outputMatrix * points[^1];
                double dx = b.x - a.x, dy = b.y - a.y;
                double length = Math.Sqrt(dx * dx + dy * dy);
                if (!double.IsFinite(length))
                    throw new InvalidOperationException("Non-finite curve geometry.");
                bool flat = !maxSegmentLength.HasValue || length <= maxSegmentLength.Value;
                for (int i = 1; i < points.Length - 1; i++)
                {
                    var p = outputMatrix * points[i];
                    double x = p.x - a.x, y = p.y - a.y;
                    if (!double.IsFinite(x) || !double.IsFinite(y))
                        throw new InvalidOperationException("Non-finite curve geometry.");
                    // Distance to the finite segment, not its infinite supporting line.
                    double along = length == 0 ? 0 :
                        Math.Clamp(x * (dx / length) + y * (dy / length), 0, length);
                    double ex = length == 0 ? x : x - along * (dx / length);
                    double ey = length == 0 ? y : y - along * (dy / length);
                    flat &= Math.Sqrt(ex * ex + ey * ey) <= detail;
                }
                if (flat)
                {
                    if (--budget < 0) throw new InvalidOperationException("Curve expansion segment limit exceeded.");
                    CheckBudget();
                    result.AboutToAdd();
                    result.path[result.pathIndex++] = new dPathEntry(points[0], points[^1],
                        0, false, false, IntPtr.Zero);
                    return;
                }
                if (depth >= 24) throw new InvalidOperationException("Curve expansion depth limit exceeded.");

                // de Casteljau subdivision in storage coordinates. No inverse matrix
                // is needed, including for singular output transforms.
                int n = points.Length;
                var left = new Pnt2D_d[n];
                var right = new Pnt2D_d[n];
                left[0] = points[0];
                right[n - 1] = points[n - 1];
                for (int k = 1; k < n; k++)
                {
                    for (int j = 0; j < n - k; j++)
                        points[j] = new Pnt2D_d(points[j].x * .5 + points[j + 1].x * .5,
                            points[j].y * .5 + points[j + 1].y * .5);
                    left[k] = points[0];
                    right[n - k - 1] = points[n - k - 1];
                }
                ExpandCurve(left, depth + 1, ref budget);
                ExpandCurve(right, depth + 1, ref budget);
            }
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
                for (int i = 0; i < Q.pathIndex; i++)
                    Q.containsCurve |= Q.path[i].type >= dPathEntry.EType.BezierBegin;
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
            containsCurve = false;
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
                int newSize = Math.Max(1024, checked(pathMax * 2));

                while (pathIndex >= newSize) newSize = checked(newSize * 2);
                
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
            containsCurve = true;
        }
        
        public void BezierEnd(Pnt2D_d A)
        {
            A = inputMatrix * A;
            
            AboutToAdd();
            path[pathIndex] = new dPathEntry(
                A, A, 0, dPathEntry.EType.BezierEnd, false, IntPtr.Zero);
            pathIndex++;
            containsCurve = true;
            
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
        
        static void pathApply(double v, double _x, ref dpdata d, int i, double __x, double __y)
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

        /// <summary>Whether this path has no unexpanded Bézier records.
        /// Empty, line-only and circle-only paths are already expanded.
        /// This does not certify the tolerance after an output transform change.</summary>
        public bool IsExpanded => !containsCurve;

        private void RequireExpanded()
        {
            if (!IsExpanded)
                throw new InvalidOperationException(
                    "Path contains unexpanded Bézier curves. Call Expand(detail) and use the returned PathAdapter.");
        }

        // Immutable per-scan geometry. Prepare once for a field, rather than
        // transforming each primitive and evaluating its angle for every pixel.
        private readonly struct PreparedPrimitive
        {
            readonly double x, y, cs, sn, length, radius;
            readonly bool line, invert;
            public readonly double MinX, MinY, MaxX, MaxY;

            public PreparedPrimitive(dPathEntry entry, Mat2D_d matrix)
            {
                var a = matrix * entry.A;
                x = a.x; y = a.y;
                line = entry.type == dPathEntry.EType.Line;
                invert = entry.invert;
                cs = sn = length = radius = 0;
                if (line)
                {
                    var b = matrix * entry.B;
                    double xd = b.x - x, yd = b.y - y;
                    double th = -Math.Atan2(yd, xd);
                    if (th < 0) th += Math.PI * 2;
                    cs = Math.Cos(th);
                    sn = Math.Sin(th);
                    length = Math.Sqrt(xd * xd + yd * yd);
                    MinX = Math.Min(x,b.x); MinY = Math.Min(y,b.y);
                    MaxX = Math.Max(x,b.x); MaxY = Math.Max(y,b.y);
                }
                else
                {
                    radius = (matrix * new Vec2D_d(entry.r, entry.r)).length;
                    MinX=x-radius; MinY=y-radius; MaxX=x+radius; MaxY=y+radius;
                }
            }

            public void Apply(double px, double py, ref dpdata d, int i)
            {
                double xx = px - x, yy = py - y;
                if (line)
                {
                    // Preserve the original rotation, endpoint and tie semantics.
                    double localX = xx * cs - yy * sn;
                    double localY = yy * cs + xx * sn;
                    double overshoot = localX;
                    if (overshoot >= 0 && overshoot <= length)
                        overshoot = 0;
                    else if (overshoot > length)
                        overshoot -= length;

                    double v = overshoot == 0 ? Math.Abs(localY) :
                        Math.Sqrt(overshoot * overshoot + localY * localY);
                    if (localY < 0) v *= -1;
                    if (overshoot < 0) localX = 0;
                    if (overshoot > 0) localX = length;
                    pathApply(v, overshoot, ref d, i, localX, localY);
                }
                else
                {
                    double v = (radius - Math.Sqrt(xx * xx + yy * yy)) * (invert ? -1 : 1);
                    pathApply(v, 0, ref d, i, 0, 0);
                }
            }
        }

        static dpdata EmptyNearest() => new dpdata { mv = double.PositiveInfinity, i = -1 };

        /// <summary>Nearest directed primitive. Expand Béziers before querying.
        /// The sign is local to the winning edge, not a fill-rule classification.</summary>
        public dpdata Nearest(Pnt2D_d interest)
        {
            RequireExpanded();
            var d = EmptyNearest();
            for (int i = 0; i < pathIndex; i++)
                new PreparedPrimitive(path[i], outputMatrix).Apply(interest.x, interest.y, ref d, i);
            return d;
        }

        public void Nearest(Pnt2D_d interest, out int I,out double X, out double _v)
        {

            dpdata d = Nearest(interest);
            
            I = d.i;
            X = d._x;
            _v = d.mv;

        }

        // Consecutive groups preserve original candidate order, including the
        // historical near-tie preference. A group can be skipped only if its
        // entire bounding rectangle is farther than the current winner.
        private readonly record struct DistanceGroup(int Start, int End,
            double Left, double Top, double Right, double Bottom)
        {
            public bool Outside(double x, double y, double distance)
            {
                // Conservative allowance for roundoff in the prepared rotation.
                double scale = Math.Max(Math.Max(Math.Abs(x), Math.Abs(y)),
                    Math.Max(Math.Max(Math.Abs(Left), Math.Abs(Right)),
                        Math.Max(Math.Abs(Top), Math.Abs(Bottom))));
                double limit = Math.Abs(distance) + .00001 + scale * 1e-10;
                return Left-x>limit || x-Right>limit || Top-y>limit || y-Bottom>limit;
            }
        }

        /// <summary>Compute directed distances on an integer output-coordinate grid
        /// without retaining the other nearest-primitive metadata. Consecutive
        /// primitive groups conservatively reject distant candidates.</summary>
        public double[,] ComputeDistances(int width, int height, int originX = 0, int originY = 0)
        {
            return ComputeDistancesCore(width,height,originX,originY,false,out _);
        }

        /// <summary>Optional candidate counts. Collect in a separate diagnostic run
        /// rather than using its timing as normal scan performance.</summary>
        public readonly record struct DistanceScanStatistics(long GroupsConsidered,long GroupsRejected,long PrimitivesEvaluated)
        {
            public static DistanceScanStatistics operator +(DistanceScanStatistics a,DistanceScanStatistics b) =>
                new(a.GroupsConsidered+b.GroupsConsidered,a.GroupsRejected+b.GroupsRejected,
                    a.PrimitivesEvaluated+b.PrimitivesEvaluated);
        }

        public double[,] ComputeDistances(int width,int height,int originX,int originY,out DistanceScanStatistics statistics) =>
            ComputeDistancesCore(width,height,originX,originY,true,out statistics);

        private double[,] ComputeDistancesCore(int width,int height,int originX,int originY,
            bool instrument,out DistanceScanStatistics statistics)
        {
            RequireExpanded();
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            var result = new double[height, width];
            var prepared = new PreparedPrimitive[pathIndex];
            for (int i = 0; i < prepared.Length; i++)
                prepared[i] = new PreparedPrimitive(path[i], outputMatrix);
            const int groupSize = 24;
            var groups = new DistanceGroup[(prepared.Length + groupSize - 1) / groupSize];
            for (int g=0; g<groups.Length; g++)
            {
                int start=g*groupSize, end=Math.Min(start+groupSize,prepared.Length);
                double left=double.PositiveInfinity,top=double.PositiveInfinity,
                    right=double.NegativeInfinity,bottom=double.NegativeInfinity;
                for(int i=start;i<end;i++)
                {
                    left=Math.Min(left,prepared[i].MinX);top=Math.Min(top,prepared[i].MinY);
                    right=Math.Max(right,prepared[i].MaxX);bottom=Math.Max(bottom,prepared[i].MaxY);
                }
                groups[g]=new(start,end,left,top,right,bottom);
            }
            long considered=0,rejected=0,evaluated=0;
            _Threading.Batch.Distribute((long low, long high, _Threading.Batch.Entry entry, object? dta) =>
            {
                if(instrument)
                {
                    long localConsidered=0,localRejected=0,localEvaluated=0;
                    for(int y=(int)low;y<high;y++)
                        for(int x=0;x<width;x++)
                        {
                            double px=(double)originX+x,py=(double)originY+y;
                            var d=EmptyNearest();
                            foreach(var group in groups)
                            {
                                localConsidered++;
                                if(group.Outside(px,py,d.mv)){localRejected++;continue;}
                                localEvaluated+=group.End-group.Start;
                                for(int i=group.Start;i<group.End;i++)
                                    prepared[i].Apply(px,py,ref d,i);
                            }
                            result[y,x]=d.mv;
                        }
                    // One aggregation per Lightning slice, never per candidate.
                    Interlocked.Add(ref considered,localConsidered);
                    Interlocked.Add(ref rejected,localRejected);
                    Interlocked.Add(ref evaluated,localEvaluated);
                }
                else
                {
                    for (int y = (int)low; y < high; y++)
                        for (int x = 0; x < width; x++)
                        {
                            double px=(double)originX+x,py=(double)originY+y;
                            var d = EmptyNearest();
                            foreach(var group in groups)
                            {
                                if(group.Outside(px,py,d.mv))continue;
                                for(int i=group.Start;i<group.End;i++)
                                    prepared[i].Apply(px,py,ref d,i);
                            }
                            result[y, x] = d.mv;
                        }
                }
                return null;
            }, 0, height, null);
            statistics=new(considered,rejected,evaluated);
            return result;
        }

        public dpdata[,] Compute(int Width, int Height)
        {
            // Check before dispatch: Lightning workers must not encounter this error.
            RequireExpanded();
            dpdata[,] ret = new dpdata[Height,Width];
            var prepared = new PreparedPrimitive[pathIndex];
            for (int i = 0; i < prepared.Length; i++)
                prepared[i] = new PreparedPrimitive(path[i], outputMatrix);
            
            _Threading.Batch.Distribute((long low, long high, _Threading.Batch.Entry entry, object? dta) =>
            {
                for (int y = (int) low; y < high; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        var d = EmptyNearest();
                        for (int i = 0; i < prepared.Length; i++)
                            prepared[i].Apply(x, y, ref d, i);
                        ret[y, x] = d;
                    }
                }

                return null;
            }, 0, Height, null);

            return ret;
        }
        
        /// <summary>Conservative bounds in output coordinates, including curve
        /// control points and the legacy transformed circle radius. Empty paths
        /// retain the same infinity sentinel as BoundingBox.</summary>
        public void OutputBoundingBox(out Pnt2D_d topLeft, out Pnt2D_d bottomRight)
        {
            double minX = double.PositiveInfinity, minY = double.PositiveInfinity;
            double maxX = double.NegativeInfinity, maxY = double.NegativeInfinity;
            for (int i = 0; i < pathIndex; i++)
            {
                var e = path[i];
                var a = outputMatrix * e.A;
                var b = outputMatrix * e.B;
                if (e.type == dPathEntry.EType.Circle)
                {
                    double r = (outputMatrix * new Vec2D_d(e.r, e.r)).length;
                    Include(new Pnt2D_d(a.x - r, a.y - r));
                    Include(new Pnt2D_d(a.x + r, a.y + r));
                }
                else { Include(a); Include(b); }
            }
            topLeft = new Pnt2D_d(minX, minY);
            bottomRight = new Pnt2D_d(maxX, maxY);
            void Include(Pnt2D_d p)
            {
                minX = Math.Min(minX, p.x); minY = Math.Min(minY, p.y);
                maxX = Math.Max(maxX, p.x); maxY = Math.Max(maxY, p.y);
            }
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