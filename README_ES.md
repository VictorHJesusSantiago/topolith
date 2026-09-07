<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-README.md-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-README__PT.md-009C3B?style=for-the-badge)](README_PT.md)&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-Actual-C60B1E?style=for-the-badge)](README_ES.md)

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
        Un kernel CAD paramétrico, hecho desde cero en C#
```

---

[![C#](https://img.shields.io/badge/Lenguaje-C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET](https://img.shields.io/badge/Framework-.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Licencia](https://img.shields.io/badge/Licencia-MIT-2E7D32?style=for-the-badge)](LICENSE)
[![Sin Lib CAD](https://img.shields.io/badge/Sin%20Biblioteca%20CAD-Desde%20Cero-BF360C?style=for-the-badge)]()
[![Kernel](https://img.shields.io/badge/Kernel-Real%2C%20No%20es%20Un%20Juguete-6A1B9A?style=for-the-badge)]()

<br/>

> **Geometría B-rep, un solver de restricciones geométricas 2D, modelado sólido,**
> **operaciones booleanas basadas en malla y exportación real de STL/DXF/STEP — además**
> **de un CLI y una UI WPF. Ninguna biblioteca CAD debajo (sin OpenCascade, sin Parasolid).**

<br/>

![Pruebas](https://img.shields.io/badge/Pruebas-220-2E7D32?style=flat-square)
![Proyectos de Prueba](https://img.shields.io/badge/Proyectos%20de%20Prueba-10-512BD4?style=flat-square)
![Proyectos](https://img.shields.io/badge/Total%20de%20Proyectos-22-6A1B9A?style=flat-square)
![Libs Centrales](https://img.shields.io/badge/Bibliotecas%20Centrales-10-BF360C?style=flat-square)

</div>

---

## 📑 Índice de Contenidos

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ Sistema**
- [Visión General](#-visi%C3%B3n-general)
- [Arquitectura del Sistema](#-arquitectura-del-sistema)
- [Stack Tecnológico](#-stack-tecnol%C3%B3gico)
- [Patrones de Diseño](#-patrones-de-dise%C3%B1o-aplicados)
- [Estructura del Proyecto](#-estructura-del-proyecto)

**📦 Módulos**
- [Geometría & Topología](#-geometr%C3%ADa--topolog%C3%ADa)
- [Solver de Sketch](#-solver-de-sketch)
- [Meshing & Modelado](#-meshing--modelado)
- [Exportadores](#-exportadores)
- [CLI & Studio](#-cli--studio)

</td>
<td valign="top" width="50%">

**💼 Negocio**
- [Reglas de Negocio](#-reglas-de-negocio)
- [Requisitos Funcionales](#-requisitos-funcionales)
- [Requisitos No Funcionales](#-requisitos-no-funcionales)

**📐 Diseño**
- [Modelo de Datos](#-modelo-de-datos)
- [Flujos del Sistema](#-flujos-del-sistema)
- [Flujo de Boolean](#flujo-de-boolean)
- [Flujo de Exportación](#flujo-de-exportaci%C3%B3n)

**🔐 Seguridad y Operaciones**
- [Seguridad](#-seguridad)
- [Instalación & Ejecución](#-instalaci%C3%B3n--ejecuci%C3%B3n)
- [Pruebas Automatizadas](#-pruebas-automatizadas)
- [Métricas & Monitoreo](#-m%C3%A9tricas--monitoreo)
- [Limitaciones Conocidas](#-limitaciones-conocidas)

</td>
</tr>
</table>

---

</details>

## 🌟 Visión General

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

**Topolith** es un kernel CAD paramétrico hecho desde cero en C#: geometría B-rep, un solver de restricciones geométricas 2D, modelado sólido (extrude/revolve/primitivas), operaciones booleanas basadas en malla y exportación real de STL/DXF/STEP — además de un CLI y una UI de modelado WPF encima. Ninguna biblioteca CAD debajo (sin OpenCascade, sin Parasolid) — la matemática geométrica, la topología, el solver de restricciones y los exportadores están todos escritos a mano.

**220 pruebas pasando en 10 proyectos de prueba, 22 proyectos en total bajo una sola solución.**

### Qué hay realmente

| Capa | Qué hace |
|------|--------------|
| `Topolith.Geometry` | vectores/puntos, curvas (línea, círculo, arco), superficies analíticas, dos superficies de barrido, una transformación 4x4, un frame de plano |
| `Topolith.Topology` | el B-rep: Vertex → Edge → Wire → Face → Shell → Solid → Compound, con verificación real de cierre 2-manifold |
| `Topolith.Sketch` | un solver de restricciones geométricas 2D — 15 tipos de restricción, resuelto vía Levenberg-Marquardt sobre un Jacobiano numérico |
| `Topolith.Meshing` | triangulación por ear-clipping + fusión de agujeros; teselación adaptativa por cuerda-altura |
| `Topolith.Modeling` | extrude, revolve, hollow, cuatro primitivas, boolean de malla BSP-tree |
| `Topolith.Io.Stl/Dxf/Step` | STL binario+ASCII real, DXF R12 real, STEP ISO-10303-21 real (B-rep genuino) |
| `Topolith.Cli` | construir, combinar booleano, exportar, informar propiedades de masa |
| `Topolith.Studio` | app WPF: primitivas, booleanos, preview 3D orbital, exportación |

### 🎯 Objetivos del Sistema

| Objetivo | Descripción |
|-----------|-------------|
| 🔷 **Topología B-rep real** | Vertex → Edge → Wire → Face → Shell → Solid → Compound, check watertight |
| ✏️ **Solver de restricciones 2D** | 15 tipos, Levenberg-Marquardt sobre un Jacobiano numérico |
| 🧊 **Modelado sólido** | extrude (con agujeros pasantes), revolve, hollow, cuatro primitivas |
| 🔀 **Boolean de malla** | CSG BSP-tree en triángulos teselados (union/subtract/intersect) |
| 💾 **Exportadores reales** | STL, DXF R12 y B-rep STEP ISO-10303-21 genuino |
| 🎛️ **CLI + UI WPF** | construir/combinar/exportar/informar desde terminal o Topolith Studio |

---

</details>

## 🏗️ Arquitectura del Sistema

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

### Diagrama de Módulos

```mermaid
flowchart TB
    subgraph GEO["Topolith.Geometry\ncurvas · superficies · transformaciones"]
    end

    subgraph TOP["Topolith.Topology\nVertex · Edge · Face · Shell · Solid"]
    end

    subgraph SK["Topolith.Sketch\nsolver de restricciones"]
    end

    subgraph MESH["Topolith.Meshing\ntriangulación · teselación"]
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

