namespace NewLib;

/// <summary>Immutable normalized destination-to-source sinusoidal mapping.
/// Amplitudes are fractions of the displaced axis, periods fractions of the driving axis,
/// phases turns. Both displacements use the original destination coordinates.</summary>
public sealed class CrossWave
{
    public double AmplitudeX { get; }
    public double AmplitudeY { get; }
    public double PeriodX { get; }
    public double PeriodY { get; }
    public double PhaseX { get; }
    public double PhaseY { get; }

    public CrossWave(double amplitudeX = .05, double amplitudeY = .05,
        double periodX = 1, double periodY = 1, double phaseX = 0, double phaseY = 0)
    {
        AmplitudeX = Finite(amplitudeX, nameof(amplitudeX));
        AmplitudeY = Finite(amplitudeY, nameof(amplitudeY));
        PeriodX = Positive(periodX, nameof(periodX));
        PeriodY = Positive(periodY, nameof(periodY));
        PhaseX = Finite(phaseX, nameof(phaseX));
        PhaseY = Finite(phaseY, nameof(phaseY));
    }

    public (double U, double V) MapNormalized(double u, double v)
    {
        Finite(u, nameof(u)); Finite(v, nameof(v));
        return (u + HorizontalDisplacement(v), v + VerticalDisplacement(u));
    }

    private double HorizontalDisplacement(double v) => Wave(v, AmplitudeX, PeriodX, PhaseX);
    private double VerticalDisplacement(double u) => Wave(u, AmplitudeY, PeriodY, PhaseY);

    // Reduce turns first to keep the sine argument bounded even for very short periods.
    private static double Wave(double driving, double amplitude, double period, double phase) =>
        amplitude == 0 ? 0 : amplitude * Math.Sin(Math.Tau * ((driving % period) / period + phase % 1));

    private static double Finite(double value, string name) => double.IsFinite(value)
        ? value : throw new ArgumentOutOfRangeException(name, "Expected a finite value.");
    private static double Positive(double value, string name) => Finite(value, name) > 0
        ? value : throw new ArgumentOutOfRangeException(name, "Period must be positive.");

    /// <summary>Use normalized pixel centers (x+.5)/width, (y+.5)/height.
    /// Precompute one displacement per row and column. Adding offsets directly in pixel
    /// space makes zero amplitude an exact identity, avoiding normalization round-trip error.</summary>
    public FEisel Apply(FEisel source, SpatialBoundary boundary = SpatialBoundary.Wrap,
        SpatialInterpolation interpolation = SpatialInterpolation.Bilinear)
    {
        SpatialSampling.Storage(source);
        int width = source.Width, height = source.Height;
        var dx = new double[height];
        var dy = new double[width];
        for (int y = 0; y < height; y++) dx[y] = width * HorizontalDisplacement((y + .5) / height);
        for (int x = 0; x < width; x++) dy[x] = height * VerticalDisplacement((x + .5) / width);
        return SpatialTransform.Apply(source, (x, y) => (x + dx[y], y + dy[x]), boundary, interpolation);
    }
}
