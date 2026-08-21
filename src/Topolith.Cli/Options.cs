using System.Globalization;

namespace Topolith.Cli;

/// <summary>Deliberately minimal hand-rolled argument parsing (no external CLI-parsing library) —
/// every command this tool has takes a small, fixed number of positional arguments plus one
/// optional <c>--out</c> flag, which does not warrant a dependency.</summary>
internal sealed class Options
{
    public List<string> PositionalStrings { get; } = [];
    public List<double> Positionals { get; } = [];
    public string? OutputPath { get; private set; }

    public static Options Parse(string[] args)
    {
        var opts = new Options();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--out")
            {
                if (i + 1 >= args.Length)
                {
                    throw new FormatException("--out requires a file path argument");
                }
                opts.OutputPath = args[++i];
                continue;
            }
            opts.PositionalStrings.Add(args[i]);
            if (double.TryParse(args[i], NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
            {
                opts.Positionals.Add(d);
            }
        }
        return opts;
    }

    public double[] RequirePositional(int count, string usage)
    {
        if (Positionals.Count != count)
        {
            throw new FormatException($"expected {count} numeric argument(s): {usage}");
        }
        return [.. Positionals];
    }
}