### Diseño en Capas

```mermaid
flowchart LR
    subgraph IN["📦 Entrada"]
        A1["primitiva · params · sketch"]
    end
    subgraph CORE["⚙️ Kernel"]
        B1["topología → restricciones → modelado → boolean → malla"]
    end
    subgraph OUT["📦 Salida"]
        C1["STL · DXF · STEP · propiedades de masa"]
    end

    IN --> CORE --> OUT

    style IN fill:#1565C0,color:#fff
    style CORE fill:#2E7D32,color:#fff
    style OUT fill:#6A1B9A,color:#fff
```

---

</details>

## 🛠️ Stack Tecnológico

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

| Capa | Tecnología | Versión | Propósito |
|-------|-----------|---------|---------|
| 🧠 **Lenguaje** | C# | más reciente | Todos los módulos y pruebas |
| ⚙️ **Runtime** | .NET | actual | Build y ejecución multiplataforma |
| 🧪 **Ejecutor de pruebas** | .NET test / xunit | — | 220 pruebas en 10 proyectos |
| 🎨 **UI** | WPF | Windows | Topolith Studio (solo Windows) |
| 🧭 **Normas de build** | `Directory.Build.props` | — | avisos nullable como errores |
| 📦 **Solución** | `Topolith.slnx` | — | 22 proyectos bajo una solución |
| 💾 **Export** | STL / DXF / STEP | — | binario+ASCII real / R12 / ISO-10303-21 |

