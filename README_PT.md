<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-README.md-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-Atual-009C3B?style=for-the-badge)](README_PT.md)&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-README__ES.md-C60B1E?style=for-the-badge)](README_ES.md)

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
        Um kernel CAD paramétrico, feito do zero em C#
```

---

[![C#](https://img.shields.io/badge/Linguagem-C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET](https://img.shields.io/badge/Framework-.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Licença](https://img.shields.io/badge/Licen%C3%A7a-MIT-2E7D32?style=for-the-badge)](LICENSE)
[![Sem Lib CAD](https://img.shields.io/badge/Sem%20Biblioteca%20CAD-Do%20Zero-BF360C?style=for-the-badge)]()
[![Kernel](https://img.shields.io/badge/Kernel-Real%2C%20N%C3%A3o%20%C3%A9%20Brinquedo-6A1B9A?style=for-the-badge)]()

<br/>

> **Geometria B-rep, um resolvedor de restrições geométricas 2D, modelagem sólida,**
> **operações booleanas baseadas em malha e exportação real de STL/DXF/STEP — além de um**
> **CLI e uma UI WPF. Nenhuma biblioteca CAD por baixo (sem OpenCascade, sem Parasolid).**

<br/>

![Testes](https://img.shields.io/badge/Testes-220-2E7D32?style=flat-square)
![Projetos de Teste](https://img.shields.io/badge/Projetos%20de%20Teste-10-512BD4?style=flat-square)
![Projetos](https://img.shields.io/badge/Total%20de%20Projetos-22-6A1B9A?style=flat-square)
![Libs Centrais](https://img.shields.io/badge/Bibliotecas%20Centrais-10-BF360C?style=flat-square)

</div>

---

## 📑 Índice

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ Sistema**
- [Visão Geral](#-vis%C3%A3o-geral)
- [Arquitetura do Sistema](#-arquitetura-do-sistema)
- [Stack Tecnológica](#-stack-tecnol%C3%B3gica)
- [Padrões de Projeto](#-padr%C3%B5es-de-projeto-aplicados)
- [Estrutura do Projeto](#-estrutura-do-projeto)

**📦 Módulos**
- [Geometria & Topologia](#-geometria--topologia)
- [Resolvedor de Sketch](#-resolvedor-de-sketch)
- [Meshing & Modelagem](#-meshing--modelagem)
- [Exportadores](#-exportadores)
- [CLI & Studio](#-cli--studio)

</td>
<td valign="top" width="50%">

**💼 Negócio**
- [Regras de Negócio](#-regras-de-neg%C3%B3cio)
- [Requisitos Funcionais](#-requisitos-funcionais)
- [Requisitos Não Funcionais](#-requisitos-n%C3%A3o-funcionais)

**📐 Design**
- [Modelo de Dados](#-modelo-de-dados)
- [Fluxos do Sistema](#-fluxos-do-sistema)
- [Fluxo de Boolean](#fluxo-de-boolean)
- [Fluxo de Exportação](#fluxo-de-exporta%C3%A7%C3%A3o)

**🔐 Segurança e Operações**
- [Segurança](#-seguran%C3%A7a)
- [Instalação & Execução](#-instala%C3%A7%C3%A3o--execu%C3%A7%C3%A3o)
- [Testes Automatizados](#-testes-automatizados)
- [Métricas & Monitoramento](#-m%C3%A9tricas--monitoramento)
- [Limitações Conhecidas](#-limita%C3%A7%C3%B5es-conhecidas)

</td>
</tr>
</table>

---

</details>

## 🌟 Visão Geral

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

**Topolith** é um kernel CAD paramétrico feito do zero em C#: geometria B-rep, um resolvedor de restrições geométricas 2D, modelagem sólida (extrude/revolve/primitivas), operações booleanas baseadas em malha e exportação real de STL/DXF/STEP — além de um CLI e uma UI de modelagem WPF por cima. Nenhuma biblioteca CAD por baixo (sem OpenCascade, sem Parasolid) — a matemática geométrica, a topologia, o resolvedor de restrições e os exportadores são todos escritos à mão.

**220 testes passando em 10 projetos de teste, 22 projetos no total sob uma única solução.**

### O que realmente está aqui

| Camada | O que faz |
|------|--------------|
| `Topolith.Geometry` | vetores/pontos, curvas (linha, círculo, arco), superfícies analíticas, duas superfícies de varredura, uma transformação 4x4, um frame de plano |
| `Topolith.Topology` | o B-rep: Vertex → Edge → Wire → Face → Shell → Solid → Compound, com verificação real de fechamento 2-manifold |
| `Topolith.Sketch` | um resolvedor de restrições geométricas 2D — 15 tipos de restrição, resolvido via Levenberg-Marquardt sobre um Jacobiano numérico |
| `Topolith.Meshing` | triangulação por ear-clipping + fusão de furos; tesselação adaptativa por corda-altura |
| `Topolith.Modeling` | extrude, revolve, hollow, quatro primitivas, boolean de malha BSP-tree |
| `Topolith.Io.Stl/Dxf/Step` | STL binário+ASCII real, DXF R12 real, STEP ISO-10303-21 real (B-rep genuíno) |
| `Topolith.Cli` | construir, combinar booleano, exportar, reportar propriedades de massa |
| `Topolith.Studio` | app WPF: primitivas, booleanos, preview 3D orbital, exportação |

### 🎯 Objetivos do Sistema

| Objetivo | Descrição |
|-----------|-------------|
| 🔷 **Topologia B-rep real** | Vertex → Edge → Wire → Face → Shell → Solid → Compound, check watertight |
| ✏️ **Resolvedor de restrições 2D** | 15 tipos, Levenberg-Marquardt sobre um Jacobiano numérico |
| 🧊 **Modelagem sólida** | extrude (com furos passantes), revolve, hollow, quatro primitivas |
| 🔀 **Boolean de malha** | CSG BSP-tree em triângulos tessellated (union/subtract/intersect) |
| 💾 **Exportadores reais** | STL, DXF R12 e B-rep STEP ISO-10303-21 genuíno |
| 🎛️ **CLI + UI WPF** | construir/combinar/exportar/reportar do terminal ou Topolith Studio |

---

</details>

## 🏗️ Arquitetura do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

### Diagrama de Módulos

```mermaid
flowchart TB
    subgraph GEO["Topolith.Geometry\ncurvas · superfícies · transformações"]
    end

    subgraph TOP["Topolith.Topology\nVertex · Edge · Face · Shell · Solid"]
    end

    subgraph SK["Topolith.Sketch\nresolvedor de restrições"]
    end

    subgraph MESH["Topolith.Meshing\ntriangulação · tesselação"]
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

