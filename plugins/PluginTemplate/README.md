# Loupedeck Plugin Generator

This template allows you to quickly generate new Loupedeck plugins for any application with minimal configuration.

## Quick Start

1. **Edit the configuration**:
   ```bash
   cp plugin-config.example.json plugin-config.json
   # Edit plugin-config.json with your app details
   ```

2. **Generate the plugin**:
   ```bash
   ./generate-plugin.sh
   ```

3. **Build and deploy**:
   ```bash
   cd ../{YourPluginName}Plugin
   /usr/local/share/dotnet/dotnet build src/
   ```

4. **Restart Loupedeck** to see your plugin!

## Configuration

Edit `plugin-config.json` with your application details:

```json
{
  "pluginName": "Spotify",
  "appBundleId": "com.spotify.client",
  "appProcessName": "Spotify",
  "appDisplayName": "Spotify",
  "description": "A plugin to control Spotify music player",
  "author": "Your Name",
  "version": "1.0"
}
```

### Finding App Details

**Bundle ID (macOS)**:
```bash
osascript -e 'id of app "YourApp"'
```

**Process Name (Windows/macOS)**:
- Look in Activity Monitor (Mac) or Task Manager (Windows)
- Usually the app name without .app extension

## What's Included

Generated plugins include:
- ✅ **Hybrid Command System** - Keyboard shortcuts with app-specific fallback
- ✅ **CommandExecutor Helper** - Easy execution of shortcuts and AppleScript
- ✅ **Example Commands** - NewTab, Save, and Macro examples
- ✅ **Error Handling** - Automatic fallback if primary method fails
- ✅ **Comprehensive Logging** - Debug via Loupedeck logs

### Command Approach

The template uses a **hybrid approach** for maximum compatibility:

1. **Primary**: Keyboard shortcuts (universal, simple)
2. **Fallback**: App-specific commands (reliable, powerful)

Example:
```csharp
// Try Cmd+T first (works in most apps)
bool success = CommandExecutor.ExecuteKeyboardShortcut("t", "command down");

// Fallback to app-specific if needed
if (!success) {
    CommandExecutor.ExecuteAppleScript(@"tell app ""Chrome"" to make new tab");
}
```

This means your plugin will work even if:
- The app doesn't support AppleScript
- Shortcuts change between versions
- Running on different configurations

## Adding Custom Commands

See `COMMAND_EXAMPLES.md` for detailed patterns and examples.

### Quick Start

1. Create a new file in `{PluginName}Plugin/src/Actions/`
2. Use one of these patterns:

**Simple keyboard shortcut:**
```csharp
public class MyCommand : PluginDynamicCommand
{
    protected override void RunCommand(String actionParameter)
    {
        CommandExecutor.ExecuteKeyboardShortcut("s", "command down");
    }
}
```

**With fallback:**
```csharp
protected override void RunCommand(String actionParameter)
{
    bool success = CommandExecutor.ExecuteKeyboardShortcut("t", "command down");
    if (!success) {
        var script = @"tell app ""MyApp"" to do something";
        CommandExecutor.ExecuteAppleScript(script);
    }
}
```

3. Rebuild the plugin
4. Restart Loupedeck

## Requirements

- **.NET 8.0 SDK** (Already installed at `/usr/local/share/dotnet/dotnet`)
- **jq** for JSON parsing: `brew install jq`
- **Loupedeck software** installed

## Troubleshooting

**Plugin not showing up?**
- Restart Loupedeck
- Check `~/Library/Application Support/Logi/LogiPluginService/Logs/plugin_logs/`

**Build errors?**
- Ensure .NET 8.0 SDK is installed
- Check that PluginApi.dll exists at `/Applications/Utilities/LogiPluginService.app/Contents/MonoBundle/`

**AppleScript errors?**
- Grant Loupedeck accessibility permissions in System Settings
- Verify app name with `osascript -e 'tell application "System Events" to get name of every application process'`

## Examples

See the existing plugins for reference:
- `ChromePlugin/` - Google Chrome integration
- `ArcPlugin/` - Arc browser integration

## License

MIT
