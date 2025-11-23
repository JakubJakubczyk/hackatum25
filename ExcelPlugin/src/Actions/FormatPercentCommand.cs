namespace Loupedeck.ExcelPlugin
{
    using System;

    // Formats selected cells as percentage
    public class FormatPercentCommand : PluginDynamicCommand
    {
        public FormatPercentCommand()
            : base(displayName: "Format Percent", description: "Formats selected cells as percentage", groupName: "Number Format")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.NumberFormat = "0.00%";
                PluginLog.Info("Formatted as percentage");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error formatting as percentage");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Format\nPercent";
    }
}

