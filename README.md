<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-Current-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-README__PT.md-009C3B?style=for-the-badge)](README_PT.md)&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-README__ES.md-C60B1E?style=for-the-badge)](README_ES.md)

</div>

---

<div align="center">

```
████████╗ ██████╗ ██████╗  ██████╗ ██╗     ██╗████████╗██╗  ██╗
╚══██╔══╝██╔═══██╗██╔══██╗██╔═══██╗██║     ██║╚══██╔══╝██║  ██║
   ██║   ██║   ██║██████╔╝██║   ██║██║     ██║   ██║   ███████║
   ██║   ██║   ██║██╔═══╝ ██║   ██║██║     ██║   ██║   ██╔══██║
   ██║   ╚██████╔╝██║     ╚██████╔╝███████╗██║   ██║   ██║  ██║
   ╚═╝    ╚═════╝ ╚═╝      ╚═════╝ ╚══════╝╚═╝   ╚═╝   ╚═╝  ╚═╝
        A parametric CAD kernel, built from scratch in C#
```

---

[![C#](https://img.shields.io/badge/Language-C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET](https://img.shields.io/badge/Framework-.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-2E7D32?style=for-the-badge)](LICENSE)
[![No CAD Lib](https://img.shields.io/badge/No%20CAD%20Library-From%20Scratch-BF360C?style=for-the-badge)]()
[![Kernel](https://img.shields.io/badge/Kernel-Real%2C%20Not%20a%20Toy-6A1B9A?style=for-the-badge)]()

<br/>

> **B-rep geometry, a 2D geometric constraint solver, solid modeling, mesh-based**
> **boolean operations, and real STL/DXF/STEP export — plus a CLI and a WPF UI.**
> **No CAD library underneath (no OpenCascade, no Parasolid).**

<br/>

![Tests](https://img.shields.io/badge/Tests-220-2E7D32?style=flat-square)
![Test Projects](https://img.shields.io/badge/Test%20Projects-10-512BD4?style=flat-square)
![Projects](https://img.shields.io/badge/Projects%20Total-22-6A1B9A?style=flat-square)
![Core Libs](https://img.shields.io/badge/Core%20Libraries-10-BF360C?style=flat-square)

</div>

---

## 📑 Table of Contents

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ System**
- [Overview](#-overview)
- [System Architecture](#-system-architecture)
- [Technology Stack](#-technology-stack)
- [Design Patterns](#-design-patterns-applied)
- [Project Structure](#-project-structure)

**📦 Modules**
- [Geometry & Topology](#-geometry--topology)
- [Sketch Solver](#-sketch-solver)
- [Meshing & Modeling](#-meshing--modeling)
- [Exporters](#-exporters)
- [CLI & Studio](#-cli--studio)

</td>
<td valign="top" width="50%">

**💼 Business**
- [Business Rules](#-business-rules)
- [Functional Requirements](#-functional-requirements)
- [Non-Functional Requirements](#-non-functional-requirements)

**📐 Design**
- [Data Model](#-data-model)
- [System Flows](#-system-flows)
- [Boolean Flow](#boolean-flow)
- [Export Flow](#export-flow)

**🔐 Security & Ops**
- [Security](#-security)
- [Installation & Execution](#-installation--execution)
- [Automated Tests](#-automated-tests)
- [Metrics & Monitoring](#-metrics--monitoring)
- [Known Limitations](#-known-limitations)

</td>
</tr>
</table>

---

</details>

## 🌟 Overview

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

**Topolith** is a parametric CAD kernel built from scratch in C#: B-rep geometry, a 2D geometric constraint solver, solid modeling (extrude/revolve/primitives), mesh-based boolean operations, and real STL/DXF/STEP export — plus a CLI and a WPF modeling UI on top. No CAD library underneath (no OpenCascade, no Parasolid) — the geometry math, the topology, the constraint solver, and the exporters are all hand-written.

**220 tests passing across 10 test projects, 22 projects total under one solution.**

### What's actually here

| Layer | What it does |
|------|--------------|
| `Topolith.Geometry` | vectors/points, curves (line, circle, arc), analytic surfaces, two swept surfaces, a 4x4 transform, a plane frame |
| `Topolith.Topology` | the B-rep: Vertex → Edge → Wire → Face → Shell → Solid → Compound, with a real 2-manifold closure check |
| `Topolith.Sketch` | a 2D geometric constraint solver — 15 constraint types, solved via Levenberg-Marquardt over a numeric Jacobian |
| `Topolith.Meshing` | ear-clipping + hole-merging triangulation; adaptive chord-height tessellation |
| `Topolith.Modeling` | extrude, revolve, hollow, four primitives, BSP-tree mesh boolean |
| `Topolith.Io.Stl/Dxf/Step` | real binary+ASCII STL, real DXF R12, real ISO-10303-21 STEP (genuine B-rep) |
| `Topolith.Cli` | build, boolean-combine, export, report mass properties |
| `Topolith.Studio` | WPF app: primitives, booleans, orbiting 3D preview, export |

### 🎯 System Objectives

| Objective | Description |
|-----------|-------------|
| 🔷 **Real B-rep topology** | Vertex → Edge → Wire → Face → Shell → Solid → Compound, watertight check |
| ✏️ **2D constraint solver** | 15 types, Levenberg-Marquardt over a numeric Jacobian |
| 🧊 **Solid modeling** | extrude (with through-holes), revolve, hollow, four primitives |
| 🔀 **Mesh boolean** | BSP-tree CSG on tessellated triangles (union/subtract/intersect) |
| 💾 **Real exporters** | STL, DXF R12, and genuine ISO-10303-21 STEP B-rep |
| 🎛️ **CLI + WPF UI** | build/combine/export/report from terminal or Topolith Studio |

---

</details>

## 🏗️ System Architecture

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Module Diagram

```mermaid
flowchart TB
    subgraph GEO["Topolith.Geometry\ncurves · surfaces · transforms"]
    end

    subgraph TOP["Topolith.Topology\nVertex · Edge · Face · Shell · Solid"]
    end

    subgraph SK["Topolith.Sketch\nconstraint solver"]
    end

    subgraph MESH["Topolith.Meshing\ntriangulation · tessellation"]
    end

    subgraph MOD["Topolith.Modeling\nextrude · revolve · hollow · boolean"]
    end

    subgraph IO["Topolith.Io\nSTL · DXF · STEP"]
    end

    subgraph CLI["Topolith.Cli"]
    end

    subgraph STU["Topolith.Studio (WPF)"]
    end

    TOP --> GEO
    SK --> GEO
    MESH --> TOP
    MOD --> TOP
    MOD --> MESH
    IO --> MOD
    CLI --> MOD
    CLI --> IO
    STU --> MOD
    STU --> IO

    style GEO fill:#1e3a5f,color:#fff,stroke:#4a90d9
    style TOP fill:#1a3a1a,color:#fff,stroke:#4caf50
    style SK fill:#3a2a1a,color:#fff,stroke:#ffb74d
    style MESH fill:#3a1a1a,color:#fff,stroke:#e57373
    style MOD fill:#2a1a3a,color:#fff,stroke:#ce93d8
    style IO fill:#1a3a3a,color:#fff,stroke:#4dd0e1
    style CLI fill:#37474F,color:#fff,stroke:#90a4ae
    style STU fill:#1c3a1c,color:#fff,stroke:#81c784
```

### Layered Design

```mermaid
flowchart LR
    subgraph IN["📦 Input"]
        A1["primitive · params · sketch"]
    end
    subgraph CORE["⚙️ Kernel"]
        B1["topology → constraints → modeling → boolean → mesh"]
    end
    subgraph OUT["📦 Output"]
        C1["STL · DXF · STEP · mass properties"]
    end

    IN --> CORE --> OUT

    style IN fill:#1565C0,color:#fff
    style CORE fill:#2E7D32,color:#fff
    style OUT fill:#6A1B9A,color:#fff
```

---

</details>

## 🛠️ Technology Stack

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| Layer | Technology | Version | Purpose |
|-------|-----------|---------|---------|
| 🧠 **Language** | C# | latest | All modules and tests |
| ⚙️ **Runtime** | .NET | current | Cross-platform build and run |
| 🧪 **Test runner** | .NET test / xunit | — | 220 tests across 10 projects |
| 🎨 **UI** | WPF | Windows | Topolith Studio (Windows only) |
| 🧭 **Build norms** | `Directory.Build.props` | — | nullable warnings as errors |
| 📦 **Solution** | `Topolith.slnx` | — | 22 projects under one solution |
| 💾 **Export** | STL / DXF / STEP | — | real binary+ASCII / R12 / ISO-10303-21 |

---

</details>

## 📐 Design Patterns Applied

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| Pattern | Where | Rationale |
|---------|-------|-----------|
| 🧩 **Layered libraries** | Geometry → Topology → Sketch/Meshing → Modeling → Io | each layer builds on the one below, one responsibility |
| 🔷 **Explicit B-rep hierarchy** | Topology | Waterproof solids modeled as nested entities, not loose geometry |
| ✏️ **Numeric Jacobian solve** | Sketch | Levenberg-Marquardt over a numeric Jacobian handles 15 constraint types |
| 🛡️ **Watertight validation** | Topology/CLI | 2-manifold closure check before export |
| 🔀 **BSP-tree CSG** | Modeling | mesh booleans via triangle plane-partitioning |
| 📦 **Feature-based solids** | Modeling | extrude/revolve/hollow/primitives as discrete operations |
| 💾 **Genuine STEP B-rep** | Io.Step | `ADVANCED_FACE`, `MANIFOLD_SOLID_BREP`, shared edges/vertices |

---

</details>

## 📁 Project Structure

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

```
topolith/
│
├── 📄 Topolith.slnx                # 22 projects, one solution
├── 📄 Directory.Build.props       # nullable warnings as errors
├── 📄 README.md                   # 🇺🇸 English (primary)
├── 📄 README_PT.md                # 🇧🇷 Português
├── 📄 README_ES.md                # 🇪🇸 Español
├── 📂 docs/
│   ├── 📄 ARCHITECTURE.md         # how each module actually works
│   └── 📄 ROADMAP.md              # scope + every real bug found and fixed
│
├── 📂 src/
│   ├── 📂 Topolith.Geometry       # curves, surfaces, transforms
│   ├── 📂 Topolith.Topology       # Vertex → Edge → Face → Shell → Solid
│   ├── 📂 Topolith.Sketch         # 2D constraint solver
│   ├── 📂 Topolith.Meshing        # triangulation, tessellation
│   ├── 📂 Topolith.Modeling       # extrude, revolve, hollow, boolean
│   ├── 📂 Topolith.Io.Stl         # binary + ASCII STL
│   ├── 📂 Topolith.Io.Dxf         # DXF R12
│   ├── 📂 Topolith.Io.Step        # ISO-10303-21 STEP B-rep
│   ├── 📂 Topolith.Cli            # CLI tool
│   └── 📂 Topolith.Studio         # WPF modeling UI
│
└── 📂 tests/                      # 10 test projects · 220 tests
```

---

</details>

## 📦 System Modules

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### 🔷 Geometry & Topology

`Topolith.Geometry` — vectors/points, curves (line, circle, arc), analytic surfaces (plane, cylinder, cone, sphere, torus) and two general swept surfaces (linear extrusion, revolution), a 4x4 transform, a plane frame.

`Topolith.Topology` — the B-rep: Vertex → Edge → Wire → Face (with hole loops) → Shell → Solid (with void shells) → Compound, with a real 2-manifold closure check.

### ✏️ Sketch Solver

`Topolith.Sketch` — a 2D geometric constraint solver — points/lines/circles/arcs, 15 constraint types (coincident, parallel, perpendicular, tangent, distance, radius, angle, symmetric, ...), solved via Levenberg-Marquardt over a numeric Jacobian.

### 🧊 Meshing & Modeling

`Topolith.Meshing` — ear-clipping + hole-merging triangulation for planar faces, adaptive chord-height tessellation for curved surfaces.

`Topolith.Modeling` — Extrude (with through-holes), Revolve, Hollow (sealed internal voids), the four primitives (box/cylinder/sphere/cone), and BSP-tree mesh boolean (union/subtract/intersect).

### 💾 Exporters

`Topolith.Io.Stl` / `Topolith.Io.Dxf` / `Topolith.Io.Step` — real binary+ASCII STL, real DXF R12 (2D sketch entities or 3D `3DFACE` mesh), real ISO-10303-21 STEP (genuine B-rep: `ADVANCED_FACE`, `MANIFOLD_SOLID_BREP`, shared edges/vertices).

### 🎛️ CLI & Studio

`Topolith.Cli` — command-line tool: build a primitive or boolean-combine two, export, report mass properties.

`Topolith.Studio` — WPF app: primitive creation, boolean ops, an orbiting 3D preview, export.

---

</details>

## 📋 Business Rules

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| # | Rule | Enforcement |
|---|------|-------------|
| BR-01 | No CAD library underneath | no OpenCascade, no Parasolid — all hand-written |
| BR-02 | Solids are watertight to export | real 2-manifold closure check |
| BR-03 | Every curve/surface is analytic (no NURBS) | line/circle/arc + five analytic surfaces + sweeps |
| BR-04 | A boolean returns a mesh, not a B-rep | exported to STL/DXF, never STEP |
| BR-05 | Constraints are solved numerically | Levenberg-Marquardt over a numeric Jacobian |
| BR-06 | STEP is genuine B-rep | `MANIFOLD_SOLID_BREP`, shared edges/vertices |
| BR-07 | Nullable warnings are errors | enforced in `Directory.Build.props` |
| BR-08 | Nothing claimed is undocumented | every number comes from running the code |

---

</details>

## ✨ Functional Requirements

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| **RF-01** | Curves: line, circle, arc + swept surfaces | 🔴 High | ✅ Implemented |
| **RF-02** | Analytic surfaces: plane, cylinder, cone, sphere, torus | 🔴 High | ✅ Implemented |
| **RF-03** | Full B-rep hierarchy with manifold closure check | 🔴 High | ✅ Implemented |
| **RF-04** | 2D constraint solver (15 constraint types) | 🔴 High | ✅ Implemented |
| **RF-05** | Planar triangulation (ear-clipping + hole-merging) | 🟡 Medium | ✅ Implemented |
| **RF-06** | Curved tessellation (adaptive chord-height) | 🟡 Medium | ✅ Implemented |
| **RF-07** | Extrude with through-holes, Revolve, Hollow | 🔴 High | ✅ Implemented |
| **RF-08** | Four primitives (box/cylinder/sphere/cone) | 🔴 High | ✅ Implemented |
| **RF-09** | Mesh boolean: union/subtract/intersect | 🔴 High | ✅ Implemented |
| **RF-10** | STL export (binary + ASCII) | 🟡 Medium | ✅ Implemented |
| **RF-11** | DXF R12 export (2D sketch or 3D mesh) | 🟡 Medium | ✅ Implemented |
| **RF-12** | STEP export (genuine B-rep) | 🟡 Medium | ✅ Implemented |
| **RF-13** | CLI + WPF Studio UI | 🟡 Medium | ✅ Implemented |

---

</details>

## ⚙️ Non-Functional Requirements

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| ID | Category | Requirement | Target |
|----|----------|-------------|--------|
| **RNF-01** | 📦 Dependencies | Zero CAD libraries | all geometry/topology/solvers/exporters hand-written |
| **RNF-02** | 🧪 Correctness | topology and booleans verified | 220 tests, 10 projects |
| **RNF-03** | 🛡️ Robustness | nullable warnings are errors | `Directory.Build.props` |
| **RNF-04** | 🎯 Export fidelity | real, standard-conformant formats | STL/DXF/STEP verified |
| **RNF-05** | 🔀 Portability | cross-platform core, Windows WPF UI | .NET everywhere, Studio on Windows |
| **RNF-06** | 🤝 Honesty | stated-permanent scope documented | ARCHITECTURE.md + ROADMAP.md |
| **RNF-07** | 🧩 Modularity | layered libraries, single responsibility | Geometry → … → Io |
| **RNF-08** | ⚡ Performance | usable on real models | 220 tests in ~30s, BSP booleans |

---

</details>

## 🗄️ Data Model

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### B-rep Hierarchy

| Entity | Purpose |
|--------|---------|
| Vertex | a point in 3D |
| Edge | a curve between vertices |
| Wire | a closed chain of edges |
| Face | a bounded surface (with hole loops) |
| Shell | a connected set of faces |
| Solid | a closed region (with void shells) |
| Compound | multiple bodies |

### Geometry

| Kind | Elements |
|------|----------|
| Curves | line, circle, arc |
| Surfaces | plane, cylinder, cone, sphere, torus |
| Sweeps | linear extrusion, revolution |
| Transform | 4x4 matrix, plane frame |

### Constraint Solver

| Aspect | Detail |
|--------|--------|
| Entities | points, lines, circles, arcs |
| Constraint types | 15 (coincident, parallel, perpendicular, tangent, distance, radius, angle, symmetric, …) |
| Solver | Levenberg-Marquardt over a numeric Jacobian |

---

</details>

## 🔄 System Flows

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Boolean Flow

```mermaid
flowchart LR
    A["solid A"] --> TES["tessellate"]
    B["solid B"] --> TES
    TES --> BSP["split triangles by plane (BSP)"]
    BSP --> CSG["CSG classify (union/subtract/intersect)"]
    CSG --> MESH["result mesh"]
    MESH --> VAL["2-manifold / volume check"]
    VAL --> EXP["export STL/DXF"]

    style A fill:#1565C0,color:#fff
    style B fill:#2E7D32,color:#fff
    style TES fill:#6A1B9A,color:#fff
    style BSP fill:#BF360C,color:#fff
    style CSG fill:#1a3a1a,color:#fff
    style MESH fill:#37474F,color:#fff
    style VAL fill:#4527A0,color:#fff
    style EXP fill:#37474F,color:#fff
```

### Export Flow

```mermaid
flowchart LR
    SOL["✅ watertight solid"] --> CHK["closure check"]
    CHK --> STL["binary+ASCII STL"]
    CHK --> DXF["DXF R12 (3DFACE)"]
    CHK --> STEP["ISO-10303-21 B-rep"]
    CHK --> PROP["mass properties (area/volume/bbox)"]

    style SOL fill:#1565C0,color:#fff
    style CHK fill:#2E7D32,color:#fff
    style STL fill:#6A1B9A,color:#fff
    style DXF fill:#BF360C,color:#fff
    style STEP fill:#1a3a1a,color:#fff
    style PROP fill:#37474F,color:#fff
```

---

</details>

## 🔐 Security

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Implemented Controls

| Control | Implementation |
|---------|---------------|
| 🛡️ **Watertight validation** | 2-manifold closure check before export |
| 🧾 **Standard-conformant output** | STL/DXF/STEP written to spec |
| 🧭 **Nullable warnings as errors** | strict typing across the kernel |

### Known Security Considerations

| Consideration | Detail |
|---------------|--------|
| 🖥️ **WPF UI is Windows-only** | Topolith Studio builds/run on Windows |
| 📄 **No compressed payloads** | STL/DXF/STEP are plain-text/binary formats |
| 🔀 **Boolean returns mesh** | a boolean result is not a B-rep, so no STEP export |

---

</details>

## 🚀 Installation & Execution

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Test

```bash
dotnet test Topolith.slnx          # 220 tests, ~30s
```

### Build & Export a Box

```bash
dotnet run --project src/Topolith.Cli -- box 10 20 5 --out part.step
```

### Boolean-Combine Two Solids

```bash
dotnet run --project src/Topolith.Cli -- boolean subtract "box:10,10,10" "sphere:3@5,5,5" --out carved.stl
```

### Launch the WPF Studio (Windows)

```bash
dotnet run --project src/Topolith.Studio
```

### Example Output

```
solid is valid (watertight).
  triangles:     132
  surface area:  700.0000
  volume:        1000.0000
  bounding box:  (0.000, 0.000, 0.000) - (10.000, 20.000, 5.000)
  exported to:   part.step
```

---

</details>

## 🧪 Automated Tests

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

```bash
dotnet test Topolith.slnx          # 220 tests across 10 test projects
```

The tests measure genuine properties of the kernel:

| Claim | Verified by |
|-------|-------------|
| Booleans are correct | hand-computed volumes for disjoint, overlapping curved, and coincident-face cases |
| Solids are watertight | 2-manifold closure checks |
| Exporters are correct | real STL/DXF/STEP outputs |
| Constraint solver works | solve quality across the 15 constraint types |

A face-orientation bug had gone undetected because every volume test happened to sit its solid on z = 0 — found and fixed, written up in `docs/ROADMAP.md`.

---

</details>

## 📊 Metrics & Monitoring

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Codebase Metrics

| Metric | Value |
|--------|-------|
| Tests | 220 |
| Test projects | 10 |
| Projects total | 22 |
| Core libraries | 10 |
| External CAD deps | 0 |
| Test wall time | ~30s |

### CLI Insight

| Command | Purpose |
|---------|---------|
| build `box/cylinder/sphere/cone` | create a primitive, report mass properties |
| `boolean <op> <a> <b>` | combine two solids, export result |
| `--out <fmt>` | STL/DXF/STEP export |

---

</details>

## ⚠️ Known Limitations

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| Category | Issue | Status |
|----------|-------|--------|
| 📈 **No NURBS** | every curve is line/circle/arc; surfaces are analytic + sweeps | ➕ Stated — sketches from anything else are out of scope |
| 🔀 **Boolean returns a mesh** | not a B-rep; exportable to STL/DXF, never STEP | ➕ Stated trade-off (like OpenSCAD's mesh backend) |
| 🔄 **Revolve is full-360° only** | partial-angle revolve (flat end caps) not implemented | ➕ Stated |
| 🧊 **No fillets/chamfers/shelling** | extrude, revolve, four primitives are the complete feature set | ➕ Stated |
| 🔗 **No boolean produces a Compound** | split pieces come back as one mesh, not separate bodies | ➕ Stated — needs a connected-component pass |
| 🎨 **No interactive sketch editor** | sketches are built in code (`SketchDocument`) | ➕ Solver is real and UI-independent |

</details>

---

<div align="center">

---

### 🧊 Topolith

*A parametric CAD kernel, built from scratch in C#.*

[![C#](https://img.shields.io/badge/Built%20with-C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)]()
[![From Scratch](https://img.shields.io/badge/No%20CAD%20Library-From%20Scratch-BF360C?style=flat-square)]()
[![220](https://img.shields.io/badge/Tests-220-2E7D32?style=flat-square)]()
[![MIT](https://img.shields.io/badge/License-MIT-2E7D32?style=flat-square)]()

<br/>

```
"A real geometry kernel is small steps: a watertight solid, then one more boolean."
```

</div>