### Design em Camadas

```mermaid
flowchart LR
    subgraph IN["📦 Entrada"]
        A1["primitiva · params · sketch"]
    end
    subgraph CORE["⚙️ Kernel"]
        B1["topologia → restrições → modelagem → boolean → malha"]
    end
    subgraph OUT["📦 Saída"]
        C1["STL · DXF · STEP · propriedades de massa"]
    end

    IN --> CORE --> OUT

    style IN fill:#1565C0,color:#fff
    style CORE fill:#2E7D32,color:#fff
    style OUT fill:#6A1B9A,color:#fff
```

---

</details>

## 🛠️ Stack Tecnológica

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

| Camada | Tecnologia | Versão | Propósito |
|-------|-----------|---------|---------|
| 🧠 **Linguagem** | C# | mais recente | Todos os módulos e testes |
| ⚙️ **Runtime** | .NET | atual | Build e execução cross-platform |
| 🧪 **Runner de testes** | .NET test / xunit | — | 220 testes em 10 projetos |
| 🎨 **UI** | WPF | Windows | Topolith Studio (somente Windows) |
| 🧭 **Normas de build** | `Directory.Build.props` | — | avisos nullable como erros |
| 📦 **Solução** | `Topolith.slnx` | — | 22 projetos sob uma solução |
| 💾 **Export** | STL / DXF / STEP | — | binário+ASCII real / R12 / ISO-10303-21 |

