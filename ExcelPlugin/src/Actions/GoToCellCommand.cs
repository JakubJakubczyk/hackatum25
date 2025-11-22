namespace Loupedeck.ExcelPlugin
{
    using System;

    // Navigates to a specific cell (e.g., "A1", "B5", etc.)
    public class GoToCellCommand : PluginDynamicCommand
    {
        public GoToCellCommand()
            : base(displayName: "Go To Cell", description: "Navigates to a specific cell. Use actionParameter for cell address (e.g., A1)", groupName: "Navigation")
        {
            this.AddParameter("cell", "Cell Address", "Text");
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                if (String.IsNullOrEmpty(actionParameter))
                {
                    PluginLog.Warning("No cell address provided");
                    return;
                }

                var (_, worksheet) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (worksheet == null) return;

                dynamic range = worksheet.Range(actionParameter.ToUpper());
                range.Select();
                
                PluginLog.Info($"Navigated to cell: {actionParameter.ToUpper()}");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error navigating to cell: {actionParameter}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize)
        {
            if (String.IsNullOrEmpty(actionParameter))
                return "Go To\nCell";
            return $"Go To\n{actionParameter.ToUpper()}";
        }
    }
}

