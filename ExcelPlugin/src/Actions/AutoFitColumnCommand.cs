namespace Loupedeck.ExcelPlugin
{
    using System;

    // Auto-fits the width of selected columns
    public class AutoFitColumnCommand : PluginDynamicCommand
    {
        public AutoFitColumnCommand()
            : base(displayName: "Auto Fit Column", description: "Auto-fits column width to content", groupName: "Formatting")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.EntireColumn.AutoFit();
                PluginLog.Info("Auto-fitted column width");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error auto-fitting column");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Auto Fit\nColumn";
    }
}

