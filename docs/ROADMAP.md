# Roadmap

Kept current, not aspirational. Every item is either a permanent, deliberate scope boundary (stated
as such) or genuine follow-up work not yet done — the distinction matters, and both are listed
separately below.

## Deliberate, permanent scope boundaries

- **No NURBS curves or surfaces.** Every curve is a line, circle, or arc; every surface is one of
  the five analytic types (plane, cylinder, cone, sphere, torus) or a linear-extrusion/revolution
  sweep of one of those curves. A sketch profile built from anything else is out of scope by design
  — real B-spline geometry is a substantially larger undertaking (control points, knot vectors,
  De Boor evaluation) than this kernel reaches.
- **Boolean operations return a `Meshing.Mesh`, not a `Topology.Solid`.** Both inputs are
  tessellated first and the boolean runs BSP-tree CSG on the resulting triangles — real, robust,
  and exactly the tradeoff tools like OpenSCAD's mesh backend make, instead of the substantially harder exact-surface-intersection approach a
  "real" B-rep boolean needs. A boolean result can be exported to STL or DXF, never STEP.
- **`Revolve` is full-360&#176; only.** A partial-angle revolve needs two flat end-cap faces,
  structurally similar to `Extrude`'s own caps — real, common, not implemented.
- **No fillets, chamfers, drafts, or patterns.** `Extrude` (with through-holes), `Revolve`,
  `Hollow` (a sealed internal void), and the four primitives (box/cylinder/sphere/cone) are the
  complete feature set. `Hollow` is not a shelling operation: it places a cavity you supply, it
  does not offset a solid's own walls inward.
- **No STEP reader.** `StepWriter` exports; nothing imports. A real STEP parser (tokenizing EXPRESS
  instance data, resolving the entity graph, reconstructing B-rep from it) is a substantial project
  of its own.
- **The Studio UI has no interactive sketch editor.** Sketches are built in code against
  `SketchDocument`'s API, not by clicking in a 2D canvas. The constraint solver itself is real and
  fully tested independent of any UI for it — building the UI (click-to-place points/lines/arcs,
  drag to add constraints, live re-solve on every edit) is a substantial, separate undertaking.

## Genuine follow-up work (not done, not permanently cut)

- **`Hollow` checks cavity containment by bounding box, not by real geometry.** A cavity inside
  the outer solid's bounding box but poking out through a concave region of its wall is accepted
  and produces a nonsensical solid. A correct check needs robust point-in-solid classification,
  which this kernel does not have.
- **No boolean operation returns a `Compound`.** A subtract that slices a body clean in two returns
  both halves as one mesh. Separating them is a connected-component pass over the result triangles
  — real, not large, not done. `Compound` itself is real and exported (see `StepWriter`), it just
  has no producer inside `Modeling`.
- **No STEP reader**, and **no partial-angle `Revolve`** — see the scope list above for both.
- **No fillet/chamfer/shell features** — the next natural features after the current primitive +
  extrude/revolve/hollow + boolean set.
