namespace Loupedeck.ExcelPlugin
{
    using System;

    // Formats selected cells as currency
    public class FormatCurrencyCommand : PluginDynamicCommand
    {
        public FormatCurrencyCommand()
            : base(displayName: "Format Currency", description: "Formats selected cells as currency", groupName: "Number Format")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.NumberFormat = "$#,##0.00";
                PluginLog.Info("Formatted as currency");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error formatting as currency");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Format\nCurrency";
    }
}

