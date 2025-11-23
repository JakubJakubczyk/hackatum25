namespace Loupedeck.ExcelPlugin
{
    using System;
    using System.Runtime.InteropServices;

    // Inserts MAX formula: First select the target cell, then activate command to select data range
    public class MaxSelectionCommand : PluginDynamicCommand
    {
        public MaxSelectionCommand()
            : base(displayName: "Max Selection", description: "Select target cell, then activate to choose data range for MAX formula", groupName: "Functions")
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
                // Use Application.ActiveCell instead of worksheet.ActiveCell for better compatibility
                dynamic targetCell = excelApp.ActiveCell;
                if (targetCell == null)
                {
                    // Fallback: get from selection
                    targetCell = excelApp.Selection;
                }
                
                if (targetCell == null)
                {
                    PluginLog.Error("Could not get active cell");
                    return;
                }
                
                String targetCellAddress = targetCell.Address;
                
                PluginLog.Info($"Target cell for MAX formula: {targetCellAddress}");

                // Use Excel's InputBox to prompt user to select the data range
                // Type 8 = Range selection (xlRange)
                // InputBox parameters: Prompt, Title, Default, Left, Top, HelpFile, HelpContextID, Type
                dynamic selectedRange = excelApp.InputBox(
                    "Select the data range for MAX formula:",
                    "MAX Function - Select Range",
                    "",
                    -1,
                    -1,
                    "",
                    "",
                    8  // Type 8 = Range selection
                );

                // Check if user cancelled (InputBox returns False when cancelled)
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

                // Insert the MAX formula in the target cell
                targetCell.Formula = $"=MAX({rangeAddress})";
                
                PluginLog.Info($"Successfully inserted MAX formula in {targetCellAddress}: =MAX({rangeAddress})");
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
                    PluginLog.Error(ex, "COM error inserting MAX formula");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error inserting MAX formula: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Max\nSelection";
    }
}

