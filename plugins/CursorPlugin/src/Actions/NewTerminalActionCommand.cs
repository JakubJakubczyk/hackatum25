using System;
using System.Diagnostics;
using Loupedeck;

namespace Loupedeck.JiraPlugin
{
    public class CursorNewTerminalCommand : PluginDynamicCommand
    {
        public CursorNewTerminalCommand()
            : base("New Terminal", "Opens a new terminal in Cursor", "Cursor")
        {
        }

        protected override async void RunCommand(String actionParameter)
        {
            var process = new Process();
            process.StartInfo.FileName = "osascript";
            process.StartInfo.Arguments = "-";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardInput = true;
            process.StartInfo.RedirectStandardOutput = false;
            process.StartInfo.CreateNoWindow = true;
            process.Start();

            // AppleScript to activate Cursor and send the default shortcut for New Terminal (Control + Shift + `)
            process.StandardInput.Write(@"
tell application ""Cursor""
    activate
end tell
delay 0.1
tell application ""System Events""
    keystroke ""`"" using {control down, shift down}
end tell
");
            process.StandardInput.Close();
            process.WaitForExit();
        }
    }
}