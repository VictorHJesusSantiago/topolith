namespace Topolith.Topology;

/// <summary>A 3-dimensional region of material: an <see cref="OuterShell"/> (the boundary between
/// material and empty space) plus zero or more <see cref="InnerShells"/> (the boundaries of
/// cavities/voids inside the material — a bottle's interior, a pipe's bore). Every shell in a
/// valid solid must be closed (see <see cref="Shell.IsClosed"/>); nothing in this type enforces
/// that automatically since it would mean re-validating on every access, so
/// <see cref="Modeling"/>'s builders are responsible for only ever handing back solids whose
/// shells actually close, and every builder's own test suite checks exactly that.</summary>
public sealed class Solid
{
    public Shell OuterShell { get; }
    public IReadOnlyList<Shell> InnerShells { get; }

    public Solid(Shell outerShell, IReadOnlyList<Shell>? innerShells = null)
    {
        OuterShell = outerShell;
        InnerShells = innerShells ?? [];
    }

    public IEnumerable<Shell> AllShells => InnerShells.Prepend(OuterShell);

    public IEnumerable<Face> Faces => AllShells.SelectMany(s => s.Faces);

    public bool IsValid => AllShells.All(s => s.IsClosed);
}
