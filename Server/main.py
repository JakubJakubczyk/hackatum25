"""
FastAPI Server for Desktop App AI Integration
Provides endpoints for plugin creation and bla AI operations
"""

from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from typing import Optional, Dict, Any, List
import uvicorn

from plugin_creator import PluginCreator
from llm import suggest_shortcuts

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
    app_name: str
    description: str


class ActionCreationResponse(BaseModel):
    """Response model for action creation"""
    success: bool
    code: str
    file_name: str
    plugin_created: bool = False
    plugin_path: Optional[str] = None


class ActionFixRequest(BaseModel):
    """Request model for fixing an action"""
    code: str
    app_name: str
    description: str
    logs: str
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
    Generate a new action code based on the provided specifications.
    Ensures the plugin exists, creating it from template if necessary.
    
    Args:
        request: Action creation request with app_name and description
        
    Returns:
        ActionCreationResponse with generated code and plugin status
    """
    try:
        # 1. Ensure plugin exists
        plugin_status = await plugin_creator.ensure_plugin_exists(request.app_name)
        
        # 2. Generate action code
        result = await plugin_creator.generate_action(
            app_name=request.app_name,
            description=request.description
        )
        
        return ActionCreationResponse(
            success=result["success"],
            code=result["code"],
            file_name=result["file_name"],
            plugin_created=plugin_status["created"],
            plugin_path=plugin_status["path"]
        )
        
    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=f"Action creation failed: {str(e)}"
        )


class PluginCheckResponse(BaseModel):
    """Response model for plugin check"""
    exists: bool
    path: Optional[str] = None


class PluginCreateRequest(BaseModel):
    """Request model for plugin creation"""
    app_name: str


class PluginCreateResponse(BaseModel):
    """Response model for plugin creation"""
    success: bool
    created: bool
    path: str


class PluginBuildRequest(BaseModel):
    """Request model for plugin build"""
    app_name: str


class PluginBuildResponse(BaseModel):
    """Response model for plugin build"""
    success: bool
    logs: str


@app.get("/api/v1/plugin/check/{app_name}", response_model=PluginCheckResponse)
async def check_plugin(app_name: str):
    """
    Check if a plugin exists for the given app name
    """
    try:
        # Accessing internal logic of PluginCreator is not ideal, but for now let's just use the path construction
        # consistent with ensure_plugin_exists
        plugin_name = f"{app_name}Plugin"
        plugin_path = plugin_creator.plugins_dir / plugin_name
        
        return PluginCheckResponse(
            exists=plugin_path.exists(),
            path=str(plugin_path) if plugin_path.exists() else None
        )
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/api/v1/plugin/create", response_model=PluginCreateResponse)
async def create_plugin(request: PluginCreateRequest):
    """
    Explicitly create a plugin for an app if it doesn't exist
    """
    try:
        result = await plugin_creator.ensure_plugin_exists(request.app_name)
        return PluginCreateResponse(
            success=True,
            created=result["created"],
            path=result["path"]
        )
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/api/v1/plugin/build", response_model=PluginBuildResponse)
async def build_plugin(request: PluginBuildRequest):
    """
    Build a plugin and return the logs
    """
    try:
        result = await plugin_creator.build_plugin(request.app_name)
        return PluginBuildResponse(
            success=result["success"],
            logs=result["logs"]
        )
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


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


class PluginPipelineRequest(BaseModel):
    """Request model for action generation pipeline"""
    app_name: str
    description: str
    action_name: str
    bundle_id: str


class PluginPipelineResponse(BaseModel):
    """Response model for action generation pipeline"""
    success: bool
    logs: str
    attempts: int
    code: Optional[str] = None


@app.post("/api/v1/plugin/pipeline", response_model=PluginPipelineResponse)
async def run_pipeline(request: PluginPipelineRequest):
    """
    Run the full action generation pipeline: Generate -> Build -> Fix (Loop)
    """
    try:
        result = await plugin_creator.create_action_pipeline(
            app_name=request.app_name,
            description=request.description,
            bundle_id=request.bundle_id,
            action_name=request.action_name
        )
        return PluginPipelineResponse(
            success=result["success"],
            logs=result["logs"],
            attempts=result.get("attempts", 0),
            code=result.get("code")
        )
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


class SuggestionRequest(BaseModel):
    """Request model for automation suggestions"""
    app_name: str
    bundle_id: str


class Suggestion(BaseModel):
    """Single automation suggestion"""
    name: str
    description: str


class SuggestionResponse(BaseModel):
    """Response model for automation suggestions"""
    suggestions: List[Suggestion]


@app.post("/api/v1/suggestions", response_model=SuggestionResponse)
async def get_suggestions(request: SuggestionRequest):
    """
    Get LLM-powered automation suggestions for an app
    
    Args:
        request: Suggestion request with app_name
        
    Returns:
        SuggestionResponse with list of suggested automations
    """
    try:
        suggestions = await suggest_shortcuts(
            app_name=request.app_name,
            bundle_id=request.bundle_id
        )
        return SuggestionResponse(
            suggestions=[Suggestion(**s) for s in suggestions]
        )
    except Exception as e:
        raise HTTPException(
            status_code=500,
            detail=f"Suggestion generation failed: {str(e)}"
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
