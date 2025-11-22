from langchain.schema import HumanMessage
from typing import Dict
from pydantic import BaseModel, Field
from langchain_google_genai import ChatGoogleGenerativeAI
import os

llm = ChatGoogleGenerativeAI(
    model="gemini-3-pro-preview",
    api_key=os.environ.get("GEMINI_API_KEY"),
)
class GeneratedCommand(BaseModel):
    """A C# command to fulfill a user's description"""
    command_name: str = Field(..., description="Suggested command name, ending with 'Command', e.g., OpenWikipediaCommand")
    code: str = Field(..., description="Valid C# code implementing the command, placing logic in the specified placeholders")
    
class ValidationResult(BaseModel):
    """Result of command validation against initial prompt"""
    validity_score: int = Field(..., description='A score from 0 to 10 indicating how well the command meets the requirements. 0 means completely invalid, 10 means fully valid.')


# ---- NODES ----

def creator(input_text: str, app_name: str) -> Dict:
    """Turn natural language into a structured command"""
    
    ## Function example
    example = f"""
    ```
    protected override async void RunCommand(String actionParameter)
        {{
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
            {{
                return;
            }}

            // 3) Extract issue key
            var match = Regex.Match(url, @"browse\/([A-Z]+-\d+)");
            if (!match.Success)
            {{
                return;
            }}

            var issueKey = match.Groups[1].Value;

            // 4) Jira API calls
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(Encoding.UTF8.GetBytes("${{email}}:${{apiToken}}"))
                );

            // Assign to you
            await client.PutAsync(
                "${{jiraUrl}}/rest/api/3/issue/${{issueKey}}/assignee",
                new StringContent($@"{{{{ ""accountId"": ""${{accountId}}}}"" }}", Encoding.UTF8, "application/json")
            );

            PluginLog.Info($"Started working on ${{issueKey}}");
        }}
        ```
    """
    
    template = f"""
    ```
/* NEEDED IMPORTS HERE */

namespace Loupedeck.JiraPlugin
{{
    public class TemplateCommand : PluginDynamicCommand
    {{
        private readonly String jiraUrl = "https://hackatum-logi-studio.atlassian.net";
        private readonly String email = "w.baroudi@tum.de";
        private readonly String apiToken = "ATATT3xFfGF0HAI90YD4BRc6Ml90ypKu6ahu51M-fgH_jDeg7HSoYDRrjypC6BcYE9X69ICveX6L694Pop9DtGz67Za9ZkE7wsH7oB9BB2pYcoufITX3hL7EX-9GUgT1Yl5_cGV2VKvJOs1f-JgrSfAx5_ivbRgRfY_t6RzsfyjLXcbldEeYTPo=44063B91";
        private readonly String accountId = "712020:b7c952cb-e434-4828-94a7-3285013c5527";

        public JiraStartWorkingCommand()
            : base("Start Working", "Assign + In Progress", "Jira")
        {{
        }}

        protected override async void RunCommand(String actionParameter)
        {{
            /* COMMAND CODE HERE */
        }}
    }}
}}
```
"""

    
    
    prompt = f"""
    Your are given the command description below, and you need to generate a C# function that fulfills the description on MacOS.
    Rules:
    - Suggest a short command name that ends with 'Command'.
    - The implementation must follow the template below, implementing code in the placeholders /* COMMAND CODE HERE */, /* NEEDED IMPORTS HERE */.
    - Store the name in `command_name` and the full implementation code in `code`.
    
    Template:
    { template }
    
    
    The following is an example RunCommand function for the request "Assign the current Jira ticket to me":
    {example}
    
    
    Now, generate a command for {app_name} with the following description:
    "{input_text}"
    """
    chain = llm.with_structured_output(GeneratedCommand)
    response = chain.invoke([HumanMessage(content=prompt)])
    
    return {"command": response.content, "prompt": input_text}


def validator(state: Dict) -> Dict:
    """Check the validity of the generated command against the initial prompt"""
    prompt = f"""
    You are given a command description and a generated C# command function.
    Evaluate how well the command meets the requirements on a scale from 0 to 10.
    0 means completely invalid, 10 means fully valid.
    Provide only the validity score.

    Command Description:
    "{state['prompt']}"

    Generated Command:
    {state['command'].function_code}
    """
    chain = llm.with_structured_output(ValidationResult)
    response = chain.invoke([HumanMessage(content=prompt)])
    score = response.content.validity_score
    print("Validaty score:", score)
    state["valid"] = True if score >= 6 else False
    return state



# ---- PIPELINE ----

def run_pipeline(text, app):
    state = creator(text, app)
    state = validator(state)
    return state

if __name__ == "__main__":
    out = run_pipeline("Create a new file in vs code", "Visual Studio Code")
    print(out)