---

</details>

## 📐 Padrões de Projeto Aplicados

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

| Padrão | Onde | Justificativa |
|---------|-------|-----------|
| 🧩 **Bibliotecas em camadas** | Geometry → Topology → Sketch/Meshing → Modeling → Io | cada camada constrói sobre a de baixo, uma responsabilidade |
| 🔷 **Hierarquia B-rep explícita** | Topology | sólidos estanques modelados como entidades aninhadas, não geometria solta |
| ✏️ **Solução com Jacobiano numérico** | Sketch | Levenberg-Marquardt sobre um Jacobiano numérico lida com 15 tipos de restrição |
| 🛡️ **Validação watertight** | Topology/CLI | check de fechamento 2-manifold antes de exportar |
| 🔀 **CSG BSP-tree** | Modeling | booleans de malha via particionamento de triângulos por plano |
| 📦 **Sólidos baseados em features** | Modeling | extrude/revolve/hollow/primitivas como operações discretas |
| 💾 **B-rep STEP genuíno** | Io.Step | `ADVANCED_FACE`, `MANIFOLD_SOLID_BREP`, arestas/vértices compartilhados |

---

</details>

## 📁 Estrutura do Projeto

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

```
topolith/
│
├── 📄 Topolith.slnx                # 22 projetos, uma solução
├── 📄 Directory.Build.props       # avisos nullable como erros
├── 📄 README.md                   # 🇺🇸 English (principal)
├── 📄 README_PT.md                # 🇧🇷 Português
├── 📄 README_ES.md                # 🇪🇸 Español
├── 📂 docs/
│   ├── 📄 ARCHITECTURE.md         # como cada módulo realmente funciona
│   └── 📄 ROADMAP.md              # escopo + todo bug real encontrado e corrigido
│
├── 📂 src/
│   ├── 📂 Topolith.Geometry       # curvas, superfícies, transformações
│   ├── 📂 Topolith.Topology       # Vertex → Edge → Face → Shell → Solid
│   ├── 📂 Topolith.Sketch         # resolvedor de restrições 2D
│   ├── 📂 Topolith.Meshing        # triangulação, tesselação
│   ├── 📂 Topolith.Modeling       # extrude, revolve, hollow, boolean
│   ├── 📂 Topolith.Io.Stl         # STL binário + ASCII
│   ├── 📂 Topolith.Io.Dxf         # DXF R12
│   ├── 📂 Topolith.Io.Step        # B-rep STEP ISO-10303-21
│   ├── 📂 Topolith.Cli            # ferramenta CLI
│   └── 📂 Topolith.Studio         # UI de modelagem WPF
│
└── 📂 tests/                      # 10 projetos de teste · 220 testes
```

---

</details>

## 📦 Módulos do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

### 🔷 Geometria & Topologia

`Topolith.Geometry` — vetores/pontos, curvas (linha, círculo, arco), superfícies analíticas (plano, cilindro, cone, esfera, toro) e duas superfícies de varredura gerais (extrusão linear, revolução), uma transformação 4x4, um frame de plano.

`Topolith.Topology` — o B-rep: Vertex → Edge → Wire → Face (com loops de furos) → Shell → Solid (com shells de vazio) → Compound, com verificação real de fechamento 2-manifold.

### ✏️ Resolvedor de Sketch

`Topolith.Sketch` — um resolvedor de restrições geométricas 2D — pontos/linhas/círculos/arcos, 15 tipos de restrição (coincidente, paralela, perpendicular, tangente, distância, raio, ângulo, simétrica, ...), resolvido via Levenberg-Marquardt sobre um Jacobiano numérico.

### 🧊 Meshing & Modelagem

`Topolith.Meshing` — triangulação por ear-clipping + fusão de furos para faces planares, tesselação adaptativa por corda-altura para superfícies curvas.

