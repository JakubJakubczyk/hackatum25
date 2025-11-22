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


# Example usage
if __name__ == "__main__":
    client = PluginAPIClient()
    
    # Health check
    print("=== Health Check ===")
    print(json.dumps(client.health_check(), indent=2))
    print()
    
    # Generate an action
    print("=== Generating Action ===")
    result = client.add_action(
        app_name="Spotify",
        description="Play the next track"
    )
    print(json.dumps(result, indent=2))
    
    # Simulate a broken action and fix it
    if result.get("success"):
        print("\n=== Fixing Action ===")
        broken_code = result["code"].replace("PluginLog.Info", "PluginLog.Typo") # Introduce a bug
        
        fix_result = client.fix_action(
            code=broken_code,
            app_name="Spotify",
            description="Play the next track",
            logs="Error CS0117: 'PluginLog' does not contain a definition for 'Typo'",
            error_description="The code fails to compile because of a typo in the logging method."
        )
        print(json.dumps(fix_result, indent=2))
