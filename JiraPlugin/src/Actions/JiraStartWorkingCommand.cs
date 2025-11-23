using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;

namespace Loupedeck.JiraPlugin
{
    public class JiraStartWorkingCommand : PluginDynamicCommand
    {
        private readonly String jiraUrl = "https://hackatum-logi-studio.atlassian.net";
        private readonly String email = "w.baroudi@tum.de";
        private readonly String apiToken = "ATATT3xFfGF0HAI90YD4BRc6Ml90ypKu6ahu51M-fgH_jDeg7HSoYDRrjypC6BcYE9X69ICveX6L694Pop9DtGz67Za9ZkE7wsH7oB9BB2pYcoufITX3hL7EX-9GUgT1Yl5_cGV2VKvJOs1f-JgrSfAx5_ivbRgRfY_t6RzsfyjLXcbldEeYTPo=44063B91";
        private readonly String accountId = "712020:b7c952cb-e434-4828-94a7-3285013c5527";

        public JiraStartWorkingCommand()
            : base("Start Working", "Assign + In Progress", "Jira")
        {
        }

        protected override async void RunCommand(String actionParameter)
        {
            // 1) Get active Chrome URL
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
    set theURL to URL of active tab of front window
end tell
return theURL
");
            process.StandardInput.Close();

            var url = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();

            // 2) Validate Jira URL
            if (!url.StartsWith(jiraUrl + "/browse/"))
            {
                ShowChromeAlert("Not a Jira ticket.");
                return;
            }

            // 3) Extract issue key
            var match = Regex.Match(url, @"browse\/([A-Z]+-\d+)");
            if (!match.Success)
            {
                ShowChromeAlert("No ticket detected.");
                return;
            }

            var issueKey = match.Groups[1].Value;

            // 4) Jira API calls
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email}:{apiToken}"))
                );

            // Assign to you
            await client.PutAsync(
                $"{jiraUrl}/rest/api/3/issue/{issueKey}/assignee",
                new StringContent($@"{{ ""accountId"": ""{accountId}"" }}", Encoding.UTF8, "application/json")
            );

            // Move to In Progress (transition ID 21 is common)
            await client.PostAsync(
                $"{jiraUrl}/rest/api/3/issue/{issueKey}/transitions",
                new StringContent(@"{ ""transition"": { ""id"": ""21"" } }", Encoding.UTF8, "application/json")
            );

            // ✅ Refresh instead of opening a new tab
            var refresh = new Process();
            refresh.StartInfo.FileName = "osascript";
            refresh.StartInfo.Arguments = "-";
            refresh.StartInfo.UseShellExecute = false;
            refresh.StartInfo.RedirectStandardInput = true;
            refresh.StartInfo.CreateNoWindow = true;
            refresh.Start();

            refresh.StandardInput.Write(@"
tell application ""Google Chrome""
    tell active tab of front window to reload
end tell");
            refresh.StandardInput.Close();

            PluginLog.Info($"Started working on {issueKey}");
        }

        private void ShowChromeAlert(string message)
        {
            // ✅ Working Chrome alert
            var p = new Process();
            p.StartInfo.FileName = "osascript";
            p.StartInfo.Arguments = "-";
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.RedirectStandardInput = true;
            p.StartInfo.CreateNoWindow = true;
            p.Start();

            p.StandardInput.Write($@"
tell application ""Google Chrome""
    tell active tab of front window to execute javascript ""alert('{message}');""
end tell");
            p.StandardInput.Close();
        }
    }
}
