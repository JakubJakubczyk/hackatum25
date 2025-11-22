namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts COUNT formula for selected cells
    public class CountSelectionCommand : PluginDynamicCommand
    {
        public CountSelectionCommand()
            : base(displayName: "Count Selection", description: "Inserts COUNT formula for selected cells", groupName: "Functions")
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
                activeCell.Formula = $"=COUNT({selectionAddress})";
                
                PluginLog.Info($"Inserted COUNT formula: =COUNT({selectionAddress})");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error inserting COUNT formula");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Count\nSelection";
    }
}

