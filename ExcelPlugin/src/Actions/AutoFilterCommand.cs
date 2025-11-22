namespace Loupedeck.ExcelPlugin
{
    using System;

    // Toggles AutoFilter on the current region
    public class AutoFilterCommand : PluginDynamicCommand
    {
        public AutoFilterCommand()
            : base(displayName: "Auto Filter", description: "Toggles AutoFilter on/off", groupName: "Data")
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

                // Toggle AutoFilter
                try
                {
                    Boolean currentState = false;
                    try
                    {
                        dynamic autoFilterMode = worksheet.AutoFilterMode;
                        currentState = Convert.ToBoolean(autoFilterMode);
                    }
                    catch
                    {
                        currentState = false;
                    }

                    if (currentState)
                    {
                        // Turn off AutoFilter
                        worksheet.AutoFilterMode = false;
                        PluginLog.Info("AutoFilter turned off");
                    }
                    else
                    {
                        // Turn on AutoFilter
                        dynamic currentRegion = excelApp.ActiveCell.CurrentRegion;
                        currentRegion.AutoFilter();
                        PluginLog.Info("AutoFilter turned on");
                    }
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, $"Error toggling AutoFilter: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error in AutoFilter command: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Auto\nFilter";
    }
}
