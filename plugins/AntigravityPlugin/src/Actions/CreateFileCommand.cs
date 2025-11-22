namespace Loupedeck.AntigravityPlugin
{
    using System;

    public class CreateFileCommand : PluginDynamicCommand
    {
        public CreateFileCommand() : base(displayName: "Create File", description: "Creates a new file", groupName: "File Operations")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            // Try Cmd+N first (common shortcut for new file)
            bool success = CommandExecutor.ExecuteKeyboardShortcut("n", "command down");

            // Fallback to AppleScript if needed
            if (!success)
            {
                PluginLog.Info("Shortcut failed, trying AppleScript...");
                var script = @"tell application ""Antigravity""
    activate
    tell application ""System Events""
        tell process ""Antigravity""
            if exists menu item ""New File"" of menu ""File"" of menu bar 1 then
                click menu item ""New File"" of menu ""File"" of menu bar 1
            else if exists menu item ""New"" of menu ""File"" of menu bar 1 then
                click menu item ""New"" of menu ""File"" of menu bar 1
            end if
        end tell
    end tell
end tell";
                CommandExecutor.ExecuteAppleScript(script);
            }
        }
    }
}
