namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts the current date in the selected cell
    public class InsertTodayCommand : PluginDynamicCommand
    {
        public InsertTodayCommand()
            : base(displayName: "Insert Today", description: "Inserts today's date in the selected cell", groupName: "Data Entry")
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

                dynamic activeCell = excelApp.ActiveCell;
                if (activeCell == null)
                {
                    PluginLog.Error("Could not get active cell");
                    return;
                }

                // Insert TODAY() formula (auto-updates)
                activeCell.Formula = "=TODAY()";
                
                // Format as date
                try
                {
                    activeCell.NumberFormat = "m/d/yyyy";
                }
                catch (Exception formatEx)
                {
                    PluginLog.Warning($"Could not set date format: {formatEx.Message}");
                }
                
                PluginLog.Info("Inserted TODAY() formula in active cell");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error inserting today's date: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Insert\nToday";
    }
}
