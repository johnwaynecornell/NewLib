// MIT License
// Copyright (c) 2026 John W. Cornell
namespace NewLib;

public enum PaletteBoundary { Hold, Transparent }

/// <summary>Null position distributes the stop between neighboring anchors.</summary>
public readonly record struct PaletteStop(double? Position, rgba_d Color);
public readonly record struct ResolvedPaletteStop(double Position, rgba_d Color);

/// <summary>Immutable ordered palette in arbitrary numerical units. Domain bounds
/// resolve unanchored ends; they do not constrain explicit anchors.</summary>
public sealed class PaletteDefinition
{
    public IReadOnlyList<PaletteStop> Stops { get; }
    public double DomainMinimum { get; }
    public double DomainMaximum { get; }
    public PaletteBoundary Lower { get; }
    public PaletteBoundary Upper { get; }
    public ResolvedPalette Resolved { get; }

    public PaletteDefinition(IEnumerable<PaletteStop> stops, double domainMinimum, double domainMaximum,
        PaletteBoundary lower = PaletteBoundary.Hold, PaletteBoundary upper = PaletteBoundary.Hold)
    {
        ArgumentNullException.ThrowIfNull(stops);
        if (!double.IsFinite(domainMinimum) || !double.IsFinite(domainMaximum) ||
            domainMinimum >= domainMaximum || !double.IsFinite(domainMaximum - domainMinimum))
            throw new ArgumentException("Distribution domain must have finite increasing bounds.");
        if (!Enum.IsDefined(lower) || !Enum.IsDefined(upper)) throw new ArgumentOutOfRangeException(nameof(lower));
        var items = stops.ToArray();
        if (items.Length == 0) throw new ArgumentException("A palette needs at least one stop.", nameof(stops));
        foreach (var stop in items)
        {
            if (stop.Position is double x && !double.IsFinite(x)) throw new ArgumentException("Stop position must be finite.");
            var c = stop.Color;
            if (!double.IsFinite(c.r) || !double.IsFinite(c.g) || !double.IsFinite(c.b) || !double.IsFinite(c.a))
                throw new ArgumentException("Color channels must be finite.");
        }
        DomainMinimum = domainMinimum; DomainMaximum = domainMaximum;
        Lower = lower; Upper = upper; Stops = Array.AsReadOnly(items);
        var positions = items.Select(s => s.Position).ToArray();
        if (items.Length == 1) positions[0] ??= domainMinimum / 2 + domainMaximum / 2;
        else
        {
            positions[0] ??= domainMinimum;
            positions[^1] ??= domainMaximum;
            int start = 0;
            for (int end = 1; end < positions.Length; end++)
            {
                if (!positions[end].HasValue) continue;
                double a = positions[start]!.Value, b = positions[end]!.Value;
                if (a >= b || !double.IsFinite(b - a))
                    throw new ArgumentException("Anchors must increase in stop order with finite intervals.");
                for (int j = start + 1; j < end; j++)
                    positions[j] = a + (b - a) * ((double)(j - start) / (end - start));
                start = end;
            }
        }
        var resolved = items.Select((s, i) => new ResolvedPaletteStop(positions[i]!.Value, s.Color)).ToArray();
        for (int i = 1; i < resolved.Length; i++)
            if (resolved[i].Position <= resolved[i - 1].Position)
                throw new ArgumentException("Coincident resolved positions are not supported.");
        Resolved = new(resolved, lower, upper);
    }

    public PaletteDefinition WithStops(IEnumerable<PaletteStop> stops) =>
        new(stops, DomainMinimum, DomainMaximum, Lower, Upper);
    public PaletteDefinition WithDomain(double minimum, double maximum) =>
        new(Stops, minimum, maximum, Lower, Upper);
    public PaletteDefinition WithBoundaries(PaletteBoundary lower, PaletteBoundary upper) =>
        new(Stops, DomainMinimum, DomainMaximum, lower, upper);
}

/// <summary>Validated immutable interpolation data; boundary handling is explicit.
/// Uses the same channel interpolation as the historical Palette.</summary>
public sealed class ResolvedPalette
{
    private readonly Palette palette = new();
    public IReadOnlyList<ResolvedPaletteStop> Stops { get; }
    public double Minimum => Stops[0].Position;
    public double Maximum => Stops[^1].Position;
    public PaletteBoundary Lower { get; }
    public PaletteBoundary Upper { get; }
    internal ResolvedPalette(ResolvedPaletteStop[] stops, PaletteBoundary lower, PaletteBoundary upper)
    {
        Stops = Array.AsReadOnly(stops);
        Lower = lower; Upper = upper;
        foreach (var s in stops) palette.Add(s.Position, s.Color);
    }

    public rgba_d Evaluate(double position)
    {
        if (double.IsNaN(position)) throw new ArgumentOutOfRangeException(nameof(position));
        if (position < Minimum) return Lower == PaletteBoundary.Hold ? Stops[0].Color : default;
        if (position > Maximum) return Upper == PaletteBoundary.Hold ? Stops[^1].Color : default;
        return palette[position];
    }
}
