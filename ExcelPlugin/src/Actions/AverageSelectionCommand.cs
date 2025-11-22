namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts AVERAGE formula for selected cells
    public class AverageSelectionCommand : PluginDynamicCommand
    {
        public AverageSelectionCommand()
            : base(displayName: "Average Selection", description: "Inserts AVERAGE formula for selected cells", groupName: "Functions")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                var excelApp = ExcelHelper.GetExcelApplication();
                if (excelApp == null) return;

                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                var (_, worksheet) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (worksheet == null) return;

                dynamic activeCell = worksheet.ActiveCell;
                String selectionAddress = selection.Address;
                activeCell.Formula = $"=AVERAGE({selectionAddress})";
                
                PluginLog.Info($"Inserted AVERAGE formula: =AVERAGE({selectionAddress})");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error inserting AVERAGE formula");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Average\nSelection";
    }
}

