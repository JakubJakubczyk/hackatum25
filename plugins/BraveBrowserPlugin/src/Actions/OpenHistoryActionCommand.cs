using System;
using System.Diagnostics;

namespace Loupedeck.BraveBrowserPlugin
{
    public class BraveOpenHistoryCommand : PluginDynamicCommand
    {
        public BraveOpenHistoryCommand()
            : base("Open History", "Opens the history manager of the browser", "Brave Browser")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            var process = new Process();
            process.StartInfo.FileName = "osascript";
            process.StartInfo.Arguments = "-";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardInput = true;
            process.StartInfo.CreateNoWindow = true;
            process.Start();

            process.StandardInput.Write(@"
tell application ""Brave Browser""
    activate
    if (count windows) is 0 then
        make new window
    end if
    tell front window
        make new tab with properties {URL:""brave://history""}
    end tell
end tell");
            process.StandardInput.Close();
            process.WaitForExit();
        }
    }
}