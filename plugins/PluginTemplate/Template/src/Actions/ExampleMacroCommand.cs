namespace Loupedeck.{{PLUGIN_NAME}}Plugin
{
    using System;

    /// <summary>
    /// Example command for running Excel macros
    /// This shows how to combine keyboard shortcuts with VBA macro execution
    /// </summary>
    public class ExampleMacroCommand : PluginDynamicCommand
    {
        public ExampleMacroCommand()
            : base(displayName: "Run Macro", 
                   description: "Execute custom macro", 
                   groupName: "{{PLUGIN_NAME}}")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            PluginLog.Info("Executing macro command...");

            // Method 1: Try keyboard shortcut (if macro has one assigned)
            // Example: Alt+F8 opens macro dialog, or Cmd+Shift+M for custom shortcut
            bool success = CommandExecutor.ExecuteKeyboardShortcut("m", "command down, shift down");

            // Method 2: Fallback to direct VBA execution (for Excel/Office)
            if (!success)
            {
                PluginLog.Warning("Keyboard shortcut failed, executing macro directly...");
                
                var macroScript = @"
tell application ""Microsoft Excel""
    activate
    -- Check if workbook is open
    if (count of workbooks) is 0 then
        display dialog ""Please open a workbook first""
        return
    end if
    
    -- Run the macro
    try
        run VB macro ""Module1.YourMacroName""
    on error errMsg
        display dialog ""Macro error: "" & errMsg
    end try
end tell";

                success = CommandExecutor.ExecuteAppleScript(macroScript);
            }

            if (success)
            {
                PluginLog.Info("Macro executed successfully");
            }
            else
            {
                PluginLog.Error("Macro execution failed");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) 
            => "Run Macro";
    }
}