`Topolith.Modeling` — Extrude (com furos passantes), Revolve, Hollow (vazios internos selados), as quatro primitivas (box/cilindro/esfera/cone), e boolean de malha BSP-tree (union/subtract/intersect).

### 💾 Exportadores

`Topolith.Io.Stl` / `Topolith.Io.Dxf` / `Topolith.Io.Step` — STL binário+ASCII real, DXF R12 real (entidades de sketch 2D ou malha `3DFACE` 3D), STEP ISO-10303-21 real (B-rep genuíno: `ADVANCED_FACE`, `MANIFOLD_SOLID_BREP`, arestas/vértices compartilhados).

### 🎛️ CLI & Studio

`Topolith.Cli` — ferramenta de linha de comando: construir uma primitiva ou combinar duas com boolean, exportar, reportar propriedades de massa.

`Topolith.Studio` — app WPF: criação de primitivas, operações booleanas, um preview 3D orbital, exportação.

---

</details>

## 📋 Regras de Negócio

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

| # | Regra | Aplicação |
|---|------|-------------|
| BR-01 | Nenhuma biblioteca CAD por baixo | sem OpenCascade, sem Parasolid — tudo à mão |
| BR-02 | Sólidos são estanques para exportar | verificação real de fechamento 2-manifold |
| BR-03 | Toda curva/superfície é analítica (sem NURBS) | linha/círculo/arco + cinco superfícies analíticas + varreduras |
| BR-04 | Um boolean retorna uma malha, não um B-rep | exportado para STL/DXF, nunca STEP |
| BR-05 | Restrições são resolvidas numericamente | Levenberg-Marquardt sobre um Jacobiano numérico |
| BR-06 | STEP é B-rep genuíno | `MANIFOLD_SOLID_BREP`, arestas/vértices compartilhados |
| BR-07 | Avisos nullable são erros | aplicado em `Directory.Build.props` |
| BR-08 | Nada afirmado é não documentado | todo número vem de rodar o código |

---

</details>

## ✨ Requisitos Funcionais

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

| ID | Requisito | Prioridade | Status |
|----|-------------|----------|--------|
| **RF-01** | Curvas: linha, círculo, arco + superfícies de varredura | 🔴 Alta | ✅ Implementado |
| **RF-02** | Superfícies analíticas: plano, cilindro, cone, esfera, toro | 🔴 Alta | ✅ Implementado |
| **RF-03** | Hierarquia B-rep completa com check de fechamento manifold | 🔴 Alta | ✅ Implementado |
| **RF-04** | Resolvedor de restrições 2D (15 tipos de restrição) | 🔴 Alta | ✅ Implementado |
| **RF-05** | Triangulação planar (ear-clipping + fusão de furos) | 🟡 Média | ✅ Implementado |
| **RF-06** | Tesselação curva (adaptativa por corda-altura) | 🟡 Média | ✅ Implementado |
| **RF-07** | Extrude com furos passantes, Revolve, Hollow | 🔴 Alta | ✅ Implementado |
| **RF-08** | Quatro primitivas (box/cilindro/esfera/cone) | 🔴 Alta | ✅ Implementado |
| **RF-09** | Boolean de malha: union/subtract/intersect | 🔴 Alta | ✅ Implementado |
| **RF-10** | Export STL (binário + ASCII) | 🟡 Média | ✅ Implementado |
| **RF-11** | Export DXF R12 (sketch 2D ou malha 3D) | 🟡 Média | ✅ Implementado |
| **RF-12** | Export STEP (B-rep genuíno) | 🟡 Média | ✅ Implementado |
| **RF-13** | CLI + UI Studio WPF | 🟡 Média | ✅ Implementado |

---

</details>

## ⚙️ Requisitos Não Funcionais

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

