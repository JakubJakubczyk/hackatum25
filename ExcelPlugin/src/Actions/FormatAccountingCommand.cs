namespace Loupedeck.ExcelPlugin
{
    using System;

    // Formats selected cells with accounting number format
    public class FormatAccountingCommand : PluginDynamicCommand
    {
        public FormatAccountingCommand()
            : base(displayName: "Format Accounting", description: "Formats selected cells with accounting number format", groupName: "Number Format")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null)
                {
                    PluginLog.Error("Could not get selection");
                    return;
                }

                // Accounting format: aligns currency symbols and decimal points
                selection.NumberFormat = "_($* #,##0.00_);_($* (#,##0.00);_($* \"-\"??_);_(@_)";
                
                PluginLog.Info("Formatted selection with accounting number format");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error formatting as accounting: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Format\nAccounting";
    }
}