---

</details>

## 📐 Patrones de Diseño Aplicados

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

| Patrón | Dónde | Justificación |
|---------|-------|-----------|
| 🧩 **Bibliotecas en capas** | Geometry → Topology → Sketch/Meshing → Modeling → Io | cada capa construye sobre la de abajo, una responsabilidad |
| 🔷 **Jerarquía B-rep explícita** | Topology | sólidos estancos modelados como entidades anidadas, no geometría suelta |
| ✏️ **Solución con Jacobiano numérico** | Sketch | Levenberg-Marquardt sobre un Jacobiano numérico maneja 15 tipos de restricción |
| 🛡️ **Validación watertight** | Topology/CLI | check de cierre 2-manifold antes de exportar |
| 🔀 **CSG BSP-tree** | Modeling | booleans de malla vía particionado de triángulos por plano |
| 📦 **Sólidos basados en features** | Modeling | extrude/revolve/hollow/primitivas como operaciones discretas |
| 💾 **B-rep STEP genuino** | Io.Step | `ADVANCED_FACE`, `MANIFOLD_SOLID_BREP`, bordes/vértices compartidos |

---

</details>

## 📁 Estructura del Proyecto

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

```
topolith/
│
├── 📄 Topolith.slnx                # 22 proyectos, una solución
├── 📄 Directory.Build.props       # avisos nullable como errores
├── 📄 README.md                   # 🇺🇸 English (principal)
├── 📄 README_PT.md                # 🇧🇷 Português
├── 📄 README_ES.md                # 🇪🇸 Español
├── 📂 docs/
│   ├── 📄 ARCHITECTURE.md         # cómo funciona realmente cada módulo
│   └── 📄 ROADMAP.md              # alcance + todo bug real encontrado y corregido
│
├── 📂 src/
│   ├── 📂 Topolith.Geometry       # curvas, superficies, transformaciones
│   ├── 📂 Topolith.Topology       # Vertex → Edge → Face → Shell → Solid
│   ├── 📂 Topolith.Sketch         # solver de restricciones 2D
│   ├── 📂 Topolith.Meshing        # triangulación, teselación
│   ├── 📂 Topolith.Modeling       # extrude, revolve, hollow, boolean
│   ├── 📂 Topolith.Io.Stl         # STL binario + ASCII
│   ├── 📂 Topolith.Io.Dxf         # DXF R12
│   ├── 📂 Topolith.Io.Step        # B-rep STEP ISO-10303-21
│   ├── 📂 Topolith.Cli            # herramienta CLI
│   └── 📂 Topolith.Studio         # UI de modelado WPF
│
└── 📂 tests/                      # 10 proyectos de prueba · 220 pruebas
```

---

</details>

## 📦 Módulos del Sistema

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

### 🔷 Geometría & Topología

`Topolith.Geometry` — vectores/puntos, curvas (línea, círculo, arco), superficies analíticas (plano, cilindro, cono, esfera, toro) y dos superficies de barrido generales (extrusión lineal, revolución), una transformación 4x4, un frame de plano.

`Topolith.Topology` — el B-rep: Vertex → Edge → Wire → Face (con loops de agujeros) → Shell → Solid (con shells de vacío) → Compound, con verificación real de cierre 2-manifold.

### ✏️ Solver de Sketch

`Topolith.Sketch` — un solver de restricciones geométricas 2D — puntos/líneas/círculos/arcos, 15 tipos de restricción (coincidente, paralela, perpendicular, tangente, distancia, radio, ángulo, simétrica, ...), resuelto vía Levenberg-Marquardt sobre un Jacobiano numérico.

### 🧊 Meshing & Modelado

`Topolith.Meshing` — triangulación por ear-clipping + fusión de agujeros para caras planas, teselación adaptativa por cuerda-altura para superficies curvas.

`Topolith.Modeling` — Extrude (con agujeros pasantes), Revolve, Hollow (vacíos internos sellados), las cuatro primitivas (caja/cilindro/esfera/cono), y boolean de malla BSP-tree (union/subtract/intersect).

### 💾 Exportadores

