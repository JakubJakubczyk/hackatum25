namespace Loupedeck.CursorPlugin
{
    using System;

    // This class can be used to connect the Loupedeck plugin to an application.

    public class CursorApplication : ClientApplication
    {
        public CursorApplication()
        {
        }

        // This method can be used to link the plugin to a Windows application.
        protected override String GetProcessName() => "Cursor";

        // This method can be used to link the plugin to a macOS application.
        protected override String GetBundleName() => "com.todesktop.230313mzl4w4u92";

        // This method can be used to check whether the application is installed or not.
        public override ClientApplicationStatus GetApplicationStatus() => ClientApplicationStatus.Unknown;
    }
}
