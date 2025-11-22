"""
FastAPI Server for Desktop App AI Integration
Provides endpoints for plugin creation and AI operations
"""

from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from typing import Optional, Dict, Any, List
import uvicorn

from plugin_creator import PluginCreator

# Initialize FastAPI app
app = FastAPI(
    title="Plugin Creator API",
    description="AI-powered plugin creation service for desktop applications",
    version="1.0.0"
)

# Configure CORS for desktop app communication
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  # Configure based on your desktop app
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Initialize plugin creator
plugin_creator = PluginCreator()


# Request/Response Models
class PluginCreationRequest(BaseModel):
    """Request model for plugin creation"""
    plugin_name: str
    description: str
    features: List[str]
    template: Optional[str] = "default"
    additional_config: Optional[Dict[str, Any]] = None


class PluginCreationResponse(BaseModel):
    """Response model for plugin creation"""
    success: bool
    plugin_id: str
    plugin_path: Optional[str] = None
    message: str
    files_created: Optional[List[str]] = None


class HealthResponse(BaseModel):
    """Health check response"""
    status: str
    version: str


# API Endpoints

@app.get("/", response_model=HealthResponse)
async def root():
    """Root endpoint - health check"""
    return HealthResponse(
        status="online",
        version="1.0.0"
    )


@app.get("/health", response_model=HealthResponse)
async def health_check():
    """Health check endpoint"""
    return HealthResponse(
        status="healthy",
        version="1.0.0"
    )


@app.post("/api/v1/plugin/create", response_model=PluginCreationResponse)
async def create_plugin(request: PluginCreationRequest):
    """
    Create a new plugin based on the provided specifications
    
    Args:
        request: Plugin creation request with name, description, and features
        
    Returns:
        PluginCreationResponse with creation status and details
    """
    try:
        # Call the plugin creator (implementation to be added)
        result = await plugin_creator.create_plugin(
            name=request.plugin_name,
            description=request.description,
            features=request.features,
            template=request.template,
            config=request.additional_config
        )
        
        return PluginCreationResponse(
            success=result["success"],
            plugin_id=result["plugin_id"],
            plugin_path=result.get("plugin_path"),
            message=result["message"],
            files_created=result.get("files_created", [])
        )
        
    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=f"Plugin creation failed: {str(e)}"
        )


@app.get("/api/v1/plugin/{plugin_id}")
async def get_plugin_status(plugin_id: str):
    """
    Get the status of a plugin creation job
    
    Args:
        plugin_id: Unique identifier for the plugin
        
    Returns:
        Plugin status information
    """
    try:
        status = await plugin_creator.get_plugin_status(plugin_id)
        return status
    except Exception as e:
        raise HTTPException(
            status_code=404,
            detail=f"Plugin not found: {str(e)}"
        )


@app.delete("/api/v1/plugin/{plugin_id}")
async def delete_plugin(plugin_id: str):
    """
    Delete a plugin
    
    Args:
        plugin_id: Unique identifier for the plugin
        
    Returns:
        Deletion confirmation
    """
    try:
        result = await plugin_creator.delete_plugin(plugin_id)
        return {"success": True, "message": f"Plugin {plugin_id} deleted"}
    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=f"Plugin deletion failed: {str(e)}"
        )


@app.get("/api/v1/templates")
async def list_templates():
    """
    List available plugin templates
    
    Returns:
        List of available templates
    """
    templates = plugin_creator.get_available_templates()
    return {"templates": templates}


# Run the server
if __name__ == "__main__":
    uvicorn.run(
        "main:app",
        host="0.0.0.0",
        port=8000,
        reload=True,  # Enable auto-reload during development
        log_level="info"
    )
