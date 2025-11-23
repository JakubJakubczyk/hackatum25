namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts a new column to the left of the selected cell
    public class InsertColumnCommand : PluginDynamicCommand
    {
        public InsertColumnCommand()
            : base(displayName: "Insert Column", description: "Inserts a new column to the left of selection", groupName: "Cell Operations")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.EntireColumn.Insert();
                PluginLog.Info("Inserted column");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error inserting column");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Insert\nColumn";
    }
}

