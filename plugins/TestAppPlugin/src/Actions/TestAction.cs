using Loupedeck;
using System;

namespace Loupedeck.TestAppPlugin
{
    public class TestAction : PluginDynamicCommand
    {
        public TestAction() : base(displayName: "Test", description: "Test", groupName: "Actions")
        {
        }

        protected override void RunCommand(string actionParameter)
        {
            PluginLog.Info("Running TestAction: Test");
        }
    }
}