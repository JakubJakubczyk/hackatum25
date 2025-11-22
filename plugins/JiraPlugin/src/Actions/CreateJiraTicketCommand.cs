using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Loupedeck.JiraPlugin
{
    public class CreateJiraTicketCommand : PluginDynamicCommand
    {
        public CreateJiraTicketCommand()
            : base("Create Jira Ticket", "Creates a Jira issue", "Jira")
        {
        }

        protected override async void RunCommand(String actionParameter)
        {
            var jiraUrl = "https://hackatum-logi-studio.atlassian.net";
            var email = "w.baroudi@tum.de";
            var apiToken = "ATATT3xFfGF0HAI90YD4BRc6Ml90ypKu6ahu51M-fgH_jDeg7HSoYDRrjypC6BcYE9X69ICveX6L694Pop9DtGz67Za9ZkE7wsH7oB9BB2pYcoufITX3hL7EX-9GUgT1Yl5_cGV2VKvJOs1f-JgrSfAx5_ivbRgRfY_t6RzsfyjLXcbldEeYTPo=44063B91"; // Jira Cloud API token

            var json = @"{
                ""fields"": {
                    ""project"": { ""key"": ""LST"" },
                    ""summary"": ""New ticket"",
                    ""issuetype"": { ""name"": ""Task"" }
                }
            }";

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email}:{apiToken}"))
                );

            var response = await client.PostAsync(
                $"{jiraUrl}/rest/api/3/issue",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();

            // extract key
            var key = System.Text.Json.JsonDocument.Parse(result)
                .RootElement.GetProperty("key").GetString();

            Process.Start(new ProcessStartInfo
            {
                FileName = $"{jiraUrl}/browse/{key}",
                UseShellExecute = true
            });

            PluginLog.Info($"Created Jira issue {key}");
        }
    }
}
