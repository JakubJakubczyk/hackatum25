from langchain_openai import ChatOpenAI
from langchain.schema import HumanMessage
from typing import Dict
from pydantic import BaseModel, Field

class GeneratedCommand(BaseModel):
    """A C# command to fulfill a user's description"""
    command_name: str = Field(..., description="Suggested command name, ending with 'Command', e.g., OpenWikipediaCommand")
    function_code: str = Field(..., description="Valid C# function implementing the command, with function signature `protected override async void RunCommand(String actionParameter)`")

llm = ChatOpenAI(model="gpt-4.1-mini")

# ---- NODES ----

def creator(input_text: str, app_name: str) -> Dict:
    """Turn natural language into a structured command"""
    prompt = f"""
    Your are given the command description below, and you need to generate a C# function that fulfills the description on MacOS.
    Rules:
    - Suggest a short command name that ends with 'Command'.
    - The function must be named `RunCommand` with the signature `protected override async void RunCommand(String actionParameter)`.
    - Store the name in `command_name` and the full function code in `function_code`.
    - The following is an example function for the request "Assign the current Jira ticket to me":
    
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
    
    Now, generate a command for {app_name} with the following description:
    "{input_text}"
    """
    chain = llm.with_structured_output(GeneratedCommand)
    response = chain.invoke([HumanMessage(content=prompt)])
    return {"command": response.content}


def validator(state: Dict) -> Dict:
    """Check whether the command is valid"""
    prompt = f"""
    Validate this command JSON:

    {state["command"]}

    Respond ONLY with "VALID" or "INVALID".
    """

    response = llm([HumanMessage(content=prompt)])
    state["valid"] = response.content.strip()
    return state


def tester(state: Dict) -> Dict:
    """Pretend to execute the command"""
    if state.get("valid") != "VALID":
        state["result"] = "❌ Command rejected"
    else:
        state["result"] = f"✅ Would execute: {state['command']}"
    return state


# ---- PIPELINE ----

def run_pipeline(text, app):
    state = creator(text, app)
    state = validator(state)
    state = tester(state)
    return state

if __name__ == "__main__":
    out = run_pipeline("Create a new file in vs code", "Visual Studio Code")
    print(out)