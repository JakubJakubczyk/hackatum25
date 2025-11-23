namespace Loupedeck.ExcelPlugin
{
    using System;

    // This class connects the Loupedeck plugin to Microsoft Excel.

    public class ExcelApplication : ClientApplication
    {
        public ExcelApplication()
        {
        }

        // This method links the plugin to the Excel process on Windows.
        protected override String GetProcessName() => "EXCEL";

        // This method links the plugin to Excel on macOS.
        protected override String GetBundleName() => "com.microsoft.Excel";

        // This method checks whether Excel is installed or not.
        public override ClientApplicationStatus GetApplicationStatus()
        {
            // Try to check if Excel is available via COM
            try
            {
                var type = Type.GetTypeFromProgID("Excel.Application");
                if (type != null)
                {
                    return ClientApplicationStatus.Installed;
                }
            }
            catch
            {
                // Excel might not be installed
            }

            return ClientApplicationStatus.Unknown;
        }
    }
}

