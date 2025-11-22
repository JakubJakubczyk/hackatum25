using System;
using System.Diagnostics;

namespace Simulation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Simulating New Tab Command...");
            
            var appleScript = @"
tell application ""Google Chrome""
    if (count of windows) is 0 then
        make new window
    else
        tell front window to make new tab
    end if
    activate
end tell";

            var process = new Process();
            process.StartInfo.FileName = "osascript";
            process.StartInfo.Arguments = $"-e '{appleScript}'";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            
            try 
            {
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrEmpty(output)) Console.WriteLine($"Output: {output}");
                if (!string.IsNullOrEmpty(error)) Console.WriteLine($"Error: {error}");
                Console.WriteLine($"Exit Code: {process.ExitCode}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
        }
    }
}
