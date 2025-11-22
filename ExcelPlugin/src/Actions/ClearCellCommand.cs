namespace Loupedeck.ExcelPlugin
{
    using System;

    // Clears the content of selected cells
    public class ClearCellCommand : PluginDynamicCommand
    {
        public ClearCellCommand()
            : base(displayName: "Clear Cell", description: "Clears content of selected cells", groupName: "Cell Operations")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.ClearContents();
                PluginLog.Info("Cleared cell contents");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error clearing cell");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Clear\nCell";
    }
}

