namespace Loupedeck.ChromePlugin
{
    using System;

    // This class can be used to connect the Loupedeck plugin to an application.

    public class ChromeApplication : ClientApplication
    {
        public ChromeApplication()
        {
        }

        // This method can be used to link the plugin to a Windows application.
        protected override String GetProcessName() => "chrome";

        // This method can be used to link the plugin to a macOS application.
        protected override String GetBundleName() => "com.google.Chrome";

        // This method can be used to check whether the application is installed or not.
        public override ClientApplicationStatus GetApplicationStatus() => ClientApplicationStatus.Unknown;
    }
}
