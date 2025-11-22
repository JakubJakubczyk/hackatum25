namespace Loupedeck.{{PLUGIN_NAME}}Plugin
{
    using System;

    /// <summary>
    /// Opens a new tab in the application
    /// Uses keyboard shortcut (Cmd+T) with AppleScript fallback
    /// </summary>
    public class NewTabCommand : PluginDynamicCommand
    {
        public NewTabCommand()
            : base(displayName: "New Tab", 
                   description: "Opens a new tab in {{APP_DISPLAY_NAME}}", 
                   groupName: "{{PLUGIN_NAME}}")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            PluginLog.Info("Executing New Tab command...");

            // Method 1: Try keyboard shortcut (Cmd+T) - Universal approach
            bool success = CommandExecutor.ExecuteKeyboardShortcut("t", "command down");

            // Method 2: Fallback to app-specific AppleScript if shortcut fails
            if (!success)
            {
                PluginLog.Warning("Keyboard shortcut failed, trying app-specific command...");
                
                var appleScript = @"
tell application ""{{APP_DISPLAY_NAME}}""
    activate
    if (count of windows) is 0 then
        make new window
    else
        tell front window to make new tab with properties {URL:""about:blank""}
    end if
end tell";

                success = CommandExecutor.ExecuteAppleScript(appleScript);
            }

            if (success)
            {
                PluginLog.Info("New Tab command executed successfully");
            }
            else
            {
                PluginLog.Error("New Tab command failed with all methods");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) 
            => "New Tab";
    }
}
