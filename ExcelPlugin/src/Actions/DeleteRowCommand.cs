namespace Loupedeck.ExcelPlugin
{
    using System;

    // Deletes the selected row(s)
    public class DeleteRowCommand : PluginDynamicCommand
    {
        public DeleteRowCommand()
            : base(displayName: "Delete Row", description: "Deletes selected row(s)", groupName: "Cell Operations")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.EntireRow.Delete();
                PluginLog.Info("Deleted row(s)");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error deleting row");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Delete\nRow";
    }
}

