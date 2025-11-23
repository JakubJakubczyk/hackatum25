namespace Loupedeck.ExcelPlugin
{
    using System;

    // Toggles underline formatting for selected cells
    public class UnderlineCommand : PluginDynamicCommand
    {
        public UnderlineCommand()
            : base(displayName: "Underline", description: "Toggles underline formatting", groupName: "Formatting")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.Font.Underline = selection.Font.Underline == 2 ? 0 : 2; // 2 = xlUnderlineStyleSingle
                PluginLog.Info("Underline toggled");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error toggling underline");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Underline";
    }
}

