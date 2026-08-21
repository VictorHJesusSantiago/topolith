using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Microsoft.Win32;
using Topolith.Io.Dxf;
using Topolith.Io.Step;
using Topolith.Io.Stl;
using Topolith.Meshing;
using Topolith.Modeling.Boolean;
using Topolith.Modeling.Primitives;
using Topolith.Topology;

namespace Topolith.Studio;

/// <summary>
/// A real, if intentionally minimal, modeling UI: create primitives, combine them with boolean
/// operations, orbit/zoom a live 3D preview, and export. <b>Stated scope limit</b>: no interactive
/// 2D sketch canvas here — building one (click-to-place sketch points/lines/arcs, drag to add
/// constraints, a live-updating preview as <c>Sketch.Solving.NewtonRaphsonSolver</c> re-solves on
/// every edit) is a substantial UI undertaking of its own, genuine follow-up work rather than
/// something this pass reaches; see <c>docs/ROADMAP.md</c>. Every primitive/boolean/export
/// operation this window exposes calls exactly the same <c>Topolith.Modeling</c>/<c>Io.*</c> APIs
/// the CLI does — this window is a thin, real front end over the same kernel, not a separate code
/// path with its own logic to keep in sync.
/// </summary>
public partial class MainWindow : Window
{
    private readonly List<Solid?> _solids = [];
    private readonly List<Mesh> _meshes = [];

    // Orbit-camera state: spherical coordinates around the origin.
    private double _cameraDistance = 24;
    private double _azimuth = Math.PI / 4;
    private double _elevation = Math.PI / 6;
    private Point _lastMousePosition;
    private bool _dragging;

    public MainWindow()
    {
        InitializeComponent();
        UpdateCamera();
    }

    private void AddPrimitiveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            double p1 = StudioScene.ParseParam(Param1Box.Text);
            double p2 = StudioScene.ParseParam(Param2Box.Text);
            double p3 = StudioScene.ParseParam(Param3Box.Text);
            string kind = ((System.Windows.Controls.ComboBoxItem)PrimitiveKindCombo.SelectedItem).Content!.ToString()!;

            Solid solid = StudioScene.CreatePrimitive(kind, p1, p2, p3);
            AddToScene(solid, FaceTessellator.TessellateSolid(solid));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Could not create solid", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        _solids.Clear();
        _meshes.Clear();
        SceneRoot.Children.Clear();
        MassPropertiesText.Text = "";
    }

    private void Union_Click(object sender, RoutedEventArgs e) => RunBoolean(MeshBoolean.Union);
    private void Subtract_Click(object sender, RoutedEventArgs e) => RunBoolean(MeshBoolean.Subtract);
    private void Intersect_Click(object sender, RoutedEventArgs e) => RunBoolean(MeshBoolean.Intersect);

    private void RunBoolean(Func<Mesh, Mesh, Mesh> op)
    {
        if (_meshes.Count < 2)
        {
            MessageBox.Show(this, "Add at least two solids first.", "Boolean", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            Mesh result = op(_meshes[^2], _meshes[^1]);
            AddToScene(null, result); // a boolean result is a mesh, not a B-rep Solid -- see MeshBoolean's docs
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Boolean operation failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddToScene(Solid? solid, Mesh mesh)
    {
        _solids.Add(solid);
        _meshes.Add(mesh);

        var geometry = StudioScene.ToGeometry3D(mesh);
        var material = new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(90, 140, 200)));
        var backMaterial = new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(140, 90, 90)));
        var model = new GeometryModel3D(geometry, material) { BackMaterial = backMaterial };
        SceneRoot.Children.Add(new ModelVisual3D { Content = model });

        MassPropertiesText.Text = StudioScene.DescribeScene(mesh, solid, _meshes.Count);
    }

    // ---- Export ----

    private void ExportStl_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetLastMesh(out Mesh mesh)) return;
        var dialog = new SaveFileDialog { Filter = "STL files (*.stl)|*.stl", FileName = "topolith-export.stl" };
        if (dialog.ShowDialog(this) == true)
        {
            using var stream = File.Create(dialog.FileName);
            StlWriter.WriteBinary(mesh, stream);
        }
    }

    private void ExportDxf_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetLastMesh(out Mesh mesh)) return;
        var dialog = new SaveFileDialog { Filter = "DXF files (*.dxf)|*.dxf", FileName = "topolith-export.dxf" };
        if (dialog.ShowDialog(this) == true)
        {
            using var writer = new StreamWriter(dialog.FileName);
            DxfWriter.WriteMesh(mesh, writer);
        }
    }

    private void ExportStep_Click(object sender, RoutedEventArgs e)
    {
        if (_solids.Count == 0 || _solids[^1] is not { } solid)
        {
            MessageBox.Show(this, "The last scene item is a boolean-operation result (a mesh, not a B-rep " +
                "solid) and cannot be exported to STEP -- export to STL or DXF instead.",
                "STEP export unavailable", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dialog = new SaveFileDialog { Filter = "STEP files (*.step)|*.step", FileName = "topolith-export.step" };
        if (dialog.ShowDialog(this) == true)
        {
            using var writer = new StreamWriter(dialog.FileName);
            StepWriter.Write(solid, writer, Path.GetFileName(dialog.FileName));
        }
    }

    private bool TryGetLastMesh(out Mesh mesh)
    {
        if (_meshes.Count == 0)
        {
            MessageBox.Show(this, "Add a solid first.", "Nothing to export", MessageBoxButton.OK, MessageBoxImage.Information);
            mesh = null!;
            return false;
        }
        mesh = _meshes[^1];
        return true;
    }

    // ---- Orbit camera ----

    private void Viewport_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _dragging = true;
        _lastMousePosition = e.GetPosition(Viewport);
        Viewport.CaptureMouse();
    }

    private void Viewport_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _dragging = false;
        Viewport.ReleaseMouseCapture();
    }

    private void Viewport_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_dragging) return;
        Point current = e.GetPosition(Viewport);
        double dx = current.X - _lastMousePosition.X;
        double dy = current.Y - _lastMousePosition.Y;
        _lastMousePosition = current;

        _azimuth -= dx * 0.01;
        _elevation = StudioScene.ClampElevation(_elevation - dy * 0.01);
        UpdateCamera();
    }

    private void Viewport_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        _cameraDistance = StudioScene.ClampDistance(_cameraDistance * (e.Delta > 0 ? 0.9 : 1.1));
        UpdateCamera();
    }

    private void UpdateCamera()
    {
        (Point3D position, Vector3D lookDirection) = StudioScene.OrbitCamera(_cameraDistance, _azimuth, _elevation);
        Camera.Position = position;
        Camera.LookDirection = lookDirection;
        Camera.UpDirection = new Vector3D(0, 1, 0);
    }
}
