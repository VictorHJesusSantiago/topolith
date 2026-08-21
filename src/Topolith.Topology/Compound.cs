namespace Topolith.Topology;

/// <summary>A collection of independent solids — the result shape of a boolean operation that
/// splits a body into disconnected pieces (e.g. subtracting a cutter that slices a block clean in
/// two), or of a feature operation deliberately producing multiple bodies. Most modeling operations
/// produce a single-solid compound; multi-body results are a genuine, supported outcome rather
/// than an error.</summary>
public sealed class Compound
{
    public IReadOnlyList<Solid> Solids { get; }

    public Compound(IReadOnlyList<Solid> solids)
    {
        Solids = solids;
    }

    public static Compound Single(Solid solid) => new([solid]);

    public bool IsValid => Solids.All(s => s.IsValid);
}
