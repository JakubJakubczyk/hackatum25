"""
FastAPI Server for Desktop App AI Integration
Provides endpoints for plugin creation and AI operations
"""

from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from typing import Optional, Dict, Any, List
import uvicorn

from action_creator import PluginCreator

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
class ActionCreationRequest(BaseModel):
    """Request model for adding an action to a plugin"""
    action_description: str


class ActionCreationResponse(BaseModel):
    """Response model for action creation"""
    success: bool
    code: str
    file_name: str


class ActionFixRequest(BaseModel):
    """Request model for fixing an action"""
    code: str
    action_description: str
    running_logs: str
    error_description: str


class ActionFixResponse(BaseModel):
    """Response model for action fix"""
    success: bool
    code: str
    file_name: str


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


@app.post("/api/v1/plugin/action", response_model=ActionCreationResponse)
async def add_action(request: ActionCreationRequest):
    """
    Generate a new action code based on the provided specifications
    
    Args:
        request: Action creation request with app_name and description
        
    Returns:
        ActionCreationResponse with generated code
    """
    try:
        # Call the plugin creator to generate action
        result = await plugin_creator.generate_action(
            app_name=request.app_name,
            description=request.description
        )
        
        return ActionCreationResponse(
            success=result["success"],
            code=result["code"],
            file_name=result["file_name"]
        )
        
    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=f"Action creation failed: {str(e)}"
        )


@app.post("/api/v1/plugin/action/fix", response_model=ActionFixResponse)
async def fix_action(request: ActionFixRequest):
    """
    Fix an existing action code based on logs and error description
    
    Args:
        request: Action fix request with code, logs, and error details
        
    Returns:
        ActionFixResponse with fixed code
    """
    try:
        # Call the plugin creator to fix action
        result = await plugin_creator.fix_action(
            code=request.code,
            app_name=request.app_name,
            description=request.description,
            logs=request.logs,
            error_description=request.error_description
        )
        
        return ActionFixResponse(
            success=result["success"],
            code=result["code"],
            file_name=result["file_name"]
        )
        
    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=f"Action fix failed: {str(e)}"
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


# Run the server
if __name__ == "__main__":
    uvicorn.run(
        "main:app",
        host="0.0.0.0",
        port=8000,
        reload=True,  # Enable auto-reload during development
        log_level="info"
    )
