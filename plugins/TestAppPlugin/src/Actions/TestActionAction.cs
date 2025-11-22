using Loupedeck;
using System;

namespace Loupedeck.TestAppPlugin
{
    public class TestActionAction : PluginDynamicCommand
    {
        public TestActionAction() : base(displayName: "Test Action", description: "Test action", groupName: "Actions")
        {
        }

        protected override void RunCommand(string actionParameter)
        {
            PluginLog.Info("Running TestActionAction: Test action");
        }
    }
}