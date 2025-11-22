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
        self.plugins_dir = Path("./plugins")
        self.plugins_dir.mkdir(exist_ok=True)
        
        # Initialize API configuration
        self.api_key = os.environ.get("GEMINI_API_KEY", DEFAULT_API_KEY)
        self.model = "gemini-3-pro-preview"
        self.api_url = f"https://generativelanguage.googleapis.com/v1beta/models/{self.model}:generateContent"
    
    async def create_plugin(
        self,
        name: str,
        description: str,
        features: List[str],
        template: str = "default",
        config: Optional[Dict[str, Any]] = None
    ) -> Dict[str, Any]:
        """
        Create a new plugin using AI generation
        """
        plugin_id = str(uuid.uuid4())
        plugin_path = self.plugins_dir / name
        
        if plugin_path.exists():
            raise ValueError(f"Plugin directory '{name}' already exists")
            
        try:
            # 1. Construct the prompt
            prompt = self._construct_prompt(name, description, features, template)
            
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
                
            # 3. Parse and write files
            files_created = self._parse_and_write_files(generated_text, plugin_path)
            
            # 4. Store metadata
            self.plugins[plugin_id] = {
                "id": plugin_id,
                "name": name,
                "description": description,
                "features": features,
                "template": template,
                "config": config,
                "status": "created",
                "created_at": datetime.now().isoformat(),
                "path": str(plugin_path),
                "files": files_created
            }
            
            return {
                "success": True,
                "plugin_id": plugin_id,
                "plugin_path": str(plugin_path),
                "message": f"Plugin '{name}' created successfully with {len(files_created)} files",
                "files_created": files_created
            }
            
        except Exception as e:
            # Cleanup on failure
            if plugin_path.exists():
                shutil.rmtree(plugin_path)
            raise RuntimeError(f"Failed to create plugin: {str(e)}")

    def _construct_prompt(self, name: str, description: str, features: List[str], template: str) -> str:
        """Construct the prompt for Gemini"""
        return f"""
You are an expert C# developer specializing in creating plugins for a desktop application.
Your task is to generate a complete, working plugin based on the following specifications.

Plugin Name: {name}
Description: {description}
Template: {template}
Features:
{chr(10).join(f"- {f}" for f in features)}

Requirements:
1. The plugin must be written in C#.
2. It should follow standard .NET conventions.
3. Include a .csproj file.
4. Include a main Plugin class.
5. Include necessary Action or Command classes based on the features.

IMPORTANT: You must provide the output as a series of files. 
Use the following format EXACTLY for each file:

=== FILENAME: <relative_path> ===
<file_content>
=== END FILE ===

Example:
=== FILENAME: src/MyPlugin.cs ===
using System;
...
=== END FILE ===

Generate all necessary files to make this plugin buildable and functional.
"""

    def _parse_and_write_files(self, content: str, base_path: Path) -> List[str]:
        """Parse the AI response and write files to disk"""
        files_created = []
        current_file = None
        current_content = []
        in_file = False
        
        lines = content.split('\n')
        
        for line in lines:
            if line.startswith("=== FILENAME:"):
                # Start of new file
                if in_file and current_file:
                    self._write_file(base_path, current_file, '\n'.join(current_content))
                    files_created.append(current_file)
                
                current_file = line.replace("=== FILENAME:", "").replace("===", "").strip()
                current_content = []
                in_file = True
            elif line.startswith("=== END FILE ==="):
                # End of current file
                if in_file and current_file:
                    self._write_file(base_path, current_file, '\n'.join(current_content))
                    files_created.append(current_file)
                    current_file = None
                    current_content = []
                    in_file = False
            elif in_file:
                current_content.append(line)
                
        # Handle last file if loop ends
        if in_file and current_file:
            self._write_file(base_path, current_file, '\n'.join(current_content))
            files_created.append(current_file)
            
        return files_created

    def _write_file(self, base_path: Path, relative_path: str, content: str):
        """Write content to a file, creating directories as needed"""
        file_path = base_path / relative_path
        file_path.parent.mkdir(parents=True, exist_ok=True)
        
        # Clean up markdown code blocks if present
        content = content.strip()
        if content.startswith("```"):
            content = '\n'.join(content.split('\n')[1:])
        if content.endswith("```"):
            content = '\n'.join(content.split('\n')[:-1])
            
        file_path.write_text(content, encoding='utf-8')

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
