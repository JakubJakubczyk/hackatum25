namespace Loupedeck.BraveBrowserPlugin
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
                   groupName: "BraveBrowser")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            PluginLog.Info("Executing Save command...");

            // Method 1: Try standard Cmd+S shortcut
            bool success = CommandExecutor.ExecuteKeyboardShortcut("s", "command down");

            // Method 2: App-specific fallback (example for different apps)
            if (!success)
            {
                PluginLog.Warning("Standard save shortcut failed, trying app-specific...");
                
                // Example fallback for different application types:
                
                // For Microsoft Office apps (Excel, Word, etc.)
                var officeScript = @"
tell application ""Brave Browser""
    save active document
end tell";

                // For web browsers
                var browserScript = @"
tell application ""System Events""
    tell process ""Brave Browser""
        keystroke ""s"" using {command down}
    end tell
end tell";

                // Try the appropriate fallback
                success = CommandExecutor.ExecuteAppleScript(officeScript);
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
