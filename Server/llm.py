from langchain_core.messages import HumanMessage
from typing import Dict
from pydantic import BaseModel, Field
from langchain_google_genai import ChatGoogleGenerativeAI
import os

llm = ChatGoogleGenerativeAI(
    model="gemini-3-pro-preview",
    api_key='AIzaSyBavPMbcvvtPVLs0i2lvGLXWjQ3QFkMkGk',
)
class GeneratedCommand(BaseModel):
    """A C# command to fulfill a user's description"""
    code: str = Field(..., description="Valid C# code implementing the command, placing logic in the specified placeholders")
    
class ValidationReport(BaseModel):
    """Result of command validation against initial prompt"""
    validity_score: int = Field(..., description='A score from 0 to 10 indicating how well the command meets the requirements. 0 means completely invalid, 10 means fully valid.')
    reasoning: str = Field(..., description="Brief explanation of the validity score")


# ---- NODES ----

async def creator(input_text: str, app_name: str, action_name: str) -> Dict:
    """Turn natural language into a structured command"""
    print(f"[DEBUG] Starting creator for action: {action_name}")
    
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
            : base("{action_name}", "{action_name} action", "{app_name}")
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
    Your are given the command description below, and you need to generate a C# class that fulfills the description on MacOS.
    Rules:
    - The implementation must follow the template below, implementing code in the placeholders /* COMMAND CODE HERE */, /* NEEDED IMPORTS HERE */.
    - Store the full implementation code in `code`.
    
    Template:
    { template }
    
    
    The following is an example RunCommand function for the request "Assign the current Jira ticket to me":
    {example}
    
    
    Now, generate a command for {app_name} with the following description:
    "{input_text}"
    """
    print(f"[DEBUG] invoking LLM chain...")
    try:
        chain = llm.with_structured_output(GeneratedCommand)
        response = await chain.ainvoke([HumanMessage(content=prompt)])
        print(f"[DEBUG] LLM response received successfully")
        state = {
            "app_name": app_name,
            "prompt": input_text,
            "command": response
        }
        return state
    except Exception as e:
        print(f"[ERROR] LLM invocation failed: {str(e)}")
        raise e


async def validator(state: Dict) -> Dict:
    """Check the validity of the generated command against the initial prompt"""
    app_name = state['app_name']
    prompt = f"""
    You are given a command description for "{app_name}" and a generated C# command function.
    Evaluate how well the command meets the requirements on a scale from 0 to 10.
    0 means completely invalid, 10 means fully valid.
    Provide the validity score in `validity_score`.
    Also provide a brief explanation of your reasoning in `reasoning`.

    Command Description:
    "{state['prompt']}"

    Generated Command:
    {state['command'].code}
    """
    chain = llm.with_structured_output(ValidationReport)
    response = await chain.ainvoke([HumanMessage(content=prompt)])
    score = response.content.validity_score
    print("Validaty score:", score)
    state["validation_report"] = response
    return state


"""Fix the command based on feedback"""
async def fixer(state: Dict) -> Dict:
    generated_code = state['command'].code
    reasoning = state['validation_report'].reasoning
    prompt = f"""
    You have generated a C# command for an application, but it has been evaluated with a low validity score.
    ```
    {generated_code}
    ```
    The reasoning for the low score is as follows:
    "{reasoning}"
    If this is a reasonable critique, adjust the command accordingly to better meet the original description, and make sure it works!!
    Provide the full corrected C# code in `code`.
    """
    
    chain = llm.with_structured_output(GeneratedCommand)
    response = await chain.ainvoke([HumanMessage(content=prompt)])
    
    state["command"] = response
    state["fixer_round"] = state.get("fixer_round", 0) + 1
    return state # then raise an error if round limit exceeded

# ---- PIPELINE ----

async def run_pipeline(description: str, app_name: str, action_name: str):
    """Run the pipeline to generate code"""
    print(f"[DEBUG] run_pipeline called with: {app_name}, {action_name}")
    state = await creator(description, app_name, action_name)
    result = await validator(state)
    while result['validation_report'].validity_score < 6 and result.get("fixer_round", 0) < 3:
        print(f"[DEBUG] Validation score {result['validation_report'].validity_score} is below threshold, invoking fixer...")
        result = await fixer(result)
        result = await validator(result)
    generated_command = result['command']
    print(f"[DEBUG] run_pipeline finished")
    return generated_command