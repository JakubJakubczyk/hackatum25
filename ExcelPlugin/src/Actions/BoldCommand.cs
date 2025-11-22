namespace Loupedeck.ExcelPlugin
{
    using System;

    // Toggles bold formatting for selected cells
    public class BoldCommand : PluginDynamicCommand
    {
        public BoldCommand()
            : base(displayName: "Bold", description: "Toggles bold formatting", groupName: "Formatting")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                PluginLog.Info("Bold command activated");

                var excelApp = ExcelHelper.GetExcelApplication();
                if (excelApp == null)
                {
                    PluginLog.Error("Could not get Excel application");
                    return;
                }
                
                // Debug: Check if Excel is visible
                try
                {
                    Boolean isVisible = excelApp.Visible;
                    String caption = excelApp.Caption;
                    PluginLog.Info($"Excel instance - Visible: {isVisible}, Caption: {caption}");
                }
                catch (Exception ex)
                {
                    PluginLog.Warning($"Could not read Excel properties: {ex.Message}");
                }

                var (_, worksheet) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (worksheet == null)
                {
                    PluginLog.Error("Could not get active worksheet - make sure Excel has a workbook open");
                    return;
                }

                // Try to get selection, fall back to active cell if no selection
                dynamic range = null;
                try
                {
                    range = excelApp.Selection;
                    if (range == null)
                    {
                        PluginLog.Warning("Selection is null, using active cell");
                        range = excelApp.ActiveCell;
                    }
                }
                catch (Exception ex)
                {
                    PluginLog.Warning($"Could not get selection: {ex.Message}, using active cell");
                    try
                    {
                        range = excelApp.ActiveCell;
                    }
                    catch
                    {
                        PluginLog.Error("Could not get active cell either");
                        return;
                    }
                }

                if (range == null)
                {
                    PluginLog.Error("Could not get range or active cell");
                    return;
                }

                // Get current bold state
                Boolean currentBold = false;
                try
                {
                    dynamic boldValue = range.Font.Bold;
                    currentBold = Convert.ToBoolean(boldValue);
                }
                catch (Exception ex)
                {
                    PluginLog.Warning($"Could not read current bold state: {ex.Message}");
                }
                
                // Toggle bold
                try
                {
                    // Ensure screen updating is on
                    Boolean wasScreenUpdating = true;
                    try
                    {
                        wasScreenUpdating = excelApp.ScreenUpdating;
                        excelApp.ScreenUpdating = false;
                    }
                    catch { }
                    
                    range.Font.Bold = !currentBold;
                    
                    // Force Excel to refresh/repaint
                    try
                    {
                        excelApp.ScreenUpdating = true;
                        if (!wasScreenUpdating)
                        {
                            excelApp.ScreenUpdating = false;
                        }
                    }
                    catch { }
                    
                    PluginLog.Info($"Bold toggled from {currentBold} to {!currentBold} for range: {range.Address}");
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, $"Error setting bold: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error toggling bold: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Bold";
    }
}

