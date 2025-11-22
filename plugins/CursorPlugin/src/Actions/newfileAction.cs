using System;
using Loupedeck;

namespace Loupedeck.CursorPlugin
{
    public class newfileAction : PluginDynamicCommand
    {
        public newfileAction() : base(displayName: "New File", description: "Creates a new empty file", groupName: "Cursor")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            ModifierKey modifier = ModifierKey.Control;

            if (Environment.OSVersion.Platform == PlatformID.Unix || Environment.OSVersion.Platform == PlatformID.MacOSX)
            {
                modifier = ModifierKey.Command;
            }

            this.Plugin.ClientApplication.SendKeyboardShortcut(VirtualKeyCode.KeyN, modifier);
        }
    }
}