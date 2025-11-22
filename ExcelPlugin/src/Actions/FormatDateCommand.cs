namespace Loupedeck.ExcelPlugin
{
    using System;

    // Formats selected cells as date
    public class FormatDateCommand : PluginDynamicCommand
    {
        public FormatDateCommand()
            : base(displayName: "Format Date", description: "Formats selected cells as date", groupName: "Number Format")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.NumberFormat = "mm/dd/yyyy";
                PluginLog.Info("Formatted as date");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error formatting as date");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Format\nDate";
    }
}

