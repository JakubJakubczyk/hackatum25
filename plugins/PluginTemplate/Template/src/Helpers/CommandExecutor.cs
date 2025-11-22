namespace Loupedeck.{{PLUGIN_NAME}}Plugin
{
    using System;
    using System.Diagnostics;

    /// <summary>
    /// Helper class for executing commands with keyboard shortcuts and AppleScript fallback
    /// </summary>
    public static class CommandExecutor
    {
        /// <summary>
        /// Execute a keyboard shortcut
        /// </summary>
        public static bool ExecuteKeyboardShortcut(string key, string modifiers = "", string processName = null)
        {
            try
            {
                string modifierClause = string.IsNullOrEmpty(modifiers) ? "" : $" using {{{modifiers}}}";
                string processClause = string.IsNullOrEmpty(processName) 
                    ? "" 
                    : $"tell process \"{processName}\" to ";

                var appleScript = $@"
tell application ""System Events""
    {processClause}keystroke ""{key}""{modifierClause}
end tell";

                var result = ExecuteAppleScript(appleScript);
                PluginLog.Info($"Keyboard shortcut executed: {key} {modifiers}");
                return result;
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Keyboard shortcut failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Execute a key code (for function keys, arrows, etc.)
        /// </summary>
        public static bool ExecuteKeyCode(int keyCode, string modifiers = "", string processName = null)
        {
            try
            {
                string modifierClause = string.IsNullOrEmpty(modifiers) ? "" : $" using {{{modifiers}}}";
                string processClause = string.IsNullOrEmpty(processName) 
                    ? "" 
                    : $"tell process \"{processName}\" to ";

                var appleScript = $@"
tell application ""System Events""
    {processClause}key code {keyCode}{modifierClause}
end tell";

                var result = ExecuteAppleScript(appleScript);
                PluginLog.Info($"Key code executed: {keyCode} {modifiers}");
                return result;
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Key code failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Execute custom AppleScript
        /// </summary>
        public static bool ExecuteAppleScript(string appleScript)
        {
            try
            {
                var process = new Process();
                process.StartInfo.FileName = "osascript";
                process.StartInfo.Arguments = "-";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;
                process.StartInfo.RedirectStandardInput = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.Start();

                process.StandardInput.Write(appleScript);
                process.StandardInput.Close();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrEmpty(output))
                {
                    PluginLog.Info($"AppleScript Output: {output}");
                }

                if (!string.IsNullOrEmpty(error))
                {
                    PluginLog.Error($"AppleScript Error: {error}");
                    return false;
                }

                return process.ExitCode == 0;
            }
            catch (Exception ex)
            {
                PluginLog.Error($"AppleScript execution failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Common key codes for function keys and special keys
        /// </summary>
        public static class KeyCodes
        {
            public const int F1 = 122;
            public const int F2 = 120;
            public const int F3 = 99;
            public const int F4 = 118;
            public const int F5 = 96;
            public const int F6 = 97;
            public const int F7 = 98;
            public const int F8 = 100;
            public const int F9 = 101;
            public const int F10 = 109;
            public const int F11 = 103;
            public const int F12 = 111;

            public const int UpArrow = 126;
            public const int DownArrow = 125;
            public const int LeftArrow = 123;
            public const int RightArrow = 124;

            public const int Escape = 53;
            public const int Delete = 51;
            public const int ForwardDelete = 117;
            public const int Home = 115;
            public const int End = 119;
            public const int PageUp = 116;
            public const int PageDown = 121;
        }
    }
}
