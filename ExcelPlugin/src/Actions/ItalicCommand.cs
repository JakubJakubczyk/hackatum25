namespace Loupedeck.ExcelPlugin
{
    using System;

    // Toggles italic formatting for selected cells
    public class ItalicCommand : PluginDynamicCommand
    {
        public ItalicCommand()
            : base(displayName: "Italic", description: "Toggles italic formatting", groupName: "Formatting")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null) return;

                selection.Font.Italic = !selection.Font.Italic;
                PluginLog.Info($"Italic toggled: {selection.Font.Italic}");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error toggling italic");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Italic";
    }
}

