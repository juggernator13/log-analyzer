
namespace LogAnalyzer;

class Program
{
    static async Task<int> Main(string[] args)
    {
        if (!Options.TryParse(args, out Options? options, out string? error))
        {
            Console.WriteLine($"Error: {error}");
            return 1;
        }

        return 0;
    }
}
