using System;
using System.Diagnostics;

namespace Loupedeck.BraveBrowserPlugin
{
    public class OpenNewTabCommand : PluginDynamicCommand
    {
        private readonly String jiraUrl = "https://hackatum-logi-studio.atlassian.net";
        private readonly String email = "w.baroudi@tum.de";
        private readonly String apiToken = "ATATT3xFfGF0HAI90YD4BRc6Ml90ypKu6ahu51M-fgH_jDeg7HSoYDRrjypC6BcYE9X69ICveX6L694Pop9DtGz67Za9ZkE7wsH7oB9BB2pYcoufITX3hL7EX-9GUgT1Yl5_cGV2VKvJOs1f-JgrSfAx5_ivbRgRfY_t6RzsfyjLXcbldEeYTPo=44063B91";
        private readonly String accountId = "712020:b7c952cb-e434-4828-94a7-3285013c5527";

        public OpenNewTabCommand()
            : base("Open Tab", "Create an action to open new tab in the browser", "Brave Browser")
        {
        }

        protected override async void RunCommand(String actionParameter)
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
    if (count of windows) = 0 then
        make new window
    else
        make new tab at end of tabs of front window
    end if
    activate
end tell
");
            process.StandardInput.Close();
            process.WaitForExit();
        }
    }
}