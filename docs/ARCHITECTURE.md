# Architecture

## Layering

Nine layers, each depending only on the ones before it: `Geometry` → `Topology` → `Sketch` →
`Meshing` → `Modeling` → `Io.*` → `Cli`/`Studio`. `Sketch` depends only on `Geometry` (it is
deliberately unaware of `Topology` — a sketch is a flat 2D thing, mapped into 3D only by
`Modeling`'s `SketchConversion`). No project depends on anything above it in this list; the
dependency graph is a straight line, not a web.

## `Topolith.Geometry`

Every curve implements `ICurve2d`/`ICurve3d` (`Evaluate`, `Tangent`, a natural parameter domain);
every surface implements `ISurface` (`Evaluate(u,v)`, `Normal(u,v)`, a rectangular parametric
domain). The two general **swept** surfaces — `LinearExtrusionSurface` and `RevolutionSurface`,
each wrapping an arbitrary `ICurve3d` profile — are what let `Modeling.Extrude`/`Revolve` produce a
correct side-face surface for *any* profile made of lines/arcs/circles without needing a NURBS
surface type at all. `Plane` is the one placement primitive everything else is built on: a sketch's
local (u,v) maps to 3D via `Plane.ToWorld`, and every primitive's construction plane comes from one.

`Matrix4` is row-vector convention (`p' = p * M`, composing "then" left to right) — chosen to match
how `Revolve`'s rotation-about-an-arbitrary-axis is naturally expressed as
`Translate(-origin).Then(Rotate).Then(Translate(origin))`.

## `Topolith.Topology`

A textbook half-edge-adjacent B-rep: `Vertex` (a position), `Edge` (a trimmed `ICurve3d` between
two vertices), `Wire` (a closed loop of `WireEdge`s — an edge plus a direction flag, since the same
physical edge is walked in opposite directions by the two faces that share it), `Face` (a surface
trimmed by an outer wire plus zero or more inner "hole" wires, plus a `Reversed` flag deciding
whether the surface's own `∂P/∂u × ∂P/∂v` normal needs flipping for this particular use), `Shell`
(a set of faces), `Solid` (an outer shell plus optional inner "void" shells), `Compound` (a set of
solids — the natural result shape of a boolean that splits a body in two).

`Shell.IsClosed` is the kernel's basic sanity check: a genuinely watertight shell uses every edge
from exactly two face-loop traversals, in opposite directions. `Extrude`/`Revolve`/every primitive
is tested directly against this — see `PrimitiveTests.EveryPrimitiveProducesAPositiveOutwardOrientedVolume`,
which is really testing that `Shell.IsClosed` *and* every `Face.Reversed` flag are simultaneously
correct, since a wrong flag still passes closure but flips the sign of the tessellated volume.

**A periodic surface (a full-circle cylinder cap, a full-revolution side face) needs an explicit
seam edge to close its wire** — the same edge walked forward then backward within one face's own
boundary — since a `Wire`'s closure check is purely topological (matching vertices), not aware that
two different points at v=0 and v=2π happen to coincide in space. `Extrude`/`Revolve` build these
seams explicitly; see either class's own source for the exact wire construction.

## `Topolith.Sketch`

Every entity (`SketchPoint`, `SketchLine`, `SketchCircle`, `SketchArc`) is a **mutable** class —
deliberately, unlike `Geometry`'s immutable value types — because `Solving.NewtonRaphsonSolver`
drives a sketch to a solution by directly mutating coordinates and re-evaluating every
`Constraints.IConstraint`'s residual against the live state, rather than threading an immutable
parameter vector through opaque constraint objects. The solver's Jacobian is **numeric**
(finite-difference), not hand-derived per constraint type — see `NewtonRaphsonSolver`'s own docs
for the tradeoff: asymptotically slower, but adding a constraint type is one class with zero
calculus to get wrong, and a constraint's residual and its gradient can never silently disagree.
Levenberg-Marquardt (damped Gauss-Newton) rather than plain Newton-Raphson, since a real sketch's
constraint system is routinely singular or near-singular partway through convergence (a redundant
constraint, a locally-ambiguous configuration) and LM degrades gracefully there instead of
diverging.

`SketchArc` represents its radius as an *independent* unknown from its `StartPoint`/`EndPoint`
distances to `Center` — every arc therefore gets two implicit `PointDistanceEqualsRadiusConstraint`s
wired in automatically by `SketchDocument.AddArc`, reading the arc's *live* `Radius` rather than a
value snapshotted at creation (an earlier version of this code had exactly that bug — see
`docs/ROADMAP.md`).

## `Topolith.Meshing`

Two genuinely different tessellation strategies, dispatched by `FaceTessellator` based on surface
type. A **planar** face's boundary is an arbitrary sketch-profile shape, so `PlanarFaceTessellator`
samples every boundary wire into 2D, merges holes into the outer loop via the classic "bridge"
technique (`HolePolygonMerger` — nudging the bridge's duplicate closing vertices apart by a tiny
epsilon, since the exact zero-width slit gives ear clipping's convexity tests an ill-defined sign at
that vertex), then ear-clips (`EarClipping`, O(n²), fine at sketch scale). A **curved** face's
boundary always traces exactly its surface's own rectangular parametric domain (true by
construction for every surface `Modeling` produces — see `SurfaceTessellator`'s own docs), so it
tessellates via recursive adaptive quad subdivision directly from that domain, splitting a cell
whenever the true surface point at its center deviates from the flat bilinear interpolation of its
corners by more than `Tolerance.MeshChordHeight`.

`Mesh` is deliberately a flat triangle soup — no shared-vertex welding. Every consumer (STL, DXF,
the BSP boolean, mass-property integration) only ever needs one triangle at a time, so welding
would cost real implementation complexity (a spatial-hash pass) for a benefit (smaller files,
smooth-shading normals) nothing here actually uses.

## `Topolith.Modeling`

`Extrude` and `Revolve` both follow the same shape: build shared `Vertex`/`Edge` objects once,
reference them from multiple faces' wires in opposite directions, get `Shell.IsClosed` for free.
`Revolve` is full-360&#176; only (see README's scope list) — an open profile chain is valid only if
both its unconnected ends lie exactly on the revolve axis (they sweep to poles, not circles, which
is what closes the surface there with no separate cap needed); a closed profile that never touches
the axis (an off-axis circle) revolves into a torus with no cap needed either, since the loop was
already closed to begin with.

`Boolean.MeshBoolean` is BSP-tree CSG (Naylor/Amanatides/Thibault, 1990 — the algorithm underlying
the widely-referenced `csg.js` reference implementation, reimplemented here from that well-documented
structure, not transcribed). Every operation is derived from one primitive,
`outside(X, Y)` = the fragments of X's boundary lying outside solid Y, plus its complement
`inside(X, Y)` = `outside(X, invert(Y))` (inverting Y's triangle winding flips the BSP tree's own
front/back sense) — see the class's own docs for the resulting `union`/`subtract`/`intersect`
formulas, each independently justifiable and independently tested.

Two things keep the tree from degenerating on exactly the geometry a CAD kernel produces, where
every primitive is full of mutually parallel and coplanar faces. `BspNode.ChoosePivot` scores a
fixed-size sample of candidate splitting planes on `straddling * 8 + |front - back|` instead of
blindly taking the first triangle. More importantly, `ClipTo` first splits the incoming triangles
against the clip solid's **bounding box** and keeps whatever falls outside it whole — a solid is
contained in its own bounding box, so those fragments are trivially outside it and need no descent
at all. That fast path is the one that matters, because the real pathology is asymmetry: a
12-triangle box clipped against a 5,800-triangle sphere otherwise gets shredded by thousands of
planes that cut nowhere near it. It is also the one that needs care — it is sound only for a
*finite* solid, so `ClipTo` gates it on the sign of the clip mesh's own volume, since an
`InvertAll`ed mesh represents the unbounded complement, for which "outside the bounding box" means
the exact opposite. Every op still runs on a dedicated 256MB-stack thread.

`Features.Hollow` is what produces `Solid.InnerShells`: it records a second, fully-enclosed shell
with every face's `Reversed` flag toggled, so the void's normals face into it and a mesh integrator
summing the whole boundary gets `outerVolume - cavityVolume` with no special knowledge that one
shell is a void. `Extrude`'s hole overload is what produces `Face.InnerLoops`, by building each hole
loop with every traversal direction mirrored relative to the outer loop — one flag through one
shared loop-builder, which is what makes `Shell.IsClosed` hold for a plate with holes by
construction rather than by luck.

## `Topolith.Io.*`

STL and DXF both flatten to `Mesh` — STL directly (it has no other concept), DXF's 3D path via
`3DFACE` entities (its only 3D surface entity with no B-rep/curved-surface concept at all). STEP is
the one exporter that preserves genuine B-rep: `StepWriter` walks a `Solid`'s shells/faces/wires and
emits real ISO-10303-21 entities (`ADVANCED_FACE`, `PLANE`/`CYLINDRICAL_SURFACE`/
`SURFACE_OF_LINEAR_EXTRUSION`/`SURFACE_OF_REVOLUTION`/etc., `EDGE_CURVE`, `VERTEX_POINT`), with a
shared `Vertex`/`Edge` written exactly once and referenced by entity id everywhere else it's used —
the same sharing the in-memory B-rep already has, not flattened away. No STEP *reader* exists (real,
substantial follow-up work); a solid carrying void shells is written as `BREP_WITH_VOIDS` with each void an
`ORIENTED_CLOSED_SHELL` marked `.F.` (the STEP-level statement of the same flip `Hollow` records as
`Face.Reversed`), and a multi-body `Compound` becomes several solid models sharing one
`SHAPE_REPRESENTATION`. The exporter's own tests verify correctness the way a human checking a
STEP file by eye would — referential integrity (every `#N` referenced is defined somewhere) and
exact entity/vertex counts for known primitives, rather than round-tripping through a parser that
doesn't exist yet.
