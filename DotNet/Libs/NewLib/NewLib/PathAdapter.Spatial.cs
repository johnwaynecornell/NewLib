// MIT License
// Copyright (c) 2026 John W. Cornell
using System;
using System.Collections.Generic;
using System.Linq;

namespace NewLib;

public partial class PathAdapter
{
    /// <summary>Copy evaluated geometry and construction cursor into output coordinates.
    /// Both matrices become identity. Input geometry is never mutated.</summary>
    public PathAdapter Resolve()
    {
        var result = new PathAdapter(Math.Max(1,pathIndex));
        result.AppendResolved(this);
        return result;
    }

    /// <summary>Compose evaluated geometry, in input and record order, without inserting
    /// connecting lines. The last input's evaluated cursor becomes the result cursor.</summary>
    public static PathAdapter Join(IEnumerable<PathAdapter> paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        var result = new PathAdapter();
        foreach (var source in paths)
        {
            ArgumentNullException.ThrowIfNull(source);
            result.AppendResolved(source);
        }
        return result;
    }

    private void AppendResolved(PathAdapter source)
    {
        var matrix = source.outputMatrix;
        bool identity = matrix.Equals(Mat2D_d.initIdentity());
        bool curve = false;
        for (int i = 0; i < source.pathIndex; i++)
        {
            var entry = source.path[i];
            switch (entry.type)
            {
                case dPathEntry.EType.Line:
                case dPathEntry.EType.Circle:
                    if (curve) throw new InvalidOperationException("Unterminated curve.");
                    break;
                case dPathEntry.EType.BezierBegin:
                    if (curve) throw new InvalidOperationException("Nested curve.");
                    curve = true;
                    containsCurve = true;
                    break;
                case dPathEntry.EType.BezierControl:
                case dPathEntry.EType.BezierEnd:
                    if (!curve) throw new InvalidOperationException("Missing curve beginning.");
                    curve = entry.type != dPathEntry.EType.BezierEnd;
                    break;
                default: throw new InvalidOperationException("Unknown path primitive.");
            }
            if (!identity)
            {
                entry.A = matrix * entry.A;
                entry.B = matrix * entry.B;
                // The historical radius evaluates a homogeneous (r,r,1) vector,
                // including translation. Identity still evaluates sqrt(2)*abs(r).
                if (entry.type == dPathEntry.EType.Circle)
                    entry.r = Math.CopySign((matrix * new Vec2D_d(entry.r, entry.r)).length /
                        Math.Sqrt(2), entry.r);
            }
            AboutToAdd();
            path[pathIndex++] = entry;
        }
        if (curve) throw new InvalidOperationException("Unterminated curve.");
        last = identity ? source.last : (Vec2D_d)(Pnt2D_d)(matrix * (Pnt2D_d)source.last);
    }

    private readonly record struct SpatialBounds(double Left, double Top, double Right, double Bottom)
    {
        public SpatialBounds Union(SpatialBounds other) => new(
            Math.Min(Left, other.Left), Math.Min(Top, other.Top),
            Math.Max(Right, other.Right), Math.Max(Bottom, other.Bottom));

        public bool Intersects(SpatialBounds other, double extent) =>
            Left - extent <= other.Right + extent && other.Left - extent <= Right + extent &&
            Top - extent <= other.Bottom + extent && other.Top - extent <= Bottom + extent;

        public bool IsFinite => double.IsFinite(Left) && double.IsFinite(Top) &&
            double.IsFinite(Right) && double.IsFinite(Bottom);
    }

    private sealed class SpatialGroup(SpatialBounds bounds, int index)
    {
        public SpatialBounds Bounds = bounds;
        public List<int> Indices = new() { index };
    }

    /// <summary>Normalize into independent, closed rectangular influence regions in
    /// evaluated coordinates. Null retains all geometry; finite extents require expansion.
    /// Touching regions merge, including intersections created by their merged bounds.
    /// Empty geometry yields no regions. Results own their record arrays.</summary>
    public PathAdapter[] Split(double? extent = null)
    {
        if (extent is double e && (!double.IsFinite(e) || e < 0))
            throw new ArgumentOutOfRangeException(nameof(extent));
        if (extent.HasValue) RequireExpanded();
        if (pathIndex == 0) return Array.Empty<PathAdapter>();
        var resolved = Resolve();
        if (!extent.HasValue) return new[] { resolved };
        resolved.RequireExpanded();
        var groups = new List<SpatialGroup>();
        for (int i = 0; i < resolved.pathIndex; i++)
        {
            var p = new PreparedPrimitive(resolved.path[i], resolved.outputMatrix);
            var bounds = new SpatialBounds(p.MinX, p.MinY, p.MaxX, p.MaxY);
            if (!bounds.IsFinite)
                throw new InvalidOperationException("Finite splitting requires finite primitive bounds.");
            var group = new SpatialGroup(bounds, i);
            // Existing groups are pairwise disjoint. A union can reach a previously
            // missed group, so restart after every merge, not just after edge contact.
            for (int j = 0; j < groups.Count;)
            {
                var other = groups[j];
                if (!group.Bounds.Intersects(other.Bounds, extent.Value)) { j++; continue; }
                group.Bounds = group.Bounds.Union(other.Bounds);
                // Append the smaller list to the larger one; restore record order once.
                if (group.Indices.Count < other.Indices.Count)
                    (group.Indices, other.Indices) = (other.Indices, group.Indices);
                group.Indices.AddRange(other.Indices);
                groups.RemoveAt(j);
                j = 0;
            }
            groups.Add(group);
        }
        if (groups.Count == 1) return new[] { resolved };
        foreach (var group in groups) group.Indices.Sort();
        groups.Sort((a,b) => a.Indices[0].CompareTo(b.Indices[0]));
        return groups.Select(group =>
        {
            // Small partitions should not each reserve the default 1024 records.
            var result = new PathAdapter(group.Indices.Count);
            foreach (int i in group.Indices) result.path[result.pathIndex++] = resolved.path[i];
            var end = result.path[result.pathIndex - 1];
            result.last = end.type == dPathEntry.EType.Circle ? end.A : end.B;
            return result;
        }).ToArray();
    }
}
