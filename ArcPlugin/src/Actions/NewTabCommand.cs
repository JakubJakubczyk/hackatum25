namespace Loupedeck.ArcPlugin
{
    using System;
    using System.Diagnostics;

    public class NewTabCommand : PluginDynamicCommand
    {
        public NewTabCommand()
            : base(displayName: "New Tab", description: "Opens a new tab in Arc", groupName: "Arc")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            // Use AppleScript to open a new tab in Arc
            var appleScript = @"
tell application ""Arc""
    if (count of windows) is 0 then
        make new window
    else
        tell front window to make new tab with properties {URL:""about:blank""}
    end if
    activate
end tell";

            var process = new System.Diagnostics.Process();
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

            PluginLog.Info($"Executed New Tab AppleScript. Exit Code: {process.ExitCode}");
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) => "New Tab";
    }
}