| ID | Categoria | Requisito | Alvo |
|----|----------|-------------|--------|
| **RNF-01** | 📦 Dependências | Zero bibliotecas CAD | toda geometria/topologia/resolvedores/exportadores à mão |
| **RNF-02** | 🧪 Correção | topologia e booleans verificados | 220 testes, 10 projetos |
| **RNF-03** | 🛡️ Robustez | avisos nullable são erros | `Directory.Build.props` |
| **RNF-04** | 🎯 Fidelidade de export | formatos reais e conformes ao padrão | STL/DXF/STEP verificados |
| **RNF-05** | 🔀 Portabilidade | core cross-platform, UI WPF Windows | .NET em qualquer lugar, Studio no Windows |
| **RNF-06** | 🤝 Honestidade | escopo declarado-permanente documentado | ARCHITECTURE.md + ROADMAP.md |
| **RNF-07** | 🧩 Modularidade | bibliotecas em camadas, responsabilidade única | Geometry → … → Io |
| **RNF-08** | ⚡ Performance | utilizável em modelos reais | 220 testes em ~30s, booleans BSP |

---

</details>

## 🗄️ Modelo de Dados

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

### Hierarquia B-rep

| Entidade | Propósito |
|--------|---------|
| Vertex | um ponto em 3D |
| Edge | uma curva entre vértices |
| Wire | uma cadeia fechada de arestas |
| Face | uma superfície limitada (com loops de furos) |
| Shell | um conjunto conectado de faces |
| Solid | uma região fechada (com shells de vazio) |
| Compound | múltiplos corpos |

### Geometria

| Tipo | Elementos |
|------|----------|
| Curvas | linha, círculo, arco |
| Superfícies | plano, cilindro, cone, esfera, toro |
| Varreduras | extrusão linear, revolução |
| Transformação | matriz 4x4, frame de plano |

### Resolvedor de Restrições

| Aspecto | Detalhe |
|--------|--------|
| Entidades | pontos, linhas, círculos, arcos |
| Tipos de restrição | 15 (coincidente, paralela, perpendicular, tangente, distância, raio, ângulo, simétrica, …) |
| Resolvedor | Levenberg-Marquardt sobre um Jacobiano numérico |

---

</details>

## 🔄 Fluxos do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

### Fluxo de Boolean

```mermaid
flowchart LR
    A["sólido A"] --> TES["tessellate"]
    B["sólido B"] --> TES
    TES --> BSP["dividir triângulos por plano (BSP)"]
    BSP --> CSG["classificar CSG (union/subtract/intersect)"]
    CSG --> MESH["malha resultante"]
    MESH --> VAL["check 2-manifold / volume"]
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

### Fluxo de Exportação

```mermaid
flowchart LR
    SOL["✅ sólido estanque"] --> CHK["check de fechamento"]
    CHK --> STL["STL binário+ASCII"]
    CHK --> DXF["DXF R12 (3DFACE)"]
    CHK --> STEP["B-rep ISO-10303-21"]
    CHK --> PROP["propriedades de massa (área/volume/bbox)"]

    style SOL fill:#1565C0,color:#fff
    style CHK fill:#2E7D32,color:#fff
    style STL fill:#6A1B9A,color:#fff
    style DXF fill:#BF360C,color:#fff
    style STEP fill:#1a3a1a,color:#fff
    style PROP fill:#37474F,color:#fff