`Topolith.Io.Stl` / `Topolith.Io.Dxf` / `Topolith.Io.Step` — STL binario+ASCII real, DXF R12 real (entidades de sketch 2D o malla `3DFACE` 3D), STEP ISO-10303-21 real (B-rep genuino: `ADVANCED_FACE`, `MANIFOLD_SOLID_BREP`, bordes/vértices compartidos).

### 🎛️ CLI & Studio

`Topolith.Cli` — herramienta de línea de comandos: construir una primitiva o combinar dos con booleano, exportar, informar propiedades de masa.

`Topolith.Studio` — app WPF: creación de primitivas, operaciones booleanas, un preview 3D orbital, exportación.

---

</details>

## 📋 Reglas de Negocio

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

| # | Regla | Aplicación |
|---|------|-------------|
| BR-01 | Ninguna biblioteca CAD debajo | sin OpenCascade, sin Parasolid — todo a mano |
| BR-02 | Los sólidos son estancos para exportar | verificación real de cierre 2-manifold |
| BR-03 | Toda curva/superficie es analítica (sin NURBS) | línea/círculo/arco + cinco superficies analíticas + barridos |
| BR-04 | Un booleano devuelve una malla, no un B-rep | exportado a STL/DXF, nunca STEP |
| BR-05 | Las restricciones se resuelven numéricamente | Levenberg-Marquardt sobre un Jacobiano numérico |
| BR-06 | El STEP es un B-rep genuino | `MANIFOLD_SOLID_BREP`, bordes/vértices compartidos |
| BR-07 | Los avisos nullable son errores | aplicado en `Directory.Build.props` |
| BR-08 | Nada afirmado está sin documentar | todo número viene de ejecutar el código |

---

</details>

## ✨ Requisitos Funcionales

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

| ID | Requisito | Prioridad | Estado |
|----|-------------|----------|--------|
| **RF-01** | Curvas: línea, círculo, arco + superficies de barrido | 🔴 Alta | ✅ Implementado |
| **RF-02** | Superficies analíticas: plano, cilindro, cono, esfera, toro | 🔴 Alta | ✅ Implementado |
| **RF-03** | Jerarquía B-rep completa con check de cierre manifold | 🔴 Alta | ✅ Implementado |
| **RF-04** | Solver de restricciones 2D (15 tipos de restricción) | 🔴 Alta | ✅ Implementado |
| **RF-05** | Triangulación planar (ear-clipping + fusión de agujeros) | 🟡 Media | ✅ Implementado |
| **RF-06** | Teselación curva (adaptativa por cuerda-altura) | 🟡 Media | ✅ Implementado |
| **RF-07** | Extrude con agujeros pasantes, Revolve, Hollow | 🔴 Alta | ✅ Implementado |
| **RF-08** | Cuatro primitivas (caja/cilindro/esfera/cono) | 🔴 Alta | ✅ Implementado |
| **RF-09** | Boolean de malla: union/subtract/intersect | 🔴 Alta | ✅ Implementado |
| **RF-10** | Export STL (binario + ASCII) | 🟡 Media | ✅ Implementado |
| **RF-11** | Export DXF R12 (sketch 2D o malla 3D) | 🟡 Media | ✅ Implementado |
| **RF-12** | Export STEP (B-rep genuino) | 🟡 Media | ✅ Implementado |
| **RF-13** | CLI + UI Studio WPF | 🟡 Media | ✅ Implementado |

---

</details>

## ⚙️ Requisitos No Funcionales

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

| ID | Categoría | Requisito | Objetivo |
|----|----------|-------------|--------|
| **RNF-01** | 📦 Dependencias | Cero bibliotecas CAD | toda geometría/topología/solvers/exportadores a mano |
| **RNF-02** | 🧪 Corrección | topología y booleanos verificados | 220 pruebas, 10 proyectos |
| **RNF-03** | 🛡️ Robustez | avisos nullable como errores | `Directory.Build.props` |
| **RNF-04** | 🎯 Fidelidad de export | formatos reales y conformes al estándar | STL/DXF/STEP verificados |
| **RNF-05** | 🔀 Portabilidad | core multiplataforma, UI WPF Windows | .NET en cualquier lugar, Studio en Windows |
| **RNF-06** | 🤝 Honestidad | alcance declarado-permanente documentado | ARCHITECTURE.md + ROADMAP.md |
| **RNF-07** | 🧩 Modularidad | bibliotecas en capas, responsabilidad única | Geometry → … → Io |
| **RNF-08** | ⚡ Rendimiento | utilizable en modelos reales | 220 pruebas en ~30s, booleanos BSP |