- **`Compound`, `Solid.InnerShells`, and `Face.InnerLoops` have no producer.** All three are real,
  correct B-rep constructs, and the two that are *consumed* (`Face.InnerLoops`, read by
  `PlanarFaceTessellator`'s hole-merging path and by `StepWriter`) work — the hole-merging
  triangulation is directly tested at the `Meshing` level. But nothing in `Modeling` ever builds a
  face with inner loops, a solid with void shells, or a compound, because the feature that would
  (a boolean returning a real B-rep, or an extrude accepting hole profiles) does not exist. Found
  by an explicit usage audit, not by a failing test — a test cannot catch an unreachable path.
- **`Topolith.Cli` and `Topolith.Studio` have no automated tests.** Both are thin front ends over
  the tested kernel (the CLI's own output is what caught bug #6 below), but "thin" is an assertion
  no test currently checks — argument parsing, primitive-spec strings like `sphere:3@5,5,5`, and
  export wiring are all verified only by running them by hand.
- **`Modeling`'s primitives never cache a parsed/tessellated result** — every `FaceTessellator` call
  re-tessellates from scratch. Fine at this project's scale; a real interactive modeler would cache
  per-face tessellation and invalidate only what actually changed.

## Real bugs this project's own tests caught, and how they were fixed

Kept here as evidence the test suites are load-bearing, not decorative — every one below was found
by running tests (or, in one case, the CLI itself), not by inspection.

1. **`SketchDocument.AddArc`'s implicit radius constraints captured a snapshot value instead of the
   arc's live radius** (`Topolith.Sketch`): a `RadiusConstraint` changing an arc's radius after
   creation left its start/end points still pinned to the *original* radius, since the two implicit
   constraints `AddArc` wired in used a plain `DistanceConstraint` against the value passed at
   construction time. Fixed by adding `PointDistanceEqualsRadiusConstraint`, which reads the arc's
   `Radius` property live on every residual evaluation. Caught by
   `RadiusConstraintChangesAnArcsRadiusAndItsEndpointsFollow`.
2. **`Extrude`'s bottom-cap face used the same edge-traversal direction as its adjacent side faces**
   (`Topolith.Modeling`) instead of the opposite one, so `Shell.IsClosed` failed for every extruded
   solid (each bottom edge was used forward twice, backward never, instead of once each way). Fixed
   by walking the bottom cap's wire in reverse array order with each edge itself reversed. Caught by
   `BoxIsWatertightAndHasTheExpectedVolume`.
3. **`PlanarFaceTessellator` never normalized a face's outer-loop winding when the face had no
   holes** (`Topolith.Meshing`): the hole-merging path normalized winding internally, but the
   no-holes fast path skipped straight to `EarClipping.Triangulate`, which requires CCW input —
   `Extrude`'s bottom cap (built with a deliberately reversed wire, see #2's fix and
   `Extrude`'s own docs) is exactly the case that hit this, causing `EarClipping` to find zero valid
   ears and throw. Fixed by always normalizing to CCW before triangulating and flipping the emitted
   triangle winding back afterward if a flip was needed. Caught by the same test as #2, after fixing it.
4. **`HolePolygonMerger`'s nearest-crossing search had an inverted min/max comparison** — `bestX`
   was initialized to `-Infinity` while the loop logic tried to track a *minimum*, so the very first
   valid candidate always failed the `x > bestX` check and was discarded, leaving no valid bridge
   candidate at all. Fixed by initializing to `+Infinity` and inverting the comparison. Caught by
   `SquareWithASquareHoleTriangulatesToTheAnnulusArea`.
5. **The bridge technique's exact zero-width slit gave `EarClipping` an ill-defined vertex** — two
   exactly-coincident, exactly-reversed edges at the bridge, which is topologically a valid simple
   polygon but leaves the convexity/point-in-triangle sign tests at that vertex numerically
   unreliable. Fixed by nudging the bridge's closing duplicate vertices apart by a tiny
   (`bridgeLength * 1e-6`) perpendicular epsilon. Caught by the same hole-merging tests as #4, after
   fixing it (the min/max fix alone still left this second, distinct failure).
6. **A degenerate near-zero-area triangle could pass `BspNode`'s own fan-triangulation filter
   (`1e-12` threshold) but fail `Vector3.Normalized()`'s zero-check (`Tolerance.Linear` = `1e-6`)
   later**, crashing whichever exporter called `Mesh.FaceNormal` on it — found via the CLI, not a
   unit test (`boolean subtract "box:10,10,10" "sphere:3@5,5,5" --out carved.stl` threw "cannot
   normalize a zero-length vector" partway through STL export, after printing a plausible triangle
   count and a *correct* volume). Fixed by raising `Mesh.AddTriangle`'s own filter threshold to
   `Tolerance.Linear`, matching `Normalized()`'s exactly, so nothing that passes the first guard can
   ever fail the second.
7. **Every planar cap face was oriented by two contradicting rules at once, and one of them was
   wrong** (`Topolith.Meshing`): `PlanarFaceTessellator` derived a face's outward direction from
   its wire's winding *and* `FaceTessellator` then flipped the result again for any face with
   `Face.Reversed` set. `Extrude`'s bottom cap is both — a reversed-flag face whose wire also runs
   backward — so it was flipped twice and ended up pointing **into** the solid, on every extruded
   solid and therefore on every box, cylinder and cone this kernel has ever produced.

   It survived a full suite of hand-computed-volume tests because a face lying in a plane through
   the world origin contributes exactly zero to the divergence-theorem volume integral whichever
   way it faces, and *every* primitive test sat its solid's base on z = 0. The symptom that finally
   exposed it was blamed on something else entirely: booleans between two axis-aligned boxes
   returned volumes off by ~3x, which was documented here for a long time as a suspected BSP
   degeneracy. It was not — the BSP was faithfully computing the right answer for an input mesh
   that was inside-out. Fixed by making `Face.Reversed` the single source of truth
   (`PlanarFaceTessellator` now always emits CCW with respect to the plane's own normal), which
   made all three box-vs-box boolean operations exact to the last digit. The regression guard is
   the one that would have caught it originally:
   `PrimitiveTests.EveryPrimitiveKeepsItsExactVolumeWhenMovedOffTheCoordinatePlanes`, which
   deliberately builds every primitive away from the coordinate planes.
8. **The BSP tree's blind "always split on the first remaining triangle" construction produced a
   75x triangle blowup** (`Topolith.Modeling`): the CLI case recorded here previously — subtracting
   a radius-3 sphere from a 10-unit box — emitted **434,604** triangles for a shape needing a few
   thousand. Two fixes, in the order they mattered: a plane-selection heuristic (`BspNode.ChoosePivot`,
   scoring a sample of candidate planes on straddle count and front/back balance) took it to
   289,216, and a bounding-box fast path (`BspNode.SplitByBox`, keeping whole every fragment that
   lies outside the clip solid's bounding box instead of descending thousands of planes with it)
   took it to **6,046** — with the volume unchanged to every digit it was already correct to. The
   second is the one that mattered, because the real pathology was asymmetry: 12 huge box triangles
   being shredded by one plane per sphere triangle. Guarded by
   `MeshBooleanTests.SubtractingAFinelyTessellatedSphereDoesNotBlowUpTheTriangleCount`.
9. **The CLI accepted numbers invariantly but printed them in the machine's own locale**
   (`Topolith.Cli`): input was already parsed with `CultureInfo.InvariantCulture`, but the
   mass-properties readout used the ambient culture, so on a comma-decimal machine the tool would
   accept `2.5` and print `10,0000` back — silently unparseable by any script consuming it, and
   invisible to anyone developing on en-US. Found by the first CLI test suite this project ever
   had (`CliTests.NumbersAreParsedInvariantlyRegardlessOfTheAmbientCulture`), written after the
   audit noted the CLI and Studio had no tests at all. Fixed by formatting output invariantly too;
   `Topolith.Studio` had the same asymmetry and got the same fix.
