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
from llm import run_pipeline

# Default API key
DEFAULT_API_KEY = "AIzaSyBavPMbcvvtPVLs0i2lvGLXWjQ3QFkMkGk"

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
        self.api_key = "AIzaSyBavPMbcvvtPVLs0i2lvGLXWjQ3QFkMkGk"
        self.model = "gemini-3-pro-preview"
        self.api_url = f"https://generativelanguage.googleapis.com/v1beta/models/{self.model}:generateContent"
    async def ensure_plugin_exists(self, app_name: str, bundle_id: str) -> Dict[str, Any]:
        """Check if plugin exists, create from script if not"""
        safe_app_name = app_name.replace(" ", "")
        plugin_name = f"{safe_app_name}Plugin"
        plugin_path = self.plugins_dir / plugin_name
        
        if plugin_path.exists():
            return {"exists": True, "path": str(plugin_path), "created": False}
            
        try:
            script_path = self.plugins_dir / "PluginTemplate" / "generate-plugin.sh"
            if not script_path.exists():
                raise FileNotFoundError(f"Script not found: {script_path}")
            
            process = await asyncio.create_subprocess_exec(
                "bash", str(script_path), app_name, bundle_id,
                cwd=str(script_path.parent),
                stdout=asyncio.subprocess.PIPE,
                stderr=asyncio.subprocess.PIPE
            )
            
            stdout, stderr = await asyncio.wait_for(process.communicate(), timeout=30)
            
            if process.returncode != 0:
                raise RuntimeError(f"Script failed: {stderr.decode()}")
            
            if not plugin_path.exists():
                raise RuntimeError(f"Plugin not created at {plugin_path}")
            
            return {"exists": True, "path": str(plugin_path), "created": True}
            
        except Exception as e:
            if plugin_path.exists():
                shutil.rmtree(plugin_path)
            raise RuntimeError(f"Failed to create plugin: {str(e)}")

    async def build_plugin(self, app_name: str) -> Dict[str, Any]:
        """Build the plugin using dotnet"""
        safe_app_name = app_name.replace(" ", "")
        plugin_name = f"{safe_app_name}Plugin"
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

    async def create_action_pipeline(self, app_name: str, description: str, bundle_id: str, action_name: str = None, max_retries: int = 3) -> Dict[str, Any]:
        """Full pipeline: Check plugin -> Generate -> Build -> Fix (loop)"""
        print(f"[DEBUG] create_action_pipeline started for {app_name}, action: {action_name}, bundle_id: {bundle_id}")
        pipeline_logs = []
        
        if action_name:
            class_name = f"{action_name.title().replace(' ', '')}ActionCommand"
        else:
            class_name = f"{app_name.title().replace(' ', '')}ActionCommand"
        
        # Step 1: Ensure plugin exists
        print(f"[DEBUG] Step 1: Checking plugin...")
        pipeline_logs.append("Checking plugin...")
        plugin_status = await self.ensure_plugin_exists(app_name, bundle_id)
        if plugin_status["created"]:
            pipeline_logs.append(f"Created plugin at {plugin_status['path']}")
        else:
            pipeline_logs.append(f"Using existing plugin")
        
        # Step 2: Generate action code
        print(f"[DEBUG] Step 2: Generating action code...")
        pipeline_logs.append("Generating action code...")
        try:
            gen_result = await run_pipeline(description, app_name, action_name)
            current_code = gen_result.code
            print(f"[DEBUG] Code generation successful")
        except Exception as e:
            print(f"[ERROR] Code generation failed: {str(e)}")
            pipeline_logs.append(f"Generation failed: {str(e)}")
            return {
                "success": False,
                "logs": "\n".join(pipeline_logs),
                "code": None,
                "attempts": 0
            }

        pipeline_logs.append(f"Generated {class_name}.cs")
        
        # Step 3: Write code to file
        print(f"[DEBUG] Step 3: Writing code to file...")
        safe_app_name = app_name.replace(" ", "")
        plugin_name = f"{safe_app_name}Plugin"
        actions_dir = self.plugins_dir / plugin_name / "src" / "Actions"
        actions_dir.mkdir(parents=True, exist_ok=True)
        
        file_name = f"{class_name}.cs"
        file_path = actions_dir / file_name
        file_path.write_text(current_code, encoding='utf-8')
        print(f"[DEBUG] Written to {file_path}")
        pipeline_logs.append(f"Written to {file_path}")
        
        # Step 4: Build the plugin
        print(f"[DEBUG] Step 4: Building plugin...")
        pipeline_logs.append("Building plugin...")
        build_result = await self.build_plugin(app_name)
        print(f"[DEBUG] Build finished. Success: {build_result['success']}")
        
        if build_result["success"]:
            pipeline_logs.append("Build SUCCESS!")
        else:
            pipeline_logs.append("Build FAILED")
            pipeline_logs.append(f"Build errors: {build_result['logs'][:500]}")
        
        return {
            "success": build_result["success"],
            "logs": "\n".join(pipeline_logs) + "\n\n" + build_result["logs"],
            "code": current_code,
            "attempts": 1
        }