---

</details>

## 🗄️ Modelo de Datos

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

### Jerarquía B-rep

| Entidad | Propósito |
|--------|---------|
| Vertex | un punto en 3D |
| Edge | una curva entre vértices |
| Wire | una cadena cerrada de bordes |
| Face | una superficie acotada (con loops de agujeros) |
| Shell | un conjunto conectado de caras |
| Solid | una región cerrada (con shells de vacío) |
| Compound | múltiples cuerpos |

### Geometría

| Tipo | Elementos |
|------|----------|
| Curvas | línea, círculo, arco |
| Superficies | plano, cilindro, cono, esfera, toro |
| Barridos | extrusión lineal, revolución |
| Transformación | matriz 4x4, frame de plano |

### Solver de Restricciones

| Aspecto | Detalle |
|--------|--------|
| Entidades | puntos, líneas, círculos, arcos |
| Tipos de restricción | 15 (coincidente, paralela, perpendicular, tangente, distancia, radio, ángulo, simétrica, …) |
| Solver | Levenberg-Marquardt sobre un Jacobiano numérico |

---

</details>

## 🔄 Flujos del Sistema

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

### Flujo de Boolean

```mermaid
flowchart LR
    A["sólido A"] --> TES["teselar"]
    B["sólido B"] --> TES
    TES --> BSP["dividir triángulos por plano (BSP)"]
    BSP --> CSG["clasificar CSG (union/subtract/intersect)"]
    CSG --> MESH["malla resultante"]
    MESH --> VAL["check 2-manifold / volumen"]
    VAL --> EXP["exportar STL/DXF"]

    style A fill:#1565C0,color:#fff
    style B fill:#2E7D32,color:#fff
    style TES fill:#6A1B9A,color:#fff
    style BSP fill:#BF360C,color:#fff
    style CSG fill:#1a3a1a,color:#fff
    style MESH fill:#37474F,color:#fff
    style VAL fill:#4527A0,color:#fff
    style EXP fill:#37474F,color:#fff
```

### Flujo de Exportación

```mermaid
flowchart LR
    SOL["✅ sólido estanco"] --> CHK["check de cierre"]
    CHK --> STL["STL binario+ASCII"]
    CHK --> DXF["DXF R12 (3DFACE)"]
    CHK --> STEP["B-rep ISO-10303-21"]
    CHK --> PROP["propiedades de masa (área/volumen/bbox)"]

    style SOL fill:#1565C0,color:#fff
    style CHK fill:#2E7D32,color:#fff
    style STL fill:#6A1B9A,color:#fff
    style DXF fill:#BF360C,color:#fff
    style STEP fill:#1a3a1a,color:#fff
    style PROP fill:#37474F,color:#fff
```

---

</details>

## 🔐 Seguridad

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

### Controles Implementados

| Control | Implementación |
|---------|---------------|
| 🛡️ **Validación watertight** | check de cierre 2-manifold antes de exportar |
| 🧾 **Salida conforme al estándar** | STL/DXF/STEP escritos según especificación |
| 🧭 **Avisos nullable como errores** | tipado estricto en todo el kernel |

### Consideraciones de Seguridad Conocidas

| Consideración | Detalle |
|---------------|--------|
| 🖥️ **UI WPF solo Windows** | Topolith Studio compila/corre en Windows |
| 📄 **Sin payloads comprimidos** | STL/DXF/STEP son formatos de texto plano/binario |
| 🔀 **Boolean devuelve malla** | el resultado de un booleano no es un B-rep, así que no hay export STEP |

