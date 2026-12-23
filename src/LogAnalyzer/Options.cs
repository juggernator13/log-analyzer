using System.Diagnostics.CodeAnalysis;

namespace LogAnalyzer;

/// <summary>
/// Параметры командной строки.
/// </summary>
public class Options
{
    private const int DefTop = 5;
    private const int DefParallel = 4;

    /// <summary>
    /// Сколько файлов обрабатывать одновременно (<c>--parallel</c>, по умолчанию 4).
    /// </summary>
    public int Parallel { get; }

    /// <summary>
    /// Сколько позиций выводить в топах (<c>--top</c>, по умолчанию 5).
    /// </summary>
    public int Top { get; }

    /// <summary>
    /// Путь для отчёта JSON (<c>--out</c>) или <see langword="null"/>, если он не нужен.
    /// </summary>
    public string? OutPath { get; }

    /// <summary>
    /// Пути к файлам без повторов. Папки уже заменены файлами *.log из них.
    /// </summary>
    public IReadOnlyList<string> Files { get; }

    private Options(int parallel, int top, string? outPath, List<string> files)
    {
        Parallel = parallel;
        Top = top;
        OutPath = outPath;
        Files = files;
    }

    /// <summary>
    /// Разбирает аргументы и находит файлы *.log в указанных папках без учёта вложенных.
    /// </summary>
    /// <param name="args">Аргументы командной строки.</param>
    /// <param name="options">Параметры или <see langword="null"/> при ошибке.</param>
    /// <param name="error">Текст ошибки или <see langword="null"/> при успехе.</param>
    /// <returns><see langword="true"/>, если аргументы верны и указан хотя бы один файл.</returns>
    /// <exception cref="UnauthorizedAccessException">Нет прав на чтение указанной папки.</exception>
    /// <exception cref="IOException">Не удалось прочитать содержимое папки.</exception>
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
                if (Directory.Exists(args[i]))
                {
                    IEnumerable<string> dFiles = Directory.GetFiles(args[i], "*.log")
                        .OrderBy(f => f, StringComparer.InvariantCultureIgnoreCase);
                    files.AddRange(dFiles);
                }
                else
                {
                    files.Add(args[i]);
                }
            }
        }

        if (files.Count != 0)
        {
            files = files.Distinct().ToList();
            options = new(parallel, top, outPath, files);
            return true;
        }
        else
        {
            error = "No .log files found";
            return false;
        }
    }
}