namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts a SUM formula in the cell below the current selection
    public class InsertSumBelowCommand : PluginDynamicCommand
    {
        public InsertSumBelowCommand()
            : base(displayName: "Sum Below", description: "Inserts SUM formula in cell below selection", groupName: "Functions")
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

                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null)
                {
                    PluginLog.Error("Could not get selection");
                    return;
                }

                try
                {
                    String selectionAddress = selection.Address;
                    
                    // Get the row and column info
                    Int32 lastRow = selection.Row + selection.Rows.Count;
                    Int32 column = selection.Column;
                    
                    // Get the worksheet
                    var (_, worksheet) = ExcelHelper.GetActiveWorkbookAndSheet();
                    if (worksheet == null) return;
                    
                    // Get the cell below the selection
                    dynamic cellBelow = worksheet.Cells[lastRow, column];
                    
                    // Insert SUM formula
                    cellBelow.Formula = $"=SUM({selectionAddress})";
                    
                    // Apply bold formatting to the sum cell
                    try
                    {
                        cellBelow.Font.Bold = true;
                    }
                    catch { }
                    
                    PluginLog.Info($"Inserted SUM formula below selection: =SUM({selectionAddress})");
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, $"Error inserting SUM below: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error in sum below command: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Sum\nBelow";
    }
}