---

</details>

## 🚀 Instalación & Ejecución

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

### Probar

```bash
dotnet test Topolith.slnx          # 220 pruebas, ~30s
```

### Construir & Exportar una Caja

```bash
dotnet run --project src/Topolith.Cli -- box 10 20 5 --out part.step
```

### Combinar Dos Sólidos con Booleano

```bash
dotnet run --project src/Topolith.Cli -- boolean subtract "box:10,10,10" "sphere:3@5,5,5" --out carved.stl
```

### Abrir el Studio WPF (Windows)

```bash
dotnet run --project src/Topolith.Studio
```

### Ejemplo de Salida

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

## 🧪 Pruebas Automatizadas

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

```bash
dotnet test Topolith.slnx          # 220 pruebas en 10 proyectos de prueba
```

Las pruebas miden propiedades genuinas del kernel:

| Afirmación | Verificada por |
|-------|-------------|
| Los booleanos son correctos | volúmenes calculados a mano para casos disjuntos, curvos superpuestos y caras coincidentes |
| Los sólidos son estancos | checks de cierre 2-manifold |
| Los exportadores son correctos | salidas STL/DXF/STEP reales |
| El solver de restricciones funciona | calidad de solución en los 15 tipos de restricción |

Un bug de orientación de cara pasó desapercibido porque toda prueba de volumen por casualidad asentaba su sólido en z = 0 — encontrado y corregido, documentado en `docs/ROADMAP.md`.

---

</details>

## 📊 Métricas & Monitoreo

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

### Métricas del Código

| Métrica | Valor |
|--------|-------|
| Pruebas | 220 |
| Proyectos de prueba | 10 |
| Total de proyectos | 22 |
| Bibliotecas centrales | 10 |
| Deps CAD externas | 0 |
| Tiempo de prueba | ~30s |

### Insight del CLI

| Comando | Propósito |
|---------|---------|
| construir `caja/cilindro/esfera/cono` | crear una primitiva, informar propiedades de masa |
| `boolean <op> <a> <b>` | combinar dos sólidos, exportar resultado |
| `--out <fmt>` | export STL/DXF/STEP |

---

</details>

## ⚠️ Limitaciones Conocidas

<details>
<summary>▶️ <strong>Haz clic para expandir / contraer esta sección</strong></summary>

| Categoría | Problema | Estado |
|----------|-------|--------|
| 📈 **Sin NURBS** | toda curva es línea/círculo/arco; las superficies son analíticas + barridos | ➕ Declarado — sketches de cualquier otra cosa fuera de alcance |
| 🔀 **Boolean devuelve una malla** | no es un B-rep; exportable a STL/DXF, nunca STEP | ➕ Trade-off declarado (como el backend de malla de OpenSCAD) |
| 🔄 **Revolve solo 360°** | revolve de ángulo parcial (tapas planas) no implementado | ➕ Declarado |
| 🧊 **Sin fillets/chamfers/shelling** | extrude, revolve, cuatro primitivas son el conjunto completo de features | ➕ Declarado |
| 🔗 **Ningún booleano produce un Compound** | piezas divididas vuelven como una sola malla, no cuerpos separados | ➕ Declarado — necesita una pasada de componentes conectados |
| 🎨 **Sin editor de sketch interactivo** | los sketches se construyen en código (`SketchDocument`) | ➕ El solver es real e independiente de la UI |

</details>

---

<div align="center">

---

### 🧊 Topolith

*Un kernel CAD paramétrico, hecho desde cero en C#.*

[![C#](https://img.shields.io/badge/Built%20with-C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)]()
[![Desde Cero](https://img.shields.io/badge/Sin%20Biblioteca%20CAD-Desde%20Cero-BF360C?style=flat-square)]()
[![220](https://img.shields.io/badge/Pruebas-220-2E7D32?style=flat-square)]()
[![MIT](https://img.shields.io/badge/Licencia-MIT-2E7D32?style=flat-square)]()

<br/>

```
"Un kernel de geometría real son pequeños pasos: un sólido estanco, y un booleano más."
```

</div>
