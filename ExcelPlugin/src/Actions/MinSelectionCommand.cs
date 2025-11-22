namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts MIN formula for selected cells
    public class MinSelectionCommand : PluginDynamicCommand
    {
        public MinSelectionCommand()
            : base(displayName: "Min Selection", description: "Inserts MIN formula for selected cells", groupName: "Functions")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                var (_, worksheet) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (worksheet == null) return;

                dynamic activeCell = worksheet.ActiveCell;
                String selectionAddress = selection.Address;
                activeCell.Formula = $"=MIN({selectionAddress})";
                
                PluginLog.Info($"Inserted MIN formula: =MIN({selectionAddress})");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error inserting MIN formula");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Min\nSelection";
    }
}

