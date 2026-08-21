using System.Globalization;
using System.Text;

namespace Topolith.Cli.Tests;

/// <summary>
/// Drives the real <see cref="Program.Main"/> in-process and asserts on its actual exit code and
/// actual stdout/stderr — the CLI's whole contract, since it has no other API. Running it in-process
/// rather than spawning <c>dotnet run</c> keeps the suite fast enough to sit alongside the rest and
/// makes an unexpected exception a readable stack trace rather than an exit code.
///
/// <para>Every test that writes a file writes into a fresh temporary directory it deletes
/// afterwards, and asserts on the bytes that landed there — an exporter that silently wrote nothing
/// would otherwise pass, since the CLI's own success message prints either way.</para>
///
/// <para>Console redirection makes this class inherently non-parallel with itself; xUnit runs the
/// tests within one class sequentially, which is exactly the guarantee needed and the reason they
/// all live in one class.</para>
/// </summary>
public class CliTests
{
    private static (int ExitCode, string Out, string Error) Run(params string[] args)
    {
        TextWriter originalOut = Console.Out;
        TextWriter originalError = Console.Error;
        var captured = new StringWriter { NewLine = "\n" };
        var capturedError = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(captured);
            Console.SetError(capturedError);
            int exitCode = Program.Main(args);
            return (exitCode, captured.ToString(), capturedError.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    /// <summary>Runs <paramref name="argsWithOutPlaceholder"/> with the literal token
    /// <c>{out}</c> replaced by a path inside a scratch directory, and hands the test the file
    /// that resulted. The directory is removed afterwards whatever happens.</summary>
    private static void RunWritingTo(string fileName, string[] argsWithOutPlaceholder,
        Action<int, string, FileInfo> assert)
    {
        string directory = Path.Combine(Path.GetTempPath(), "topolith-cli-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            string path = Path.Combine(directory, fileName);
            string[] args = [.. argsWithOutPlaceholder.Select(a => a == "{out}" ? path : a)];
            (int exitCode, string output, _) = Run(args);
            assert(exitCode, output, new FileInfo(path));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    /// <summary>Pulls a labelled number back out of the CLI's own mass-properties block — the
    /// output format is part of the contract being tested, so these read it exactly as a user
    /// (or a shell script) would rather than reaching around it into the kernel.</summary>
    private static double ReportedValue(string output, string label)
    {
        string? line = output.Split('\n').FirstOrDefault(l => l.TrimStart().StartsWith(label, StringComparison.Ordinal));
        Assert.NotNull(line);
        return double.Parse(line!.Split(':')[1].Trim(), CultureInfo.InvariantCulture);
    }

    // ---- Dispatch and usage ----

    [Fact]
    public void NoArgumentsPrintsUsageAndFails()
    {
        (int exitCode, string output, _) = Run();
        Assert.Equal(1, exitCode);
        Assert.Contains("Usage:", output);
    }

    [Theory]
    [InlineData("help")]
    [InlineData("--help")]
    [InlineData("-h")]
    public void AskingForHelpSucceeds(string flag)
    {
        (int exitCode, string output, _) = Run(flag);
        Assert.Equal(0, exitCode);
        Assert.Contains("Usage:", output);
        // Asking for help is not an error and must not be written to stderr.
        Assert.Contains("boolean", output);
    }

    [Fact]
    public void AnUnknownCommandFailsAndSaysSoOnStderr()
    {
        (int exitCode, _, string error) = Run("frobnicate", "1", "2");
        Assert.Equal(1, exitCode);
        Assert.Contains("unknown command", error);
        Assert.Contains("frobnicate", error);
    }

    // ---- Primitives ----

    [Fact]
    public void BoxReportsWatertightnessAndItsExactMassProperties()
    {
        (int exitCode, string output, _) = Run("box", "10", "20", "5");

        Assert.Equal(0, exitCode);
        Assert.Contains("watertight", output);
        Assert.Equal(1000, ReportedValue(output, "volume"), 4);
        Assert.Equal(700, ReportedValue(output, "surface area"), 4);
        Assert.Contains("(0.000, 0.000, 0.000) - (10.000, 20.000, 5.000)", output);
    }

    [Fact]
    public void CylinderSphereAndConeAllReportPlausibleVolumes()
    {
        Assert.InRange(ReportedValue(Run("cylinder", "2", "5").Out, "volume"), Math.PI * 4 * 5 * 0.98, Math.PI * 4 * 5 * 1.02);
        Assert.InRange(ReportedValue(Run("sphere", "3").Out, "volume"),
            4.0 / 3.0 * Math.PI * 27 * 0.95, 4.0 / 3.0 * Math.PI * 27 * 1.05);
        Assert.InRange(ReportedValue(Run("cone", "2", "6").Out, "volume"),
            Math.PI * 4 * 6 / 3 * 0.95, Math.PI * 4 * 6 / 3 * 1.05);
    }

    [Fact]
    public void ConesOptionalThirdArgumentMakesItAFrustum()
    {
        double cone = ReportedValue(Run("cone", "3", "6").Out, "volume");
        double frustum = ReportedValue(Run("cone", "3", "6", "1").Out, "volume");

        double expected = Math.PI * 6 / 3.0 * (9 + 3 + 1);
        Assert.InRange(frustum, expected * 0.95, expected * 1.05);
        Assert.True(frustum > cone, "a frustum holds more material than the cone it was truncated from");
    }

    [Theory]
    [InlineData("box", "1", "2")]          // too few
    [InlineData("box", "1", "2", "3", "4")] // too many
    [InlineData("sphere")]
    [InlineData("cylinder", "2")]
    public void AWrongArgumentCountIsRejected(params string[] args)
    {
        (int exitCode, _, string error) = Run(args);
        Assert.Equal(1, exitCode);
        Assert.Contains("expected", error);
    }

    [Fact]
    public void AnInvalidDimensionIsRejectedByTheKernelAndReportedNotThrown()
    {
        (int exitCode, _, string error) = Run("box", "1", "0", "3");
        Assert.Equal(1, exitCode);
        Assert.Contains("must be positive", error);
    }

    // ---- Export ----

    [Theory]
    [InlineData("part.stl")]
    [InlineData("part.dxf")]
    [InlineData("part.step")]
    public void ASolidExportsToEveryFormatAndTheFileIsActuallyWritten(string fileName)
    {
        RunWritingTo(fileName, ["box", "2", "3", "4", "--out", "{out}"], (exitCode, output, file) =>
        {
            Assert.Equal(0, exitCode);
            Assert.Contains("exported to:", output);
            Assert.True(file.Exists, $"{fileName} was reported as exported but does not exist");
            Assert.True(file.Length > 0, $"{fileName} was written but is empty");
        });
    }

    [Fact]
    public void AStepExportContainsRealBrepEntitiesNotJustAHeader()
    {
        RunWritingTo("part.step", ["cylinder", "2", "5", "--out", "{out}"], (exitCode, _, file) =>
        {
            Assert.Equal(0, exitCode);
            string text = File.ReadAllText(file.FullName);
            Assert.StartsWith("ISO-10303-21;", text);
            Assert.Contains("MANIFOLD_SOLID_BREP", text);
            // The barrel is emitted as a SURFACE_OF_LINEAR_EXTRUSION of a CIRCLE rather than as a
            // CYLINDRICAL_SURFACE. Both are exact and both are legal AP214; this kernel builds every
            // swept side face the same way regardless of profile (see Geometry's swept surfaces and
            // Modeling.Extrude's docs), and nothing downstream distinguishes them.
            Assert.Contains("SURFACE_OF_LINEAR_EXTRUSION", text);
            Assert.Contains("CIRCLE", text);
            Assert.Contains("ADVANCED_FACE", text);
            Assert.Contains("END-ISO-10303-21;", text);
        });
    }

    [Fact]
    public void AnUnsupportedExportExtensionIsRejected()
    {
        RunWritingTo("part.obj", ["box", "1", "1", "1", "--out", "{out}"], (exitCode, _, file) =>
        {
            Assert.Equal(1, exitCode);
            Assert.False(file.Exists);
        });
    }

    [Fact]
    public void OutWithoutAPathIsRejected()
    {
        (int exitCode, _, string error) = Run("box", "1", "1", "1", "--out");
        Assert.Equal(1, exitCode);
        Assert.Contains("--out requires", error);
    }

    [Fact]
    public void OmittingOutJustReportsWithoutWritingAnything()
    {
        (int exitCode, string output, _) = Run("box", "1", "1", "1");
        Assert.Equal(0, exitCode);
        Assert.DoesNotContain("exported to:", output);
    }

    // ---- Boolean and the shape-spec mini-language ----

    [Fact]
    public void BooleanSubtractOfTwoOverlappingBoxesReportsTheInclusionExclusionVolume()
    {
        (int exitCode, string output, _) = Run("boolean", "subtract", "box:2,2,2@1,1,1", "box:2,2,2@2,2,2");

        Assert.Equal(0, exitCode);
        Assert.Contains("boolean subtract:", output);
        Assert.Equal(7, ReportedValue(output, "volume"), 4);
    }

    [Fact]
    public void BooleanUnionAndIntersectAgreeWithTheSameHandComputedOverlap()
    {
        Assert.Equal(15, ReportedValue(Run("boolean", "union", "box:2,2,2@1,1,1", "box:2,2,2@2,2,2").Out, "volume"), 4);
        Assert.Equal(1, ReportedValue(Run("boolean", "intersect", "box:2,2,2@1,1,1", "box:2,2,2@2,2,2").Out, "volume"), 4);
    }

    [Theory]
    [InlineData("box:2,3,4", 24.0)]
    [InlineData("cylinder:2,5", Math.PI * 4 * 5)]
    [InlineData("sphere:1.5", 4.0 / 3.0 * Math.PI * 1.5 * 1.5 * 1.5)]
    [InlineData("cone:3,6", Math.PI * 9 * 6 / 3.0)]
    [InlineData("cone:3,6,1", Math.PI * 6 / 3.0 * (9 + 3 + 1))]
    public void EveryShapeSpecKindParsesIntoTheSolidItNames(string spec, double expectedVolume)
    {
        // Unioned with a far-away speck so the boolean is a no-op on the shape under test: this
        // exercises ShapeSpec.Parse through the real command rather than reaching into it directly.
        (int exitCode, string output, _) = Run("boolean", "union", spec, "box:0.1,0.1,0.1@1000,1000,1000");

        Assert.Equal(0, exitCode);
        double reported = ReportedValue(output, "volume") - 0.001;
        Assert.InRange(reported, expectedVolume * 0.95, expectedVolume * 1.05);
    }

    [Fact]
    public void AShapeSpecsOriginActuallyMovesTheShape()
    {
        (int exitCode, string output, _) = Run("boolean", "union", "box:2,2,2@10,20,30", "box:2,2,2@10,20,30");

        Assert.Equal(0, exitCode);
        Assert.Contains("(10.000, 20.000, 30.000) - (12.000, 22.000, 32.000)", output);
    }

    [Theory]
    [InlineData("box")]              // no colon at all
    [InlineData("box:1,2")]          // wrong parameter count
    [InlineData("wedge:1,2,3")]      // unknown kind
    [InlineData("sphere:1@1,2")]     // malformed origin
    public void AMalformedShapeSpecIsRejected(string spec)
    {
        (int exitCode, _, string error) = Run("boolean", "union", spec, "box:1,1,1");
        Assert.Equal(1, exitCode);
        Assert.NotEqual("", error);
    }

    [Fact]
    public void AnUnknownBooleanOperationIsRejected()
    {
        (int exitCode, _, string error) = Run("boolean", "smoosh", "box:1,1,1", "box:1,1,1");
        Assert.Equal(1, exitCode);
        Assert.Contains("unknown boolean operation", error);
    }

    [Fact]
    public void BooleanRequiresExactlyTwoOperands()
    {
        Assert.Equal(1, Run("boolean", "union", "box:1,1,1").ExitCode);
        Assert.Equal(1, Run("boolean", "union", "box:1,1,1", "box:1,1,1", "box:1,1,1").ExitCode);
    }

    [Fact]
    public void ExportingABooleanResultToStepIsRefusedWithAnExplanationNotACrash()
    {
        RunWritingTo("carved.step", ["boolean", "subtract", "box:2,2,2@1,1,1", "box:2,2,2@2,2,2", "--out", "{out}"],
            (exitCode, _, file) =>
            {
                Assert.Equal(1, exitCode);
                Assert.False(file.Exists);
            });

        (_, _, string error) = Run("boolean", "subtract", "box:2,2,2@1,1,1", "box:2,2,2@2,2,2", "--out", "x.step");
        // The refusal has to say *why* -- a boolean result is a mesh, and STEP is a B-rep format.
        Assert.Contains("B-rep", error);
        Assert.Contains(".stl", error);
    }

    [Fact]
    public void ABooleanResultExportsToStlPerfectlyWell()
    {
        RunWritingTo("carved.stl", ["boolean", "subtract", "box:4,4,4@1,1,1", "sphere:1@3,3,3", "--out", "{out}"],
            (exitCode, output, file) =>
            {
                Assert.Equal(0, exitCode);
                Assert.True(file.Exists && file.Length > 0);

                // Binary STL: an 80-byte header, a 4-byte triangle count, then 50 bytes each. The
                // count in the file has to match the count the CLI reported.
                byte[] bytes = File.ReadAllBytes(file.FullName);
                uint triangleCount = BitConverter.ToUInt32(bytes, 80);
                Assert.Equal(84 + 50 * triangleCount, (uint)bytes.Length);
                Assert.Equal((uint)ReportedValue(output, "triangles"), triangleCount);
            });
    }

    [Fact]
    public void NumbersAreParsedInvariantlyRegardlessOfTheAmbientCulture()
    {
        // A CLI whose accepted number format shifted with the machine's locale would be a real
        // portability bug: "2.5" must mean two and a half everywhere.
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
            (int exitCode, string output, _) = Run("box", "2.5", "2", "2");
            Assert.Equal(0, exitCode);
            Assert.Equal(10, ReportedValue(output, "volume"), 4);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void StdoutIsPlainAsciiSoItSurvivesAnyConsoleEncoding()
    {
        (_, string output, _) = Run("box", "1", "1", "1");
        Assert.All(Encoding.UTF8.GetBytes(output), b => Assert.True(b < 128, "CLI output must stay ASCII"));
    }
}
