# Command Examples and Patterns

This file shows different patterns for creating commands with the hybrid approach.

## Pattern 1: Keyboard Shortcut Only (Simplest)

For universal shortcuts that work everywhere:

```csharp
public class CopyCommand : PluginDynamicCommand
{
    protected override void RunCommand(String actionParameter)
    {
        // Just use the keyboard shortcut
        CommandExecutor.ExecuteKeyboardShortcut("c", "command down");
    }
}
```

**Common shortcuts:**
- Save: `s` + `command down`
- Copy: `c` + `command down`
- Paste: `v` + `command down`
- Undo: `z` + `command down`
- Redo: `z` + `command down, shift down`

## Pattern 2: Keyboard with App-Specific Fallback

Try universal shortcut first, then app-specific command:

```csharp
public class NewTabCommand : PluginDynamicCommand
{
    protected override void RunCommand(String actionParameter)
    {
        // Try Cmd+T first
        bool success = CommandExecutor.ExecuteKeyboardShortcut("t", "command down");
        
        // Fallback to app-specific
        if (!success)
        {
            var script = @"tell application ""Chrome"" to make new tab";
            CommandExecutor.ExecuteAppleScript(script);
        }
    }
}
```

## Pattern 3: App-Specific with Keyboard Fallback

For apps with unique commands, try specific first:

```csharp
public class ExcelMacroCommand : PluginDynamicCommand
{
    protected override void RunCommand(String actionParameter)
    {
        // Try Excel VBA first
        var script = @"tell application ""Excel"" to run VB macro ""Module1.Format""";
        bool success = CommandExecutor.ExecuteAppleScript(script);
        
        // Fallback to keyboard shortcut if macro isn't available
        if (!success)
        {
            CommandExecutor.ExecuteKeyboardShortcut("m", "command down, shift down");
        }
    }
}
```

## Pattern 4: Function Keys

For apps that use F-keys:

```csharp
public class RefreshCommand : PluginDynamicCommand
{
    protected override void RunCommand(String actionParameter)
    {
        // F5 for refresh (browsers, SAP, etc.)
        CommandExecutor.ExecuteKeyCode(CommandExecutor.KeyCodes.F5);
    }
}
```

## Pattern 5: Multiple Shortcuts in Sequence

For complex workflows:

```csharp
public class ExportPDFCommand : PluginDynamicCommand
{
    protected override void RunCommand(String actionParameter)
    {
        // Cmd+P to open print dialog
        CommandExecutor.ExecuteKeyboardShortcut("p", "command down");
        
        // Wait a bit
        System.Threading.Thread.Sleep(500);
        
        // Tab to navigate to PDF option
        CommandExecutor.ExecuteKeyboardShortcut("tab", "");
        
        // Enter to confirm
        CommandExecutor.ExecuteKeyCode(36); // Return key
    }
}
```

## Pattern 6: SAP Transaction

For SAP or similar business applications:

```csharp
public class SAPExecuteCommand : PluginDynamicCommand
{
    protected override void RunCommand(String actionParameter)
    {
        var script = @"
tell application ""System Events""
    tell process ""saplogon""
        keystroke ""v"" using {command down}  -- Paste transaction
        delay 0.2
        key code 36  -- Enter
    end tell
end tell";
        CommandExecutor.ExecuteAppleScript(script);
    }
}
```

## Available Key Codes

```csharp
// Function keys
CommandExecutor.KeyCodes.F1 through F12

// Arrow keys  
CommandExecutor.KeyCodes.UpArrow
CommandExecutor.KeyCodes.DownArrow
CommandExecutor.KeyCodes.LeftArrow
CommandExecutor.KeyCodes.RightArrow

// Special keys
CommandExecutor.KeyCodes.Escape
CommandExecutor.KeyCodes.Delete
CommandExecutor.KeyCodes.Home
CommandExecutor.KeyCodes.End
CommandExecutor.KeyCodes.PageUp
CommandExecutor.KeyCodes.PageDown
```

## Modifiers

Combine with `command down`, `shift down`, `option down`, `control down`:

```csharp
// Cmd+Shift+N
"command down, shift down"

// Cmd+Option+T  
"command down, option down"

// Ctrl+Alt+Delete
"control down, option down"
```

## Best Practices

1. **Start simple**: Try keyboard shortcuts first
2. **Add fallback**: Only if shortcuts aren't reliable
3. **Log everything**: Use PluginLog for debugging
4. **Test in Terminal**: Run AppleScript in terminal before coding
5. **User feedback**: Consider adding visual confirmation
