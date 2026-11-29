using System.Diagnostics;

public class ShellCommand{
    public ShellCommand()
    {
    
    }

    public async Task<(int ExitCode, string Output, string Error)> RunShellScriptAsync(string scriptPath, string arguments = "")
    {
        var processInfo = new ProcessStartInfo
        {
            FileName = "/bin/bash",
            ArgumentList = { scriptPath },
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        if (!string.IsNullOrWhiteSpace(arguments))
        {
            foreach (var arg in arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                processInfo.ArgumentList.Add(arg);
            }
        }

        using var process = new Process { StartInfo = processInfo };
        process.Start();

        // read output and error streams asynchronously to prevent deadlocks.
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        string output = await outputTask;
        string error = await errorTask;

        
        if (process.ExitCode == 0)
        {
            Console.WriteLine($"Success:\n{output}");
        }
        else
        {
            Console.Error.WriteLine($"Failed (Exit Code {process.ExitCode}):\n{error}");
        }

        return (process.ExitCode, output, error);
    }
}
