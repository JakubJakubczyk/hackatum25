namespace Loupedeck.ExcelPlugin
{
    using System;

    // Merges or unmerges selected cells
    public class MergeCellsCommand : PluginDynamicCommand
    {
        public MergeCellsCommand()
            : base(displayName: "Merge Cells", description: "Merges or unmerges selected cells", groupName: "Formatting")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                dynamic selection = ExcelHelper.GetSelection();
                if (selection == null)
                {
                    PluginLog.Error("Could not get selection");
                    return;
                }

                try
                {
                    // Check if already merged
                    dynamic mergeCells = selection.MergeCells;
                    Boolean isMerged = false;
                    
                    try
                    {
                        isMerged = Convert.ToBoolean(mergeCells);
                    }
                    catch
                    {
                        // If conversion fails, assume not merged
                        isMerged = false;
                    }

                    if (isMerged)
                    {
                        // Unmerge
                        selection.UnMerge();
                        PluginLog.Info("Cells unmerged");
                    }
                    else
                    {
                        // Merge and center
                        selection.Merge();
                        selection.HorizontalAlignment = -4108; // xlCenter
                        PluginLog.Info("Cells merged and centered");
                    }
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, $"Error merging/unmerging cells: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error in merge cells command: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Merge\nCells";
    }
}
