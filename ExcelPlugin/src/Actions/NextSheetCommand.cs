namespace Loupedeck.ExcelPlugin
{
    using System;

    // Navigates to the next worksheet
    public class NextSheetCommand : PluginDynamicCommand
    {
        public NextSheetCommand()
            : base(displayName: "Next Sheet", description: "Navigates to the next worksheet", groupName: "Navigation")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                var (workbook, _) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (workbook == null) return;

                Int32 currentIndex = workbook.ActiveSheet.Index;
                Int32 totalSheets = workbook.Sheets.Count;
                
                if (currentIndex < totalSheets)
                {
                    workbook.Sheets[currentIndex + 1].Activate();
                    PluginLog.Info($"Navigated to next sheet: {currentIndex + 1}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error navigating to next sheet");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Next\nSheet";
    }
}

