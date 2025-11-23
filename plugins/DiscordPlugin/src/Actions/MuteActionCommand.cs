using System;
using System.Diagnostics;

namespace Loupedeck.DiscordPlugin
{
    public class DiscordMuteCommand : PluginDynamicCommand
    {
        public DiscordMuteCommand()
            : base("Mute", "Toggle mute on Discord", "Discord")
        {
        }

        protected override async void RunCommand(String actionParameter)
        {
            var process = new Process();
            process.StartInfo.FileName = "osascript";
            process.StartInfo.Arguments = "-";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardInput = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.CreateNoWindow = true;
            process.Start();

            process.StandardInput.Write(@"
tell application ""Discord""
    activate
    tell application ""System Events""
        keystroke ""m"" using {command down, shift down}
    end tell
end tell
");
            process.StandardInput.Close();

            process.WaitForExit();
        }
    }
}