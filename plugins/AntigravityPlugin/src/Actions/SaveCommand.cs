namespace Loupedeck.AntigravityPlugin
{
    using System;

    /// <summary>
    /// Saves the current document/file
    /// Primarily uses Cmd+S shortcut
    /// </summary>
    public class SaveCommand : PluginDynamicCommand
    {
        public SaveCommand()
            : base(displayName: "Save", 
                   description: "Save current document", 
                   groupName: "Antigravity")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            PluginLog.Info("Executing Save command...");

            // Method 1: Try standard Cmd+S shortcut
            bool success = CommandExecutor.ExecuteKeyboardShortcut("s", "command down");

            // Method 2: Fallback to System Events (File > Save)
            if (!success)
            {
                PluginLog.Warning("Standard save shortcut failed, trying menu item...");
                
                var script = @"tell application ""Antigravity""
    activate
    tell application ""System Events""
        tell process ""Antigravity""
            if exists menu item ""Save"" of menu ""File"" of menu bar 1 then
                click menu item ""Save"" of menu ""File"" of menu bar 1
            end if
        end tell
    end tell
end tell";

                success = CommandExecutor.ExecuteAppleScript(script);
            }

            if (success)
            {
                PluginLog.Info("Save command executed successfully");
            }
            else
            {
                PluginLog.Error("Save command failed");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) 
            => "Save";
    }
}
