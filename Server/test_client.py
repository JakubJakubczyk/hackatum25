"""
Test client for the FastAPI Plugin Creator API
"""

import requests
import json
from typing import List


class PluginAPIClient:
    """Client for interacting with the Plugin Creator API"""
    
    def __init__(self, base_url: str = "http://localhost:8000"):
        self.base_url = base_url
    
    def health_check(self):
        """Check if the API is running"""
        response = requests.get(f"{self.base_url}/health")
        return response.json()
    
    def add_action(
        self,
        app_name: str,
        description: str
    ):
        """Generate a new action"""
        payload = {
            "app_name": app_name,
            "description": description
        }
        
        response = requests.post(
            f"{self.base_url}/api/v1/plugin/action",
            json=payload
        )
        return response.json()
    
    def fix_action(
        self,
        code: str,
        app_name: str,
        description: str,
        logs: str,
        error_description: str
    ):
        """Fix an existing action"""
        payload = {
            "code": code,
            "app_name": app_name,
            "description": description,
            "logs": logs,
            "error_description": error_description
        }
        
        response = requests.post(
            f"{self.base_url}/api/v1/plugin/action/fix",
            json=payload
        )
        return response.json()


    def check_plugin(self, app_name: str):
        """Check if plugin exists"""
        response = requests.get(
            f"{self.base_url}/api/v1/plugin/check/{app_name}"
        )
        return response.json()

    def create_plugin(self, app_name: str):
        """Explicitly create a plugin"""
        response = requests.post(
            f"{self.base_url}/api/v1/plugin/create",
            json={"app_name": app_name}
        )
        return response.json()

    def build_plugin(self, app_name: str):
        """Build a plugin"""
        response = requests.post(
            f"{self.base_url}/api/v1/plugin/build",
            json={"app_name": app_name}
        )
        return response.json()

    def run_pipeline(self, app_name: str, description: str):
        """Run the action generation pipeline"""
        response = requests.post(
            f"{self.base_url}/api/v1/plugin/pipeline",
            json={"app_name": app_name, "description": description}
        )
        return response.json()


# Example usage
if __name__ == "__main__":
    client = PluginAPIClient()
    
    # Health check
    print("=== Health Check ===")
    print(json.dumps(client.health_check(), indent=2))
    print()
    
    # Test Pipeline
    app_name = "PipelineApp"
    description = "Create a complex action that might fail initially"
    
    print(f"=== Running Pipeline for {app_name} ===")
    print(f"Description: {description}")
    
    # This will take a while as it generates, builds, and potentially fixes
    pipeline_result = client.run_pipeline(app_name, description)
    
    print("\n=== Pipeline Result ===")
    print(f"Success: {pipeline_result.get('success')}")
    print(f"Attempts: {pipeline_result.get('attempts')}")
    
    logs = pipeline_result.get("logs", "")
    if len(logs) > 1000:
        print(f"Logs (truncated):\n{logs[:1000]}...")
    else:
        print(f"Logs:\n{logs}")
        
    if pipeline_result.get("code"):
        print("\nFinal Code:")
        print(pipeline_result.get("code")[:200] + "...")
