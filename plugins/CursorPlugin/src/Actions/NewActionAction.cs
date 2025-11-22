using Loupedeck;
using System;

namespace Loupedeck.CursorPlugin
{
    public class NewActionAction : PluginDynamicCommand
    {
        public NewActionAction() : base(displayName: "New File", description: "create an action that creates a new file for cursor", groupName: "Actions")
        {
        }

        protected override void RunCommand(string actionParameter)
        {
            PluginLog.Info("Running NewActionAction: create an action that creates a new file for cursor");
            // To implement the keystroke (Ctrl+N for New File), an InputSimulator library is typically used.
            // Example: new InputSimulator().Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_N);
        }
    }
}