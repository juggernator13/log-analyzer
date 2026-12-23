namespace LogAnalyzer;

/// <summary>
/// Битая строка, показанная в отчёте как пример.
/// </summary>
/// <param name="LineNumber">Номер строки в файле, начиная с 1.</param>
/// <param name="Text">Исходный текст строки.</param>
public record BrokenLine(int LineNumber, string Text);