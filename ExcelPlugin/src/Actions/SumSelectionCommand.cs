namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts SUM formula for selected cells at the cell next to selection
    public class SumSelectionCommand : PluginDynamicCommand
    {
        public SumSelectionCommand()
            : base(displayName: "Sum Selection", description: "Inserts SUM formula for selected cells", groupName: "Functions")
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

                // Get the active cell (where we'll insert the formula)
                dynamic activeCell = worksheet.ActiveCell;
                
                // Get selection address
                String selectionAddress = selection.Address;
                
                // Insert SUM formula
                activeCell.Formula = $"=SUM({selectionAddress})";
                
                PluginLog.Info($"Inserted SUM formula: =SUM({selectionAddress})");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error inserting SUM formula");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Sum\nSelection";
    }
}

