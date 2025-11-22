namespace Loupedeck.ExcelPlugin
{
    using System;
    using System.Runtime.InteropServices;

    // This class implements a command that opens Excel, creates a new workbook, and sets A1 value.

    public class CreateWorkbookCommand : PluginDynamicCommand
    {
        // Initializes the command class.
        public CreateWorkbookCommand()
            : base(displayName: "New Workbook", description: "Opens Excel, creates a new workbook, and sets A1", groupName: "Excel")
        {
        }

        // This method is called when the user executes the command.
        protected override void RunCommand(String actionParameter)
        {
            try
            {
                PluginLog.Info("Creating new Excel workbook...");

                // Get the Excel Application COM object
                Type excelType = Type.GetTypeFromProgID("Excel.Application");
                if (excelType == null)
                {
                    PluginLog.Error("Excel is not installed or not available");
                    return;
                }

                dynamic excelApp = Activator.CreateInstance(excelType);
                
                // Make Excel visible
                excelApp.Visible = true;
                
                // Create a new workbook
                dynamic workbooks = excelApp.Workbooks;
                dynamic workbook = workbooks.Add();
                
                // Get the active worksheet
                dynamic worksheet = workbook.ActiveSheet;
                
                // Set the value in cell A1
                dynamic range = worksheet.Range("A1");
                range.Value = "This Excel-Plugin is amazing!";
                
                PluginLog.Info("Successfully created workbook and set A1 value");
            }
            catch (COMException ex)
            {
                PluginLog.Error(ex, "COM error while interacting with Excel");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error creating Excel workbook");
            }
        }

        // This method is called when Loupedeck needs to show the command on the console or the UI.
        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "New Workbook\nSet A1";
    }
}

