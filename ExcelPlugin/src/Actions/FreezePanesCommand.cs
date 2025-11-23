namespace Loupedeck.ExcelPlugin
{
    using System;

    // Freezes panes at the current selection
    public class FreezePanesCommand : PluginDynamicCommand
    {
        public FreezePanesCommand()
            : base(displayName: "Freeze Panes", description: "Freezes panes at the current position", groupName: "View")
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

                // Check if panes are already frozen
                try
                {
                    if (excelApp.ActiveWindow.FreezePanes)
                    {
                        // Unfreeze
                        excelApp.ActiveWindow.FreezePanes = false;
                        PluginLog.Info("Unfroze panes");
                    }
                    else
                    {
                        // Freeze at current selection
                        excelApp.ActiveWindow.FreezePanes = true;
                        PluginLog.Info("Froze panes at current selection");
                    }
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, $"Error toggling freeze panes: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error in freeze panes command: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Freeze\nPanes";
    }
}
