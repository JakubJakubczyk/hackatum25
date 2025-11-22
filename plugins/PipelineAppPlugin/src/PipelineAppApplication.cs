namespace Loupedeck.PipelineAppPlugin
{
    using System;

    // This class can be used to connect the Loupedeck plugin to an application.

    public class PipelineAppApplication : ClientApplication
    {
        public PipelineAppApplication()
        {
        }

        // This method can be used to link the plugin to a Windows application.
        protected override String GetProcessName() => "{{APP_PROCESS_NAME}}";

        // This method can be used to link the plugin to a macOS application.
        protected override String GetBundleName() => "{{APP_BUNDLE_ID}}";

        // This method can be used to check whether the application is installed or not.
        public override ClientApplicationStatus GetApplicationStatus() => ClientApplicationStatus.Unknown;
    }
}
