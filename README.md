# Topolith

A parametric CAD kernel built from scratch in C#: B-rep geometry, a 2D geometric constraint solver,
solid modeling (extrude/revolve/primitives), mesh-based boolean operations, and real STL/DXF/STEP
export — plus a CLI and a WPF modeling UI on top. No CAD library underneath (no OpenCascade, no
Parasolid) — the geometry math, the topology, the constraint solver, and the exporters are all
hand-written.

220 tests passing across 10 test projects, 22 projects total under one solution.

## What's actually here

| Layer | What it does |
|---|---|
| [`Topolith.Geometry`](src/Topolith.Geometry) | Vectors/points, curves (line, circle, arc), analytic surfaces (plane, cylinder, cone, sphere, torus) and two general swept surfaces (linear extrusion, revolution), a 4x4 transform, a plane frame |
| [`Topolith.Topology`](src/Topolith.Topology) | The B-rep: Vertex → Edge → Wire → Face (with hole loops) → Shell → Solid (with void shells) → Compound, with a real 2-manifold closure check |
| [`Topolith.Sketch`](src/Topolith.Sketch) | A 2D geometric constraint solver — points/lines/circles/arcs, 15 constraint types (coincident, parallel, perpendicular, tangent, distance, radius, angle, symmetric, ...), solved via Levenberg-Marquardt over a numeric Jacobian |
| [`Topolith.Meshing`](src/Topolith.Meshing) | Ear-clipping + hole-merging triangulation for planar faces, adaptive chord-height tessellation for curved surfaces |
| [`Topolith.Modeling`](src/Topolith.Modeling) | Extrude (with through-holes), Revolve, Hollow (sealed internal voids), the four primitives (box/cylinder/sphere/cone), and BSP-tree mesh boolean (union/subtract/intersect) |
| [`Topolith.Io.Stl`](src/Topolith.Io.Stl) / [`Topolith.Io.Dxf`](src/Topolith.Io.Dxf) / [`Topolith.Io.Step`](src/Topolith.Io.Step) | Real binary+ASCII STL, real DXF R12 (2D sketch entities or 3D `3DFACE` mesh), real ISO-10303-21 STEP (genuine B-rep: `ADVANCED_FACE`, `MANIFOLD_SOLID_BREP`, shared edges/vertices) |
| [`Topolith.Cli`](src/Topolith.Cli) | Command-line tool: build a primitive or boolean-combine two, export, report mass properties |
| [`Topolith.Studio`](src/Topolith.Studio) | WPF app: primitive creation, boolean ops, an orbiting 3D preview, export |

## Quickstart

```bash
dotnet test Topolith.slnx                                          # 220 tests, ~30s
dotnet run --project src/Topolith.Cli -- box 10 20 5 --out part.step
dotnet run --project src/Topolith.Cli -- boolean subtract "box:10,10,10" "sphere:3@5,5,5" --out carved.stl
dotnet run --project src/Topolith.Studio   # Windows only (WPF)
```

```
$ dotnet run --project src/Topolith.Cli -- box 10 20 5 --out part.step
solid is valid (watertight).
  triangles:     132
  surface area:  700.0000
  volume:        1000.0000
  bounding box:  (0.000, 0.000, 0.000) - (10.000, 20.000, 5.000)
  exported to:   part.step
```

## Honesty about scope

This is a real, hand-built geometry kernel, not a toy — every number above came from actually
running the tests and the CLI, not from documentation written in advance of the code. But it is
also not SolidWorks, and the gaps are stated plainly rather than hidden:

- **No NURBS.** Every curve is a line, circle, or arc; every surface is one of five analytic types
  or a linear-extrusion/revolution sweep of one of those curves. A sketch profile built from
  anything else is out of scope.
- **Boolean operations return a mesh, not a B-rep.** They tessellate both inputs and run BSP-tree
  CSG on the triangles (the same tradeoff tools like OpenSCAD's mesh backend make) — real and
  tested against hand-computed volumes for disjoint solids, overlapping curved geometry, and
  overlapping axis-aligned boxes including exactly-coincident faces. A boolean result can be
  exported to STL/DXF, never STEP.
- **Revolve is full-360&#176; only.** A partial-angle revolve (which needs flat end caps) is real,
  common, and not implemented.
- **No fillets, chamfers, or shelling.** Extrude, revolve, and the four primitives are the complete
  feature set.
- **No boolean operation produces a `Compound`.** Multi-body compounds can be built and exported
  (STEP writes each body as its own solid model in one shape representation), but a boolean that
  splits a body in two returns the pieces as one mesh, not as separate bodies — separating them
  needs a connected-component pass over the result triangles that does not exist yet.
- **The Studio UI has no interactive sketch editor.** Sketches are built in code
  (`SketchDocument`), not by clicking in a canvas — the 2D constraint solver is real and fully
  tested independent of any UI for it.

See [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) for how each module actually works and
[`docs/ROADMAP.md`](docs/ROADMAP.md) for the complete, current list of what's stated-permanent
scope versus genuine follow-up work — including every real bug found during and after
the build — among them a face-orientation bug that had gone undetected because every volume test
in the suite happened to sit its solid on z = 0 — and how each was actually fixed.
