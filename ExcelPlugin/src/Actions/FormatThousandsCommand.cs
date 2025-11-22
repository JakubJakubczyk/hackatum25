namespace Loupedeck.ExcelPlugin
{
    using System;

    // Formats numbers with thousands separator
    public class FormatThousandsCommand : PluginDynamicCommand
    {
        public FormatThousandsCommand()
            : base(displayName: "Format Thousands", description: "Formats numbers with thousands separator", groupName: "Number Format")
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

                // Number format with thousands separator and 2 decimal places
                selection.NumberFormat = "#,##0.00";
                
                PluginLog.Info("Formatted selection with thousands separator");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error formatting with thousands separator: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Format\nThousands";
    }
}
