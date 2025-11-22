"""
Plugin Creator Module with Mock Mode
Handles plugin creation, action generation, and AI integration
Set MOCK_LLM=1 environment variable to use mock data instead of real AI calls
"""

import os
import shutil
import subprocess
import json
import requests
import asyncio
from typing import Dict, Any, Optional
from pathlib import Path

# Default API key
DEFAULT_API_KEY = "AIzaSyD57DKLex83BNJaxRafqsnRHx7b6dBaDok"

class PluginCreator:
    """Main class for creating and managing plugins"""
    
    def __init__(self):
        """Initialize the plugin creator"""
        self.plugins: Dict[str, Dict[str, Any]] = {}
        
        # Paths
        current_file_path = Path(__file__).resolve()
        project_root = current_file_path.parent.parent
        self.plugins_dir = project_root / "plugins"
        
        # API configuration
        self.api_key = os.environ.get("GEMINI_API_KEY", DEFAULT_API_KEY)
        self.model = "gemini-3-pro-preview"
        self.api_url = f"https://generativelanguage.googleapis.com/v1beta/models/{self.model}:generateContent"
        
        # Mock mode (set MOCK_LLM=1 to enable)
        self.mock_mode = os.environ.get("MOCK_LLM", "0") == "1"
        if self.mock_mode:
            print("🎭 MOCK MODE ENABLED - Using placeholder code instead of AI")

    def ensure_plugin_exists(self, app_name: str, bundle_id: str = None) -> Dict[str, Any]:
        """Check if plugin exists, create from script if not"""
        plugin_name = f"{app_name}Plugin"
        plugin_path = self.plugins_dir / plugin_name
        
        if plugin_path.exists():
            return {"exists": True, "path": str(plugin_path), "created": False}
            
        try:
            script_path = self.plugins_dir / "PluginTemplate" / "generate-plugin.sh"
            if not script_path.exists():
                raise FileNotFoundError(f"Script not found: {script_path}")
            
            if not bundle_id:
                bundle_id = f"com.example.{app_name.lower()}"
            
            result = subprocess.run(
                ["bash", str(script_path), app_name, bundle_id],
                cwd=str(script_path.parent),
                capture_output=True,
                text=True,
                timeout=30
            )
            
            if result.returncode != 0:
                raise RuntimeError(f"Script failed: {result.stderr}")
            
            if not plugin_path.exists():
                raise RuntimeError(f"Plugin not created at {plugin_path}")
            
            return {"exists": True, "path": str(plugin_path), "created": True}
            
        except Exception as e:
            if plugin_path.exists():
                shutil.rmtree(plugin_path)
            raise RuntimeError(f"Failed to create plugin: {str(e)}")

    async def generate_action(self, app_name: str, description: str, action_name: str = None) -> Dict[str, Any]:
        """Generate action code (mock or real AI)"""
        try:
            if action_name:
                class_name = f"{action_name.replace(' ', '')}Action"
            else:
                class_name = f"{app_name.replace(' ', '')}Action"
            
            # MOCK MODE
            if self.mock_mode:
                code = f"""using Loupedeck;
using System;

namespace Loupedeck.{app_name}Plugin
{{
    public class {class_name} : PluginDynamicCommand
    {{
        public {class_name}() : base(displayName: "{action_name or app_name} Action", description: "{description}", groupName: "Actions")
        {{
        }}

        protected override void RunCommand(string actionParameter)
        {{
            PluginLog.Info("Running {class_name}: {description}");
            // Mock implementation for testing
        }}
    }}
}}"""
            else:
                # Real AI call
                prompt = f"""Generate C# Loupedeck action class.
App: {app_name}
Description: {description}
Class: {class_name}
Return ONLY C# code, no markdown."""
                
                payload = {
                    "contents": [{"parts": [{"text": prompt}]}],
                    "generationConfig": {"temperature": 0.7, "maxOutputTokens": 8192}
                }
                
                response = requests.post(
                    f"{self.api_url}?key={self.api_key}",
                    headers={"Content-Type": "application/json"},
                    json=payload
                )
                
                if response.status_code != 200:
                    raise RuntimeError(f"AI API error: {response.text}")
                
                code = response.json()["candidates"][0]["content"]["parts"][0]["text"]
                code = code.strip().removeprefix("```csharp").removeprefix("```").removesuffix("```").strip()
            
            # Write file
            plugin_name = f"{app_name}Plugin"
            actions_dir = self.plugins_dir / plugin_name / "src" / "Actions"
            actions_dir.mkdir(parents=True, exist_ok=True)
            
            file_name = f"{class_name}.cs"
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

    async def fix_action(self, code: str, app_name: str, description: str, logs: str, error_description: str, class_name: str = None) -> Dict[str, Any]:
        """Fix action code (mock or real AI)"""
        try:
            if not class_name:
                class_name = f"{app_name.replace(' ', '')}Action"
            
            # MOCK MODE - just return the same code (simulates successful fix)
            if self.mock_mode:
                fixed_code = code  # In mock mode, assume code is fine
            else:
                # Real AI call
                prompt = f"""Fix this C# code.
Error: {error_description}
Logs: {logs[:500]}
Code:
{code}
Return ONLY fixed C# code."""
                
                payload = {
                    "contents": [{"parts": [{"text": prompt}]}],
                    "generationConfig": {"temperature": 0.5, "maxOutputTokens": 8192}
                }
                
                response = requests.post(
                    f"{self.api_url}?key={self.api_key}",
                    headers={"Content-Type": "application/json"},
                    json=payload
                )
                
                if response.status_code != 200:
                    raise RuntimeError(f"AI API error: {response.text}")
                
                fixed_code = response.json()["candidates"][0]["content"]["parts"][0]["text"]
                fixed_code = fixed_code.strip().removeprefix("```csharp").removeprefix("```").removesuffix("```").strip()
            
            return {
                "success": True,
                "code": fixed_code,
                "file_name": f"{class_name}.cs"
            }
            
        except Exception as e:
            raise RuntimeError(f"Failed to fix action: {str(e)}")

    async def build_plugin(self, app_name: str) -> Dict[str, Any]:
        """Build the plugin using dotnet"""
        plugin_name = f"{app_name}Plugin"
        plugin_path = self.plugins_dir / plugin_name
        
        if not plugin_path.exists():
            raise ValueError(f"Plugin not found: {plugin_path}")
        
        csproj_files = list(plugin_path.glob("**/*.csproj"))
        if not csproj_files:
            raise ValueError(f"No .csproj found in {plugin_path}")
        
        try:
            process = await asyncio.create_subprocess_exec(
                "dotnet", "build", str(csproj_files[0]),
                stdout=asyncio.subprocess.PIPE,
                stderr=asyncio.subprocess.PIPE
            )
            
            stdout, stderr = await process.communicate()
            logs = stdout.decode() + "\n" + stderr.decode()
            
            return {
                "success": process.returncode == 0,
                "logs": logs
            }
        except Exception as e:
            return {
                "success": False,
                "logs": f"Build failed: {str(e)}"
            }

    async def create_action_pipeline(self, app_name: str, description: str, action_name: str = None, max_retries: int = 3) -> Dict[str, Any]:
        """Full pipeline: Check plugin -> Generate -> Build -> Fix (loop)"""
        pipeline_logs = []
        
        if action_name:
            class_name = f"{action_name.replace(' ', '')}Action"
        else:
            class_name = f"{app_name.replace(' ', '')}Action"
        
        # Step 1: Ensure plugin exists
        pipeline_logs.append("Checking plugin...")
        plugin_status = self.ensure_plugin_exists(app_name)
        if plugin_status["created"]:
            pipeline_logs.append(f"Created plugin at {plugin_status['path']}")
        else:
            pipeline_logs.append(f"Using existing plugin")
        
        # Step 2: Generate action
        pipeline_logs.append("Generating action code...")
        gen_result = await self.generate_action(app_name, description, action_name)
        if not gen_result["success"]:
            return {"success": False, "logs": "\n".join(pipeline_logs) + "\nGeneration failed", "attempts": 0}
        
        current_code = gen_result["code"]
        file_path = Path(gen_result["file_path"])
        pipeline_logs.append(f"Generated {file_path.name}")
        
        # Step 3: Build and fix loop
        attempts = 0
        while attempts < max_retries:
            attempts += 1
            pipeline_logs.append(f"Build attempt {attempts}...")
            
            build_result = await self.build_plugin(app_name)
            
            if build_result["success"]:
                pipeline_logs.append("Build SUCCESS!")
                return {
                    "success": True,
                    "logs": "\n".join(pipeline_logs) + "\n" + build_result["logs"],
                    "attempts": attempts,
                    "code": current_code
                }
            
            pipeline_logs.append("Build FAILED")
            pipeline_logs.append(f"Error: {build_result['logs'][:200]}...")
            
            if attempts >= max_retries:
                pipeline_logs.append("Max retries reached")
                break
            
            # Fix
            pipeline_logs.append("Fixing code...")
            fix_result = await self.fix_action(
                code=current_code,
                app_name=app_name,
                description=description,
                logs=build_result["logs"],
                error_description="Build failed",
                class_name=class_name
            )
            
            if fix_result["success"]:
                current_code = fix_result["code"]
                file_path.write_text(current_code, encoding='utf-8')
                pipeline_logs.append("Code fixed, retrying...")
            else:
                pipeline_logs.append("Fix failed")
                break
        
        return {
            "success": False,
            "logs": "\n".join(pipeline_logs),
            "attempts": attempts,
            "code": current_code
        }
