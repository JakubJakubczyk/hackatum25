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
    
    def create_plugin(
        self,
        name: str,
        description: str,
        features: List[str],
        template: str = "default"
    ):
        """Create a new plugin"""
        payload = {
            "plugin_name": name,
            "description": description,
            "features": features,
            "template": template
        }
        
        response = requests.post(
            f"{self.base_url}/api/v1/plugin/create",
            json=payload
        )
        return response.json()
    
    def get_plugin_status(self, plugin_id: str):
        """Get plugin status"""
        response = requests.get(
            f"{self.base_url}/api/v1/plugin/{plugin_id}"
        )
        return response.json()
    
    def delete_plugin(self, plugin_id: str):
        """Delete a plugin"""
        response = requests.delete(
            f"{self.base_url}/api/v1/plugin/{plugin_id}"
        )
        return response.json()
    
    def list_templates(self):
        """List available templates"""
        response = requests.get(f"{self.base_url}/api/v1/templates")
        return response.json()


# Example usage
if __name__ == "__main__":
    client = PluginAPIClient()
    
    # Health check
    print("=== Health Check ===")
    print(json.dumps(client.health_check(), indent=2))
    print()
    
    # List templates
    print("=== Available Templates ===")
    print(json.dumps(client.list_templates(), indent=2))
    print()
    
    # Create a plugin
    print("=== Creating Plugin ===")
    result = client.create_plugin(
        name="TestPlugin",
        description="A test plugin for demonstration",
        features=["feature1", "feature2", "feature3"],
        template="default"
    )
    print(json.dumps(result, indent=2))
    plugin_id = result.get("plugin_id")
    print()
    
    # Get plugin status
    if plugin_id:
        print("=== Plugin Status ===")
        status = client.get_plugin_status(plugin_id)
        print(json.dumps(status, indent=2))
        print()
        
        # Delete plugin
        print("=== Deleting Plugin ===")
        delete_result = client.delete_plugin(plugin_id)
        print(json.dumps(delete_result, indent=2))
