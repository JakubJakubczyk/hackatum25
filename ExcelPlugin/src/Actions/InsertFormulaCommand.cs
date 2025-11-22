namespace Loupedeck.ExcelPlugin
{
    using System;

    // Inserts a custom formula at the current cell
    // actionParameter contains the formula (e.g., "=A1+B1", "=IF(A1>0,1,0)", etc.)
    public class InsertFormulaCommand : PluginDynamicCommand
    {
        public InsertFormulaCommand()
            : base(displayName: "Insert Formula", description: "Inserts a custom formula. Use actionParameter for formula (e.g., =A1+B1)", groupName: "Formulas")
        {
            this.AddParameter("formula", "Formula", "Text");
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                if (String.IsNullOrEmpty(actionParameter))
                {
                    PluginLog.Warning("No formula provided");
                    return;
                }

                var (_, worksheet) = ExcelHelper.GetActiveWorkbookAndSheet();
                if (worksheet == null) return;

                dynamic activeCell = worksheet.ActiveCell;
                
                // Ensure formula starts with =
                String formula = actionParameter.StartsWith("=") ? actionParameter : "=" + actionParameter;
                activeCell.Formula = formula;
                
                PluginLog.Info($"Inserted formula: {formula}");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error inserting formula: {actionParameter}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize)
        {
            if (String.IsNullOrEmpty(actionParameter))
                return "Insert\nFormula";
            
            String display = actionParameter.Length > 10 ? actionParameter.Substring(0, 10) + "..." : actionParameter;
            return $"Formula\n{display}";
        }
    }
}

