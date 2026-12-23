using NewLib;
using SkiaSharp;

namespace NewLib_Skia;

/// <summary>Copies Skia outline geometry into independent NewLib path primitives.</summary>
public static class SkiaPathAdapter
{
    /// <summary>
    /// Retains Skia's coordinates and contour direction. Explicit close verbs
    /// become closing lines when needed; open contours stay open. Weighted
    /// conics are approximated by up to 2^conicSubdivisionPower quadratics.
    /// Fill rules are not part of PathAdapter; retain the SKPath separately
    /// if fill classification is required.
    /// </summary>
    public static PathAdapter Convert(SKPath path, int conicSubdivisionPower = 3)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (conicSubdivisionPower is < 0 or > 5)
            throw new ArgumentOutOfRangeException(nameof(conicSubdivisionPower));

        var result = new PathAdapter();
        using var iterator = path.CreateRawIterator();
        var points = new SKPoint[4];
        var quadratics = new SKPoint[2 * (1 << conicSubdivisionPower) + 1];
        SKPoint start = default, current = default;

        while (true)
        {
            switch (iterator.Next(points))
            {
                case SKPathVerb.Move:
                    start = current = points[0];
                    result.MoveTo(Point(current));
                    break;
                case SKPathVerb.Line:
                    Line(points[1]);
                    break;
                case SKPathVerb.Quad:
                    Curve(points[0], points[1], points[2]);
                    break;
                case SKPathVerb.Cubic:
                    Curve(points[0], points[1], points[2], points[3]);
                    break;
                case SKPathVerb.Conic:
                    float weight = iterator.ConicWeight();
                    if (!float.IsFinite(weight) || weight <= 0)
                        throw new ArgumentException("Invalid conic weight.", nameof(path));
                    if (weight == 1)
                        Curve(points[0], points[1], points[2]);
                    else
                    {
                        int count = SKPath.ConvertConicToQuads(points[0], points[1], points[2],
                            weight, quadratics, conicSubdivisionPower);
                        if (count <= 0 || count > (1 << conicSubdivisionPower))
                            throw new InvalidOperationException("Skia could not convert conic.");
                        for (int i = 0; i < count; i++)
                            Curve(quadratics[2 * i], quadratics[2 * i + 1], quadratics[2 * i + 2]);
                    }
                    break;
                case SKPathVerb.Close:
                    Line(start);
                    break;
                case SKPathVerb.Done:
                    return result;
                default:
                    throw new NotSupportedException("Unsupported Skia path verb.");
            }
        }

        void Line(SKPoint end)
        {
            var p = Point(end);
            if (end != current) result.LineTo(p);
            current = end;
        }

        void Curve(params SKPoint[] control)
        {
            var converted = Array.ConvertAll(control, Point);
            if (control.Any(p => p != control[0]))
                result.Bezier(converted);
            current = control[^1];
        }

        static Pnt2D_d Point(SKPoint p)
        {
            if (!float.IsFinite(p.X) || !float.IsFinite(p.Y))
                throw new ArgumentException("Path coordinates must be finite.");
            return new Pnt2D_d(p.X, p.Y);
        }
    }
}
