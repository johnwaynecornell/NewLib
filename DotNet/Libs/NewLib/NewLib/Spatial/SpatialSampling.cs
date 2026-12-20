using System.Runtime.ExceptionServices;
using Lightning;

namespace NewLib;

public enum SpatialBoundary { Wrap, Clamp, Mirror, Transparent }
public enum SpatialInterpolation { Nearest, Bilinear }

/// <summary>Boundary-aware sampling in pixel-center coordinates (integer x,y are pixel centers).
/// Bilinear RGB is alpha-weighted, returned as straight RGBA. No range clamping.</summary>
public static class SpatialSampling
{
    public static rgba_f Sample(FEisel source, double x, double y,
        SpatialBoundary boundary = SpatialBoundary.Wrap, SpatialInterpolation interpolation = SpatialInterpolation.Bilinear)
        => new Sampler(source, boundary, interpolation).At(x, y);

    internal readonly struct Sampler
    {
        private readonly rgba_f[,] pixels;
        private readonly int width, height;
        private readonly SpatialBoundary boundary;
        private readonly SpatialInterpolation interpolation;

        internal Sampler(FEisel source, SpatialBoundary boundary, SpatialInterpolation interpolation)
        {
            pixels = Storage(source);
            width = source.Width;
            height = source.Height;
            if (!Enum.IsDefined(boundary)) throw new ArgumentOutOfRangeException(nameof(boundary));
            if (!Enum.IsDefined(interpolation)) throw new ArgumentOutOfRangeException(nameof(interpolation));
            this.boundary = boundary;
            this.interpolation = interpolation;
        }

        internal rgba_f At(double x, double y)
        {
            if (!double.IsFinite(x) || !double.IsFinite(y))
                throw new ArgumentOutOfRangeException(nameof(x), "Sample coordinates must be finite.");
            // Reduce before converting to integer: even very large finite coordinates are safe.
            if (boundary == SpatialBoundary.Transparent && (x <= -1 || x >= width || y <= -1 || y >= height))
                return default;
            x = Reduce(x, width);
            y = Reduce(y, height);
            if (interpolation == SpatialInterpolation.Nearest)
                return Read((long)Math.Floor(x + .5), (long)Math.Floor(y + .5));

            long ix = (long)Math.Floor(x), iy = (long)Math.Floor(y);
            double fx = x - ix, fy = y - iy;
            if (fx == 0 && fy == 0) return Read(ix, iy); // exact even for hidden RGB / extended alpha

            var sum = new WeightedSamples();
            sum.Add(Read(ix, iy), (1 - fx) * (1 - fy));
            if (fx != 0) sum.Add(Read(ix + 1, iy), fx * (1 - fy));
            if (fy != 0) sum.Add(Read(ix, iy + 1), (1 - fx) * fy);
            if (fx != 0 && fy != 0) sum.Add(Read(ix + 1, iy + 1), fx * fy);
            return sum.Result;
        }

        private double Reduce(double value, int length) => boundary switch
        {
            SpatialBoundary.Wrap => Mod(value, length),
            SpatialBoundary.Clamp => Math.Clamp(value, 0, length - 1),
            SpatialBoundary.Mirror => length == 1 ? 0 : Mod(value, 2L * (length - 1)),
            _ => value
        };

        private rgba_f Read(long x, long y)
        {
            int sx = Resolve(x, width), sy = Resolve(y, height);
            return sx < 0 || sy < 0 ? default : pixels[sy, sx];
        }

        private int Resolve(long index, int length)
        {
            if (index >= 0 && index < length) return (int)index;
            switch (boundary)
            {
                case SpatialBoundary.Wrap:
                    return (int)Mod(index, length);
                case SpatialBoundary.Clamp:
                    return (int)Math.Clamp(index, 0, length - 1);
                case SpatialBoundary.Mirror:
                    if (length == 1) return 0;
                    long period = 2L * (length - 1);
                    long folded = (long)Mod(index, period);
                    return (int)(folded < length ? folded : period - folded);
                default:
                    return -1;
            }
        }

        private static double Mod(double value, long period)
        {
            double remainder = value % period;
            if (remainder < 0) remainder += period;
            return remainder == period ? 0 : remainder;
        }


    }

