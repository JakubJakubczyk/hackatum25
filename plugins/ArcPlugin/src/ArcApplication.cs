namespace Loupedeck.ArcPlugin
{
    using System;

    // This class can be used to connect the Loupedeck plugin to an application.

    public class ArcApplication : ClientApplication
    {
        public ArcApplication()
        {
        }

        // This method can be used to link the plugin to a Windows application.
        protected override String GetProcessName() => "Arc";

        // This method can be used to link the plugin to a macOS application.
        protected override String GetBundleName() => "company.thebrowser.Browser";

        // This method can be used to check whether the application is installed or not.
        public override ClientApplicationStatus GetApplicationStatus() => ClientApplicationStatus.Unknown;
    }
}
