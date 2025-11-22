namespace Loupedeck.ChromePlugin
{
    using System;
    using System.Diagnostics;

    public class OpenInstagramCommand : PluginDynamicCommand
    {
        public OpenInstagramCommand()
            : base(displayName: "Open Instagram", description: "Opens Instagram in a new tab", groupName: "Chrome")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            // Use AppleScript to open Instagram in Chrome
            var appleScript = @"
tell application ""Google Chrome""
    if (count of windows) is 0 then
        make new window
    end if
    tell front window to make new tab with properties {URL:""https://www.instagram.com""}
    activate
end tell";

            var process = new Process();
            process.StartInfo.FileName = "osascript";
            process.StartInfo.Arguments = "-"; // Read script from stdin
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardInput = true; // Enable stdin redirection
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.Start();

            // Write the script to stdin
            process.StandardInput.Write(appleScript);
            process.StandardInput.Close();
            
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (!string.IsNullOrEmpty(output))
            {
                PluginLog.Info($"AppleScript Output: {output}");
            }
            if (!string.IsNullOrEmpty(error))
            {
                PluginLog.Error($"AppleScript Error: {error}");
            }

            PluginLog.Info($"Executed Open Instagram AppleScript. Exit Code: {process.ExitCode}");
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) => "Open Instagram";
    }
}
