using System;
using System.Diagnostics;

namespace Loupedeck.ChatGPTPlugin
{
    public class ChatGPTStartNewChatCommand : PluginDynamicCommand
    {
        public ChatGPTStartNewChatCommand()
            : base("Start New Chat", "Opens a new chat session in ChatGPT", "ChatGPT")
        {
        }

        protected override void RunCommand(String actionParameter)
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
tell application ""Google Chrome""
    activate
    open location ""https://chatgpt.com/""
end tell
");
            process.StandardInput.Close();
            
            process.WaitForExit();
        }
    }
}