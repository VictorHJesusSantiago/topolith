namespace Topolith.Geometry.Tests;

public class Matrix4Tests
{
    [Fact]
    public void IdentityTransformLeavesPointUnchanged()
    {
        var p = new Point3(1, 2, 3);
        Assert.True(Matrix4.Identity.Transform(p).EqualsApprox(p));
    }

    [Fact]
    public void TranslationMovesAPointByTheOffset()
    {
        var m = Matrix4.Translation(new Vector3(5, -3, 2));
        var result = m.Transform(new Point3(1, 1, 1));
        Assert.True(result.EqualsApprox(new Point3(6, -2, 3)));
    }

    [Fact]
    public void RotationNinetyDegreesAboutZMapsXAxisToYAxis()
    {
        var m = Matrix4.Rotation(Vector3.UnitZ, Math.PI / 2);
        var result = m.Transform(new Point3(1, 0, 0));
        Assert.True(result.EqualsApprox(new Point3(0, 1, 0), 1e-9));
    }

    [Fact]
    public void RotationPreservesDistanceFromTheAxis()
    {
        var m = Matrix4.Rotation(new Vector3(1, 1, 1).Normalized(), 1.234);
        var p = new Point3(3, -1, 2);
        var result = m.Transform(p);
        Assert.Equal(p.DistanceTo(Point3.Origin), result.DistanceTo(Point3.Origin), 8);
    }

    [Fact]
    public void ThenComposesTransformsInApplicationOrder()
    {
        // Translate by (1,0,0) then rotate 90deg about Z: (0,0,0) -> (1,0,0) -> (0,1,0).
        var translate = Matrix4.Translation(new Vector3(1, 0, 0));
        var rotate = Matrix4.Rotation(Vector3.UnitZ, Math.PI / 2);
        var combined = translate.Then(rotate);
        var result = combined.Transform(Point3.Origin);
        Assert.True(result.EqualsApprox(new Point3(0, 1, 0), 1e-9));
    }

    [Fact]
    public void InverseUndoesATransform()
    {
        var m = Matrix4.Translation(new Vector3(3, -2, 7))
            .Then(Matrix4.Rotation(new Vector3(0, 1, 0), 0.7))
            .Then(Matrix4.Scale(2, 2, 2));
        var p = new Point3(1.5, -4.2, 0.3);
        var roundTripped = m.Then(m.Inverse()).Transform(p);
        Assert.True(roundTripped.EqualsApprox(p, 1e-8));
    }

    [Fact]
    public void SingularMatrixInverseThrows()
    {
        var singular = Matrix4.Scale(0, 1, 1); // collapses X entirely
        Assert.Throws<InvalidOperationException>(() => singular.Inverse());
    }

    [Fact]
    public void FromFrameMapsLocalOriginAndAxesToTheGivenFrame()
    {
        var origin = new Point3(10, 20, 30);
        var m = Matrix4.FromFrame(origin, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ);
        Assert.True(m.Transform(Point3.Origin).EqualsApprox(origin));
        Assert.True(m.Transform(new Point3(1, 0, 0)).EqualsApprox(origin + Vector3.UnitX));
    }

    [Fact]
    public void TransformDirectionIgnoresTranslation()
    {
        var m = Matrix4.Translation(new Vector3(100, 200, 300));
        var d = m.TransformDirection(Vector3.UnitX);
        Assert.True(d.EqualsApprox(Vector3.UnitX));
    }
}
