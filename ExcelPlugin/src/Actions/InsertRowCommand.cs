namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts a new row above the selected cell
    public class InsertRowCommand : PluginDynamicCommand
    {
        public InsertRowCommand()
            : base(displayName: "Insert Row", description: "Inserts a new row above selection", groupName: "Cell Operations")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.EntireRow.Insert();
                PluginLog.Info("Inserted row");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error inserting row");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Insert\nRow";
    }
}

