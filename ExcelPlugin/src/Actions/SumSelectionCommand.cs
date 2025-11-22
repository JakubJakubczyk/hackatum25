namespace Loupedeck.ExcelPlugin
{
    using System;
    using System.Runtime.InteropServices;

    // Inserts SUM formula: First select the target cell, then activate command to select data range
    public class SumSelectionCommand : PluginDynamicCommand
    {
        public SumSelectionCommand()
            : base(displayName: "Sum Selection", description: "Select target cell, then activate to choose data range for SUM formula", groupName: "Functions")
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
                PluginLog.Info($"Target cell for SUM formula: {targetCellAddress}");

                dynamic selectedRange = excelApp.InputBox(
                    "Select the data range for SUM formula:",
                    "SUM Function - Select Range",
                    "",
                    -1,
                    -1,
                    "",
                    "",
                    8
                );

                if (selectedRange == null)
                {
                    PluginLog.Info("User cancelled range selection");
                    return;
                }
                
                try
                {
                    if (selectedRange is Boolean && !Convert.ToBoolean(selectedRange))
                    {
                        PluginLog.Info("User cancelled range selection");
                        return;
                    }
                }
                catch { }

                String rangeAddress = selectedRange.Address;
                PluginLog.Info($"Selected range: {rangeAddress}");

                targetCell.Formula = $"=SUM({rangeAddress})";
                
                PluginLog.Info($"Successfully inserted SUM formula in {targetCellAddress}: =SUM({rangeAddress})");
            }
            catch (COMException ex)
            {
                if (ex.HResult == -2146827284)
                {
                    PluginLog.Info("User cancelled range selection");
                }
                else
                {
                    PluginLog.Error(ex, "COM error inserting SUM formula");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error inserting SUM formula: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Sum\nSelection";
    }
}

