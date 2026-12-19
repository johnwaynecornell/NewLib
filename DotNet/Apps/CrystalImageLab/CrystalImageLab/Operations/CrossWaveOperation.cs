using JWCEssentials.net.Binding;
using NewLib;

namespace CrystalImageLab.Operations;

internal sealed class CrossWaveOperation : ImageOperation
{
    internal Parameter<double> AmplitudeX { get; }
    internal Parameter<double> AmplitudeY { get; }
    internal Parameter<double> PeriodX { get; }
    internal Parameter<double> PeriodY { get; }
    internal Parameter<double> PhaseX { get; }
    internal Parameter<double> PhaseY { get; }
    internal Parameter<SpatialBoundary> Boundary { get; }
    internal Parameter<SpatialInterpolation> Interpolation { get; }

    internal CrossWaveOperation() : base("crosswave", "CrossWave", "Sinusoidal destination-to-source sampling.")
    {
        AmplitudeX = Number("amplitude-x", "Amplitude X", "Horizontal displacement", .05, "width", -1, 1);
        AmplitudeY = Number("amplitude-y", "Amplitude Y", "Vertical displacement", .05, "height", -1, 1);
        PeriodX = Number("period-x", "Period X", "Horizontal wave period along vertical axis", 1, "height", .05, 10);
        PeriodY = Number("period-y", "Period Y", "Vertical wave period along horizontal axis", 1, "width", .05, 10);
        PhaseX = Number("phase-x", "Phase X", "Horizontal phase", 0, "turns", -1, 1);
        PhaseY = Number("phase-y", "Phase Y", "Vertical phase", 0, "turns", -1, 1);
        Boundary = Register(new Parameter<SpatialBoundary>("boundary", new("Boundary", "Outside-image sampling",
            SpatialBoundary.Wrap, permittedValues: Enum.GetValues<SpatialBoundary>())));
        Interpolation = Register(new Parameter<SpatialInterpolation>("interpolation", new("Interpolation", "Sampling method",
            SpatialInterpolation.Bilinear, permittedValues: Enum.GetValues<SpatialInterpolation>())));
    }

    private Parameter<double> Number(string id, string name, string description, double value, string units, double min, double max) =>
        Register(new Parameter<double>(id, new(name, description, value, units, new(min, max),
            validate: v => double.IsFinite(v) ? null : "Expected a finite number.")));

    internal CrossWave Mapping => new(AmplitudeX.Value, AmplitudeY.Value, PeriodX.Value, PeriodY.Value, PhaseX.Value, PhaseY.Value);
    protected override FEisel Execute(FEisel source, OperationSnapshot values) =>
        new CrossWave(values.Get(AmplitudeX), values.Get(AmplitudeY), values.Get(PeriodX), values.Get(PeriodY),
            values.Get(PhaseX), values.Get(PhaseY)).Apply(source, values.Get(Boundary), values.Get(Interpolation));
}
