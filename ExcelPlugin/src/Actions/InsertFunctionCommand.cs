namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts a custom function at the current cell
    // actionParameter can contain the function name (e.g., "SUM", "AVERAGE", "IF", etc.)
    public class InsertFunctionCommand : PluginDynamicCommand
    {
        public InsertFunctionCommand()
            : base(displayName: "Insert Function", description: "Inserts a function at current cell. Use actionParameter for function name", groupName: "Functions")
        {
            this.AddParameter("function", "Function Name", "Text");
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                if (String.IsNullOrEmpty(actionParameter))
                {
                    PluginLog.Warning("No function name provided");
                    return;
                }

                var (_, worksheet) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (worksheet == null) return;

                dynamic activeCell = worksheet.ActiveCell;
                
                // Insert function with opening parenthesis
                activeCell.Formula = $"={actionParameter.ToUpper()}(";
                
                // Move cursor inside the parentheses
                var excelApp = ExcelHelper.GetExcelApplication();
                excelApp.SendKeys("{RIGHT}", false);
                
                PluginLog.Info($"Inserted function: ={actionParameter.ToUpper()}(");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error inserting function");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize)
        {
            if (String.IsNullOrEmpty(actionParameter))
                return "Insert\nFunction";
            return $"Insert\n{actionParameter.ToUpper()}";
        }
    }
}

