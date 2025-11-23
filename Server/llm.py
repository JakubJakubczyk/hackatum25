from langchain_core.messages import HumanMessage
from typing import Dict
from pydantic import BaseModel, Field
from langchain_google_genai import ChatGoogleGenerativeAI
import os

llm = ChatGoogleGenerativeAI(
    model="gemini-3-pro-preview",
    api_key='AIzaSyBavPMbcvvtPVLs0i2lvGLXWjQ3QFkMkGk',
)

# Flash model for suggestions - faster and cheaper
llm_flash = ChatGoogleGenerativeAI(
    model="gemini-2.5-flash",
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
    score = response.validity_score
    print("Validaty score:", score)
    print("Validaty reasoning:", response)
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

async def suggest_shortcuts(app_name: str, bundle_id: str, num_suggestions: int = 5) -> list:
    """Generate shortcut/automation suggestions for a given app using LLM"""
    print(f"[DEBUG] Generating suggestions for {app_name} (bundle: {bundle_id})")
    
    # Build context about the app
    app_context = f'Application: "{app_name}"'
    if bundle_id:
        app_context += f'\nBundle ID: "{bundle_id}"'
        if app_name == "Antigravity":
            app_context += "\nThis is the Antigravity app, it is a fork of vs code from goolge like cursor. It is an IDE for building apps."
    
    prompt = f"""
    You are an automation expert helping users create useful shortcuts for their applications.
    
    {app_context}
    
    Based on this application information, suggest {num_suggestions} practical, commonly-useful automations that users might want to create.
    Use the bundle ID to identify the actual application if the name is ambiguous.
    
    For each suggestion, provide:
    - A concise name (3-5 words max)
    - A brief description of what it does (1-2 sentences)
    
    Focus on:
    - Common workflows users perform repeatedly
    - Time-saving automations
    - Productivity enhancements
    - Actions that are tedious to do manually
    
    Examples for different apps:
    - Chrome: "Save All Tabs", "Clear Browsing Data", "New Incognito Window"
    - Spotify: "Skip to Next Song", "Toggle Shuffle", "Like Current Song"
    - Cursor/VSCode: "New Terminal", "Save All Files", "Run Build Command"
    
    Return the suggestions as a JSON array with this structure:
    [
      {{"name": "Suggestion Name", "description": "What this automation does"}},
      ...
    ]
    """
    
    try:
        response = await llm_flash.ainvoke([HumanMessage(content=prompt)])
        
        # Extract JSON from response
        import json
        import re
        
        content = response.content
        
        # Handle structured response - extract text if it's a dict/list with 'text' field
        if isinstance(content, list) and len(content) > 0:
            if isinstance(content[0], dict) and 'text' in content[0]:
                content = content[0]['text']
        elif isinstance(content, dict) and 'text' in content:
            content = content['text']
        
        # Now try to find JSON array in the text
        if isinstance(content, str):
            json_match = re.search(r'\[[\s\S]*\]', content)
            if json_match:
                suggestions = json.loads(json_match.group(0))
                print(f"[DEBUG] Generated {len(suggestions)} suggestions")
                return suggestions
            else:
                print(f"[ERROR] No JSON found in LLM response. Content: {content[:200]}")
                # Return fallback suggestions
                return [
                    {"name": "Quick Action 1", "description": f"Common automation for {app_name}"},
                    {"name": "Quick Action 2", "description": f"Another useful shortcut for {app_name}"},
                    {"name": "Quick Action 3", "description": f"Productivity enhancement for {app_name}"}
                ]
        
        # Fallback
        print(f"[ERROR] Unexpected content type: {type(content)}")
        return [
            {"name": "Quick Action", "description": f"Useful automation for {app_name}"}
        ]
            
    except Exception as e:
        print(f"[ERROR] Suggestion generation failed: {str(e)}")
        import traceback
        traceback.print_exc()
        # Return fallback suggestions
        return [
            {"name": "Quick Action", "description": f"Useful automation for {app_name}"}
        ]