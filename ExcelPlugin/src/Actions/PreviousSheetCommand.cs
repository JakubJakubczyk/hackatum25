namespace Loupedeck.ExcelPlugin
{
    using System;

    // Navigates to the previous worksheet
    public class PreviousSheetCommand : PluginDynamicCommand
    {
        public PreviousSheetCommand()
            : base(displayName: "Previous Sheet", description: "Navigates to the previous worksheet", groupName: "Navigation")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                var (workbook, _) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (workbook == null) return;

                Int32 currentIndex = workbook.ActiveSheet.Index;
                
                if (currentIndex > 1)
                {
                    workbook.Sheets[currentIndex - 1].Activate();
                    PluginLog.Info($"Navigated to previous sheet: {currentIndex - 1}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error navigating to previous sheet");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Previous\nSheet";
    }
}

