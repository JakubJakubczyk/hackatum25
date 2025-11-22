namespace Loupedeck.ExcelPlugin
{
    using System;

    // Deletes the selected column(s)
    public class DeleteColumnCommand : PluginDynamicCommand
    {
        public DeleteColumnCommand()
            : base(displayName: "Delete Column", description: "Deletes selected column(s)", groupName: "Cell Operations")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.EntireColumn.Delete();
                PluginLog.Info("Deleted column(s)");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error deleting column");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Delete\nColumn";
    }
}

