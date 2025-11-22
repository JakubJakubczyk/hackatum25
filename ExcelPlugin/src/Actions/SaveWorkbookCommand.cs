namespace Loupedeck.ExcelPlugin
{
    using System;

    // Saves the current workbook
    public class SaveWorkbookCommand : PluginDynamicCommand
    {
        public SaveWorkbookCommand()
            : base(displayName: "Save", description: "Saves the current workbook", groupName: "File")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                var excelApp = ExcelHelper.GetExcelApplication();
                if (excelApp == null)
                {
                    PluginLog.Error("Could not get Excel application");
                    return;
                }

                var (workbook, _) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (workbook == null)
                {
                    PluginLog.Error("Could not get active workbook");
                    return;
                }

                try
                {
                    workbook.Save();
                    PluginLog.Info("Workbook saved successfully");
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, $"Error saving workbook: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error in save command: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Save";
    }
}
