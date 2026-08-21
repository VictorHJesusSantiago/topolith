namespace Topolith.Topology.Tests;

public class ShellClosureTests
{
    [Fact]
    public void AllFourTetrahedronFacesFormAClosedShell()
    {
        Face[] faces = TetrahedronFixture.BuildFaces();
        var shell = new Shell(faces);
        Assert.True(shell.IsClosed);
    }

    [Fact]
    public void RemovingOneFaceMakesTheShellOpen()
    {
        Face[] faces = TetrahedronFixture.BuildFaces();
        var shell = new Shell(faces[..3]);
        Assert.False(shell.IsClosed);
    }

    [Fact]
    public void ASingleFaceIsNeverClosed()
    {
        Face[] faces = TetrahedronFixture.BuildFaces();
        var shell = new Shell([faces[0]]);
        Assert.False(shell.IsClosed);
    }

    [Fact]
    public void SolidBuiltFromAClosedShellIsValid()
    {
        var solid = new Solid(new Shell(TetrahedronFixture.BuildFaces()));
        Assert.True(solid.IsValid);
    }

    [Fact]
    public void SolidBuiltFromAnOpenShellIsInvalid()
    {
        Face[] faces = TetrahedronFixture.BuildFaces();
        var solid = new Solid(new Shell(faces[..3]));
        Assert.False(solid.IsValid);
    }

    [Fact]
    public void ShellExposesEveryDistinctEdgeExactlyOnce()
    {
        var shell = new Shell(TetrahedronFixture.BuildFaces());
        Assert.Equal(6, shell.Edges.Count()); // a tetrahedron has 6 edges
    }

    [Fact]
    public void EmptyShellIsRejected()
    {
        Assert.Throws<ArgumentException>(() => new Shell([]));
    }
}