    internal struct WeightedSamples
    {
        private double a, r, g, b, sr, sg, sb;
        internal void Add(rgba_f pixel, double weight)
        {
            if (weight == 0) return;
            double aw = pixel.a * weight;
            a += aw;
            if (aw != 0)
            {
                r += pixel.r * aw; g += pixel.g * aw; b += pixel.b * aw;
            }
            // Preserve informational RGB when alpha is zero (including signed cancellation).
            sr += pixel.r * weight; sg += pixel.g * weight; sb += pixel.b * weight;
        }
        internal readonly rgba_f Result => Normalized(1);
        internal readonly rgba_f Normalized(double weight) => a == 0
            ? new((float)(sr / weight), (float)(sg / weight), (float)(sb / weight), 0)
            : new((float)(r / a), (float)(g / a), (float)(b / a), (float)(a / weight));
    }

    internal static rgba_f[,] Storage(FEisel image)
    {
        ArgumentNullException.ThrowIfNull(image);
        var pixels = image.m;
        if (image.Width <= 0 || image.Height <= 0 ||
            pixels.GetLength(1) != image.Width || pixels.GetLength(0) != image.Height)
            throw new ArgumentException("A non-empty image with matching storage dimensions is required.", nameof(image));
        return pixels;
    }
}

/// <summary>Destination-to-source spatial mapping. Delegate receives integer destination centers,
/// returns source pixel-center coordinates, and must be safe to invoke concurrently.</summary>
public static class SpatialTransform
{
    public static FEisel Apply(FEisel source, Func<int, int, (double X, double Y)> map,
        SpatialBoundary boundary = SpatialBoundary.Wrap, SpatialInterpolation interpolation = SpatialInterpolation.Bilinear)
    {
        SpatialSampling.Storage(source);
        var result = new FEisel(source.Width, source.Height);
        Apply(source, result, map, boundary, interpolation);
        return result;
    }

    /// <summary>Writes an independent caller-supplied target (any positive dimensions).
    /// A throwing mapping may leave it partially written; worker exceptions are returned to the caller.</summary>
    public static void Apply(FEisel source, FEisel target, Func<int, int, (double X, double Y)> map,
        SpatialBoundary boundary = SpatialBoundary.Wrap, SpatialInterpolation interpolation = SpatialInterpolation.Bilinear)
    {
        ArgumentNullException.ThrowIfNull(target);
        ApplyRegion(source, target, 0, 0, target.Width, target.Height, map, boundary, interpolation);
    }

    internal static void ApplyRegion(FEisel source, FEisel target, int left, int top, int width, int height,
        Func<int, int, (double X, double Y)> map, SpatialBoundary boundary, SpatialInterpolation interpolation)
    {
        ArgumentNullException.ThrowIfNull(map);
        var sampler = new SpatialSampling.Sampler(source, boundary, interpolation);
        var output = SpatialSampling.Storage(target);
        if (ReferenceEquals(source.m, output)) throw new ArgumentException("Source and destination must not share storage.", nameof(target));
        if (left < 0 || top < 0 || width <= 0 || height <= 0 || left > target.Width - width || top > target.Height - height)
            throw new ArgumentOutOfRangeException(nameof(width));
        ExceptionDispatchInfo? failure = null;
        _Threading.Batch.DistributeUneven((low, high, _, _) =>
        {
            try
            {
                for (int y = (int)low; y < high && Volatile.Read(ref failure) is null; y++)
                for (int x = 0; x < width; x++)
                {
                    var point = map(x, y);
                    output[top + y, left + x] = sampler.At(point.X, point.Y);
                }
            }
            catch (Exception error)
            {
                Interlocked.CompareExchange(ref failure, ExceptionDispatchInfo.Capture(error), null);
            }
            return null;
        }, 0, height, null);
        failure?.Throw();
    }
}
