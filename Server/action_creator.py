"""
Plugin Creator Module
Handles the creation, management, and deletion of plugins
"""

import uuid
from typing import Dict, Any, Optional
from datetime import datetime


import os
import uuid
import shutil
from typing import Dict, Any, Optional
from datetime import datetime
from pathlib import Path
import os
import uuid
import shutil
import json
import requests
import asyncio
from typing import Dict, Any, Optional, List
from datetime import datetime
from pathlib import Path

# Default API key from user session (fallback)
DEFAULT_API_KEY = "AIzaSyD57DKLex83BNJaxRafqsnRHx7b6dBaDok"

class PluginCreator:
    """
    Main class for creating and managing plugins using Google Gemini via REST API
    """
    
    def __init__(self):
        """Initialize the plugin creator"""
        self.plugins: Dict[str, Dict[str, Any]] = {}
        self.templates = ["default", "minimal", "advanced", "custom"]
        
        # Update paths to match new project structure using absolute paths
        # This ensures we always look at the root plugins folder regardless of CWD
        current_file_path = Path(__file__).resolve()
        project_root = current_file_path.parent.parent
        self.plugins_dir = project_root / "plugins"
        self.template_dir = self.plugins_dir / "PluginTemplate" / "Template"
        
        # Initialize API configuration
        self.api_key = os.environ.get("GEMINI_API_KEY", DEFAULT_API_KEY)
        self.model = "gemini-3-pro-preview"
        self.api_url = f"https://generativelanguage.googleapis.com/v1beta/models/{self.model}:generateContent"

    def ensure_plugin_exists(self, app_name: str) -> Dict[str, Any]:
        """
        Check if a plugin exists for the app, if not create it from template
        """
        plugin_name = f"{app_name}Plugin"
        plugin_path = self.plugins_dir / plugin_name
        
        if plugin_path.exists():
            return {"exists": True, "path": str(plugin_path), "created": False}
            
        # Create new plugin from template
        try:
            if not self.template_dir.exists():
                raise FileNotFoundError(f"Template directory not found at {self.template_dir}")
                
            # Copy template
            shutil.copytree(self.template_dir, plugin_path)
            
            # Rename and replace placeholders
            self._process_new_plugin(plugin_path, app_name)
            
            return {"exists": True, "path": str(plugin_path), "created": True}
            
        except Exception as e:
            # Cleanup on failure
            if plugin_path.exists():
                shutil.rmtree(plugin_path)
            raise RuntimeError(f"Failed to create plugin from template: {str(e)}")

    def _process_new_plugin(self, plugin_path: Path, app_name: str):
        """Rename files and replace placeholders in a new plugin"""
        # 1. Rename directories and files
        # Walk bottom-up to rename files before directories
        for root, dirs, files in os.walk(plugin_path, topdown=False):
            for name in files:
                if "{{PLUGIN_NAME}}" in name:
                    old_path = Path(root) / name
                    new_name = name.replace("{{PLUGIN_NAME}}", app_name)
                    new_path = Path(root) / new_name
                    old_path.rename(new_path)
                    
            for name in dirs:
                if "{{PLUGIN_NAME}}" in name:
                    old_path = Path(root) / name
                    new_name = name.replace("{{PLUGIN_NAME}}", app_name)
                    new_path = Path(root) / new_name
                    old_path.rename(new_path)
                    
        # 2. Replace content in files
        for root, dirs, files in os.walk(plugin_path):
            for name in files:
                file_path = Path(root) / name
                try:
                    # Skip binary files or non-text files if needed
                    if file_path.suffix in ['.dll', '.exe', '.png', '.ico']:
                        continue
                        
                    content = file_path.read_text(encoding='utf-8')
                    if "{{PLUGIN_NAME}}" in content:
                        new_content = content.replace("{{PLUGIN_NAME}}", app_name)
                        file_path.write_text(new_content, encoding='utf-8')
                except Exception:
                    # Ignore read errors (e.g. binary files)
                    pass
    
    async def generate_action(
        self,
        app_name: str,
        description: str,
        action_name: str = None
    ) -> Dict[str, Any]:
        """
        Generate a new action code using AI
        """
        try:
            # Use action_name if provided, otherwise derive from app_name
            if action_name:
                class_name = f"{action_name.replace(' ', '')}Action"
            else:
                class_name = f"{app_name.replace(' ', '')}Action"
                
            # 1. Construct the prompt
            prompt = self._construct_action_prompt(app_name, description, class_name)
            
            # 2. Generate content using Gemini REST API
            payload = {
                "contents": [{
                    "parts": [{"text": prompt}]
                }],
                "generationConfig": {
                    "temperature": 0.7,
                    "maxOutputTokens": 8192
                }
            }
            
            response = requests.post(
                f"{self.api_url}?key={self.api_key}",
                headers={"Content-Type": "application/json"},
                json=payload
            )
            
            if response.status_code != 200:
                raise RuntimeError(f"Gemini API error: {response.text}")
                
            response_data = response.json()
            
            try:
                generated_text = response_data["candidates"][0]["content"]["parts"][0]["text"]
            except (KeyError, IndexError):
                raise RuntimeError("Invalid response format from Gemini")
                
            if not generated_text:
                raise RuntimeError("Empty response from Gemini")
                
            # 3. Parse the response to extract code and filename
            code = self._extract_code(generated_text)
            file_name = f"{class_name}.cs"
            
            # Write the code to the file
            plugin_name = f"{app_name}Plugin"
            plugin_path = self.plugins_dir / plugin_name
            
            # Ensure src/Actions directory exists
            actions_dir = plugin_path / "src" / "Actions"
            actions_dir.mkdir(parents=True, exist_ok=True)
            
            file_path = actions_dir / file_name
            file_path.write_text(code, encoding='utf-8')
            
            return {
                "success": True,
                "code": code,
                "file_name": file_name,
                "file_path": str(file_path)
            }
            
        except Exception as e:
            raise RuntimeError(f"Failed to generate action: {str(e)}")

    def _construct_action_prompt(self, app_name: str, description: str, class_name: str) -> str:
        """Construct the prompt for Gemini to generate an Action"""
        return f"""
You are an expert C# developer for the Loupedeck plugin platform.
Your task is to generate a C# Action class (inheriting from PluginDynamicCommand) for a specific application.

Target Application: {app_name}
Description: {description}
Class Name: {class_name}

Requirements:
1. Create a class that inherits from `PluginDynamicCommand`.
2. The class name MUST be `{class_name}`.
3. Implement the `RunCommand` method to perform the described action.
4. Use `PluginLog.Info` for logging.
5. If the description implies keyboard shortcuts, use `InputSimulator` or similar standard approaches if applicable, or just log the action for now.
6. Return ONLY the C# code for the class. Do not include markdown formatting like ```csharp ... ```.

Example Structure:
using Loupedeck;
using System;

namespace Loupedeck.{app_name}Plugin
{{
    public class {class_name} : PluginDynamicCommand
    {{
        public {class_name}() : base(displayName: "{class_name}", description: "{description}", groupName: "Actions")
        {{
        }}

        protected override void RunCommand(string actionParameter)
        {{
            PluginLog.Info("Running {class_name}: {description}");
            // Implementation here
        }}
    }}
}}
"""

    async def fix_action(
        self,
        code: str,
        app_name: str,
        description: str,
        logs: str,
        error_description: str,
        class_name: str = None
    ) -> Dict[str, Any]:
        """
        Fix an existing action code using AI
        """
        try:
            if not class_name:
                 class_name = f"{app_name.replace(' ', '')}Action"

            # 1. Construct the prompt
            prompt = self._construct_fix_prompt(code, app_name, description, logs, error_description, class_name)
            
            # 2. Generate content using Gemini REST API
            payload = {
                "contents": [{
                    "parts": [{"text": prompt}]
                }],
                "generationConfig": {
                    "temperature": 0.5, # Lower temperature for bug fixing
                    "maxOutputTokens": 8192
                }
            }
            
            response = requests.post(
                f"{self.api_url}?key={self.api_key}",
                headers={"Content-Type": "application/json"},
                json=payload
            )
            
            if response.status_code != 200:
                raise RuntimeError(f"Gemini API error: {response.text}")
                
            response_data = response.json()
            
            try:
                generated_text = response_data["candidates"][0]["content"]["parts"][0]["text"]
            except (KeyError, IndexError):
                raise RuntimeError("Invalid response format from Gemini")
                
            if not generated_text:
                raise RuntimeError("Empty response from Gemini")
                
            # 3. Parse the response
            fixed_code = self._extract_code(generated_text)
            file_name = f"{class_name}.cs"
            
            return {
                "success": True,
                "code": fixed_code,
                "file_name": file_name
            }
            
        except Exception as e:
            raise RuntimeError(f"Failed to fix action: {str(e)}")

    def _construct_fix_prompt(self, code: str, app_name: str, description: str, logs: str, error_description: str, class_name: str) -> str:
        """Construct the prompt for Gemini to fix an Action"""
        return f"""
You are an expert C# developer for the Loupedeck plugin platform.
Your task is to FIX a C# Action class that is not working correctly.

Target Application: {app_name}
Description: {description}
Class Name: {class_name}

The User Reported Error:
{error_description}

Logs / Error Output:
{logs}

The Broken Code:
```csharp
{code}
```

Requirements:
1. Analyze the logs and error description to identify the issue.
2. Fix the code to resolve the reported error.
3. Ensure the class still inherits from `PluginDynamicCommand`.
4. Keep the class name as `{class_name}`.
5. Return ONLY the fixed C# code for the class. Do not include markdown formatting like ```csharp ... ```.
6. Add comments explaining what was fixed.

Example Structure:
using Loupedeck;
using System;

namespace Loupedeck.{app_name}Plugin
{{
    public class {class_name} : PluginDynamicCommand
    {{
        // ... fixed implementation ...
    }}
}}
"""

    def _extract_code(self, text: str) -> str:
        """Extract code from markdown code blocks if present"""
        text = text.strip()
        if text.startswith("```"):
            # Find the first newline
            first_newline = text.find('\n')
            if first_newline != -1:
                # Remove the first line (```csharp)
                text = text[first_newline+1:]
            
            # Remove the last line (```)
            if text.endswith("```"):
                text = text[:-3]
                
        return text.strip()

    async def get_plugin_status(self, plugin_id: str) -> Dict[str, Any]:
        """Get the status of a plugin"""
        if plugin_id not in self.plugins:
            raise ValueError(f"Plugin {plugin_id} not found")
        return self.plugins[plugin_id]
    
    async def delete_plugin(self, plugin_id: str) -> bool:
        """Delete a plugin"""
        if plugin_id not in self.plugins:
            raise ValueError(f"Plugin {plugin_id} not found")
            
        plugin_data = self.plugins[plugin_id]
        plugin_path = Path(plugin_data["path"])
        
        if plugin_path.exists():
            shutil.rmtree(plugin_path)
            
        del self.plugins[plugin_id]
        return True
    
    def get_available_templates(self) -> List[str]:
        """Get list of available plugin templates"""
        return self.templates

    async def build_plugin(self, app_name: str) -> Dict[str, Any]:
        """
        Build the plugin using dotnet build
        """
        plugin_name = f"{app_name}Plugin"
        plugin_path = self.plugins_dir / plugin_name
        
        if not plugin_path.exists():
            raise ValueError(f"Plugin {app_name} not found at {plugin_path}")
            
        # Find the .csproj file
        csproj_files = list(plugin_path.glob("**/*.csproj"))
        if not csproj_files:
             # Fallback: try to find it in src if not found in root (though glob ** should find it)
             raise ValueError(f"No .csproj file found in {plugin_path}")
        
        csproj_path = csproj_files[0]
        
        try:
            # Run dotnet build
            # We use a shell to ensure dotnet is found in path if needed, but direct exec is safer
            # Assuming dotnet is in PATH
            process = await asyncio.create_subprocess_exec(
                "dotnet", "build", str(csproj_path),
                stdout=asyncio.subprocess.PIPE,
                stderr=asyncio.subprocess.PIPE
            )
            
            stdout, stderr = await process.communicate()
            
            success = process.returncode == 0
            logs = stdout.decode() + "\n" + stderr.decode()
            
            return {
                "success": success,
                "logs": logs
            }
            
        except Exception as e:
            return {
                "success": False,
                "logs": f"Build execution failed: {str(e)}"
            }

    async def create_action_pipeline(
        self,
        app_name: str,
        description: str,
        action_name: str = None,
        max_retries: int = 3
    ) -> Dict[str, Any]:
        """
        Orchestrate the full pipeline: Ensure Plugin -> Generate -> Build -> Fix (Loop)
        """
        pipeline_logs = []
        
        # Determine class name for tracking
        if action_name:
            class_name = f"{action_name.replace(' ', '')}Action"
        else:
            class_name = f"{app_name.replace(' ', '')}Action"
        
        # Step 1: Ensure Plugin Exists
        pipeline_logs.append("Checking plugin existence...")
        plugin_status = self.ensure_plugin_exists(app_name)
        if plugin_status["created"]:
            pipeline_logs.append(f"Created new plugin at {plugin_status['path']}")
        else:
            pipeline_logs.append(f"Using existing plugin at {plugin_status['path']}")
            
        # Step 2: Generate Initial Action
        pipeline_logs.append("Generating initial action code...")
        gen_result = await self.generate_action(app_name, description, action_name)
        if not gen_result["success"]:
            return {
                "success": False,
                "logs": "\n".join(pipeline_logs) + "\nGeneration failed.",
                "attempts": 0
            }
            
        current_code = gen_result["code"]
        # Store the file path for updates
        file_path_str = gen_result.get("file_path")
        if not file_path_str:
             # Fallback if generate_action didn't return path (shouldn't happen with fix)
             plugin_name = f"{app_name}Plugin"
             file_name = f"{class_name}.cs"
             file_path_str = str(self.plugins_dir / plugin_name / "src" / "Actions" / file_name)

        file_path = Path(file_path_str)
        pipeline_logs.append(f"Action generated and written to {file_path.name}.")
        
        # Step 3: Build and Fix Loop
        attempts = 0
        while attempts < max_retries:
            attempts += 1
            pipeline_logs.append(f"Build Attempt {attempts}...")
            
            # Build
            build_result = await self.build_plugin(app_name)
            
            if build_result["success"]:
                pipeline_logs.append("Build SUCCESS!")
                return {
                    "success": True,
                    "logs": "\n".join(pipeline_logs) + "\n" + build_result["logs"],
                    "attempts": attempts,
                    "code": current_code
                }
            
            # Build Failed
            pipeline_logs.append("Build FAILED.")
            pipeline_logs.append(f"Errors: {build_result['logs'][:200]}...") # Log brief error
            
            if attempts >= max_retries:
                pipeline_logs.append("Max retries reached. Pipeline failed.")
                break
                
            # Fix
            pipeline_logs.append("Attempting to fix code...")
            fix_result = await self.fix_action(
                code=current_code,
                app_name=app_name,
                description=description,
                logs=build_result["logs"],
                error_description="The build failed with the provided logs. Please fix the compilation errors.",
                class_name=class_name
            )
            
            if fix_result["success"]:
                current_code = fix_result["code"]
                # CRITICAL: Write the fixed code to the file before retrying build
                try:
                    file_path.write_text(current_code, encoding='utf-8')
                    pipeline_logs.append("Code fixed and written to file. Retrying build...")
                except Exception as e:
                    pipeline_logs.append(f"Failed to write fixed code to file: {e}")
                    break
            else:
                pipeline_logs.append("Fix generation failed. Aborting.")
                break
                
        return {
            "success": False,
            "logs": "\n".join(pipeline_logs),
            "attempts": attempts,
            "code": current_code
        }
