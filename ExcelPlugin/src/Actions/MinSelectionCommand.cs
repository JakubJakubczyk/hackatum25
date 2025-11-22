namespace Loupedeck.ExcelPlugin
{
    using System;
    using System.Runtime.InteropServices;

    // Inserts MIN formula: First select the target cell, then activate command to select data range
    public class MinSelectionCommand : PluginDynamicCommand
    {
        public MinSelectionCommand()
            : base(displayName: "Min Selection", description: "Select target cell, then activate to choose data range for MIN formula", groupName: "Functions")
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

                var (_, worksheet) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (worksheet == null)
                {
                    PluginLog.Error("Could not get active worksheet");
                    return;
                }

                // Get the currently active cell (where the formula should be inserted)
                dynamic targetCell = excelApp.ActiveCell;
                if (targetCell == null)
                {
                    targetCell = excelApp.Selection;
                }
                
                if (targetCell == null)
                {
                    PluginLog.Error("Could not get active cell");
                    return;
                }
                
                String targetCellAddress = targetCell.Address;
                
                PluginLog.Info($"Target cell for MIN formula: {targetCellAddress}");

                // Use Excel's InputBox to prompt user to select the data range
                dynamic selectedRange = excelApp.InputBox(
                    "Select the data range for MIN formula:",
                    "MIN Function - Select Range",
                    "",
                    -1,
                    -1,
                    "",
                    "",
                    8  // Type 8 = Range selection
                );

                // Check if user cancelled
                if (selectedRange == null)
                {
                    PluginLog.Info("User cancelled range selection");
                    return;
                }
                
                // Check if the result is Boolean false (user cancelled)
                try
                {
                    if (selectedRange is Boolean && !Convert.ToBoolean(selectedRange))
                    {
                        PluginLog.Info("User cancelled range selection");
                        return;
                    }
                }
                catch
                {
                    // If we can't convert, assume it's a valid range object
                }

                // Get the address of the selected range
                String rangeAddress = selectedRange.Address;
                PluginLog.Info($"Selected range: {rangeAddress}");

                // Insert the MIN formula in the target cell
                targetCell.Formula = $"=MIN({rangeAddress})";
                
                PluginLog.Info($"Successfully inserted MIN formula in {targetCellAddress}: =MIN({rangeAddress})");
            }
            catch (COMException ex)
            {
                // User cancelled the InputBox (returns False)
                if (ex.HResult == -2146827284) // User cancelled
                {
                    PluginLog.Info("User cancelled range selection");
                }
                else
                {
                    PluginLog.Error(ex, "COM error inserting MIN formula");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error inserting MIN formula: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Min\nSelection";
    }
}

