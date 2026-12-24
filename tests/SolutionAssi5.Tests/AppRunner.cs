using System.Diagnostics;
using Xunit;

namespace SolutionAssi5.Tests;

/// <summary>
/// Runs the real program, with real keystrokes on its real menu, and reads what it printed. A test
/// that called a helper would prove the helper; this proves the thing a person runs.
/// </summary>
public static class AppRunner
{
    public static (int ExitCode, string Output) Run(string assemblyName, params string[] answers)
    {
        var assembly = Path.Combine(AppContext.BaseDirectory, assemblyName + ".dll");
        Assert.True(File.Exists(assembly), $"the app was not copied to {assembly}");

        var start = new ProcessStartInfo("dotnet", $"\"{assembly}\"")
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding = System.Text.Encoding.UTF8,
        };
        using var process = Process.Start(start)!;
        foreach (var answer in answers) process.StandardInput.WriteLine(answer);
        process.StandardInput.Close();

        var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        Assert.True(process.WaitForExit(30_000), "the program did not finish within 30 seconds");
        return (process.ExitCode, output);
    }
}