```

---

</details>

## 🔐 Segurança

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

### Controles Implementados

| Controle | Implementação |
|---------|---------------|
| 🛡️ **Validação watertight** | check de fechamento 2-manifold antes de exportar |
| 🧾 **Saída conforme ao padrão** | STL/DXF/STEP escritos conforme especificação |
| 🧭 **Avisos nullable como erros** | tipagem estrita em todo o kernel |

### Considerações de Segurança Conhecidas

| Consideração | Detalhe |
|---------------|--------|
| 🖥️ **UI WPF é somente Windows** | Topolith Studio compila/roda no Windows |
| 📄 **Sem payloads comprimidos** | STL/DXF/STEP são formatos de texto puro/binário |
| 🔀 **Boolean retorna malha** | resultado de boolean não é um B-rep, logo sem export STEP |

---

</details>

## 🚀 Instalação & Execução

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

### Testar

```bash
dotnet test Topolith.slnx          # 220 testes, ~30s
```

### Construir & Exportar uma Box

```bash
dotnet run --project src/Topolith.Cli -- box 10 20 5 --out part.step
```

### Combinar Duas Sólidas com Boolean

```bash
dotnet run --project src/Topolith.Cli -- boolean subtract "box:10,10,10" "sphere:3@5,5,5" --out carved.stl
```

### Abrir o Studio WPF (Windows)

```bash
dotnet run --project src/Topolith.Studio
```

### Exemplo de Saída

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

## 🧪 Testes Automatizados

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

```bash
dotnet test Topolith.slnx          # 220 testes em 10 projetos de teste
```

Os testes medem propriedades genuínas do kernel:

| Alegação | Verificada por |
|-------|-------------|
| Booleans estão corretos | volumes calculados à mão para casos disjuntos, curvos sobrepostos e faces coincidentes |
| Sólidos são estanques | checks de fechamento 2-manifold |
| Exportadores estão corretos | saídas STL/DXF/STEP reais |
| O resolvedor de restrições funciona | qualidade de solução nos 15 tipos de restrição |

Um bug de orientação de face passara despercebido porque todo teste de volume por acaso assentava seu sólido em z = 0 — encontrado e corrigido, documentado em `docs/ROADMAP.md`.

---

</details>

## 📊 Métricas & Monitoramento

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

### Métricas do Código

| Métrica | Valor |
|--------|-------|
| Testes | 220 |
| Projetos de teste | 10 |
| Total de projetos | 22 |
| Bibliotecas centrais | 10 |
| Deps CAD externas | 0 |
| Tempo de teste | ~30s |

### Insight do CLI

| Comando | Propósito |
|---------|---------|
| construir `box/cilindro/esfera/cone` | criar uma primitiva, reportar propriedades de massa |
| `boolean <op> <a> <b>` | combinar duas sólidas, exportar resultado |
| `--out <fmt>` | export STL/DXF/STEP |

---

</details>

## ⚠️ Limitações Conhecidas

<details>
<summary>▶️ <strong>Clique para expandir / contrair esta seção</strong></summary>

| Categoria | Problema | Estado |
|----------|-------|--------|
| 📈 **Sem NURBS** | toda curva é linha/círculo/arco; superfícies são analíticas + varreduras | ➕ Declarado — sketches de qualquer outra coisa fora de escopo |
| 🔀 **Boolean retorna uma malha** | não é um B-rep; exportável para STL/DXF, nunca STEP | ➕ Trade-off declarado (como o backend de malha do OpenSCAD) |
| 🔄 **Revolve é somente 360°** | revolve de ângulo parcial (tampas chatas) não implementado | ➕ Declarado |
| 🧊 **Sem fillets/chamfers/shelling** | extrude, revolve, quatro primitivas são o conjunto completo de features | ➕ Declarado |
| 🔗 **Nenhum boolean produz um Compound** | peças divididas voltam como uma única malha, não corpos separados | ➕ Declarado — precisa de passada de componentes conectados |
| 🎨 **Sem editor de sketch interativo** | sketches são construídos em código (`SketchDocument`) | ➕ O resolvedor é real e independente de UI |

</details>

---

<div align="center">

---

### 🧊 Topolith

*Um kernel CAD paramétrico, feito do zero em C#.*

[![C#](https://img.shields.io/badge/Built%20with-C%23-512BD4?style=flat-square&logo=csharp&logoColor=white)]()
[![Do Zero](https://img.shields.io/badge/Sem%20Biblioteca%20CAD-Do%20Zero-BF360C?style=flat-square)]()
[![220](https://img.shields.io/badge/Testes-220-2E7D32?style=flat-square)]()
[![MIT](https://img.shields.io/badge/Licen%C3%A7a-MIT-2E7D32?style=flat-square)]()

<br/>

```
"Um kernel de geometria real são pequenos passos: um sólido estanque, e mais um boolean."
```

</div>
