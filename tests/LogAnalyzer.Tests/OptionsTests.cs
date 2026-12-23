namespace LogAnalyzer.Tests;

public class OptionsTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void TryParse_EmptyInputPath_ReturnsError(string path)
    {
        bool result = Options.TryParse([path, "a.log"], out Options? options, out string? error);

        Assert.False(result);
        Assert.Null(options);
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void TryParse_EmptyOutPath_ReturnsError(string outPath)
    {
        bool result = Options.TryParse(["--out", outPath, "a.log"], out Options? options, out string? error);

        Assert.False(result);
        Assert.Null(options);
        Assert.NotNull(error);
    }

    [Fact]
    public void TryParse_SameFileWrittenDifferently_KeepsFirstPath()
    {
        string[] args = ["a.log", "./a.log", "logs/../a.log", Path.GetFullPath("a.log"), "b.log"];

        bool result = Options.TryParse(args, out Options? options, out string? error);

        Assert.True(result);
        Assert.Null(error);
        Assert.Equal(["a.log", "b.log"], options!.Files);
    }

    [Theory]
    [InlineData("--out a.log a.log")]
    [InlineData("--out ./a.log a.log")]
    [InlineData("a.log --out ./a.log")]
    [InlineData("b.log ./a.log --out a.log")]
    public void TryParse_OutPathIsInputFile_ReturnsError(string commandLine)
    {
        bool result = Options.TryParse(commandLine.Split(' '), out Options? options, out string? error);

        Assert.False(result);
        Assert.Null(options);
        Assert.NotNull(error);
    }

    [Fact]
    public void TryParse_ValidOutPath_IsKept()
    {
        bool result = Options.TryParse(["--out", "report.json", "a.log"], out Options? options, out string? error);

        Assert.True(result);
        Assert.Null(error);
        Assert.Equal("report.json", options!.OutPath);
        Assert.Equal(["a.log"], options.Files);
    }
}
