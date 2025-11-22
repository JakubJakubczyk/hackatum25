using Loupedeck;
using System;

namespace Loupedeck.CursorPlugin
{
    public class NewActionAction : PluginDynamicCommand
    {
        public NewActionAction() : base(displayName: "NewAction Action", description: "action", groupName: "Actions")
        {
        }

        protected override void RunCommand(string actionParameter)
        {
            PluginLog.Info("Running NewActionAction: action");
            // Mock implementation for testing
        }
    }
}