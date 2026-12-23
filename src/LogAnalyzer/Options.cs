using System.Diagnostics.CodeAnalysis;

namespace LogAnalyzer;

public class Options
{
    private const int DefTop = 5;
    private const int DefParallel = 4;

    public int Parallel { get; }
    public int Top { get; }
    public string? OutPath { get; }
    public IReadOnlyList<string> Files { get; }

    private Options(int parallel, int top, string? outPath, List<string> files)
    {
        Parallel = parallel;
        Top = top;
        OutPath = outPath;
        Files = files;
    }

    public static bool TryParse(string[] args, [NotNullWhen(true)] out Options? options, out string? error)
    {
        int parallel = DefParallel;
        int top = DefTop;
        string? outPath = null;
        List<string> files = new();
        error = null;
        options = null;

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i].StartsWith("--"))
            {
                if (args[i] == "--parallel" && i < args.Length - 1)
                {
                    bool res = Int32.TryParse(args[i + 1], out int value);
                    if (res && value > 0)
                    {
                        parallel = value;
                        i++;
                    }
                    else
                    {
                        error = $"Invalid value for --parallel: {args[i + 1]}";
                        return false;
                    }
                }
                else if (args[i] == "--top" && i < args.Length - 1)
                {
                    bool res = Int32.TryParse(args[i + 1], out int value);

                    if (res && value > 0)
                    {
                        top = value;
                        i++;
                    }
                    else
                    {
                        error = $"Invalid value for --top: {args[i + 1]}";
                        return false;
                    }
                }
                else if (args[i] == "--out" && i < args.Length - 1)
                {
                    if (!args[i + 1].StartsWith("--"))
                    {
                        if (string.IsNullOrWhiteSpace(args[i + 1]))
                        {
                            error = $"Wrong value for --out: {args[i + 1]}";
                    
                            return false;
                        }
                        outPath = args[i + 1];
                        i++;
                    }
                    else
                    {
                        error = "Missing value for --out";
                        return false;
                    }
                }
                else
                {
                    if (args[i] == "--parallel" || args[i] == "--top" || args[i] == "--out")
                    {
                        error = $"Missing value for {args[i]}";
                    }
                    else
                    {
                        error = $"Unknown option: {args[i]}";
                    }

                    return false;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(args[i]))
                {
                    error = "Path cannot be empty";
                    
                    return false;
                }
                
                if (Directory.Exists(args[i]))
                {
                    try
                    {
                        IEnumerable<string> dFiles = Directory.GetFiles(args[i], "*.log")
                            .OrderBy(f => f, StringComparer.InvariantCultureIgnoreCase);
                        files.AddRange(dFiles);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        error = $"Access denied to {args[i]}";
                        return false;
                    }
                }
                else
                {
                    files.Add(args[i]);
                }
            }
        }

        if (files.Count != 0)
        {
            files = files.DistinctBy(Path.GetFullPath).ToList();

            if (outPath != null && files.Any(f => Path.GetFullPath(f) == Path.GetFullPath(outPath)))
            {
                error = $"Output file is also an input file: {outPath}";
                return false;
            }
            options = new(parallel, top, outPath, files);
            return true;
        }
        error = "No .log files found";
        return false;
    }
}