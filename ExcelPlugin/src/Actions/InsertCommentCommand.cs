namespace Loupedeck.ExcelPlugin
{
    using System;

    // Adds or removes a comment from the selected cell
    public class InsertCommentCommand : PluginDynamicCommand
    {
        public InsertCommentCommand()
            : base(displayName: "Add Comment", description: "Adds or removes a comment from the selected cell", groupName: "Review")
        {
        }

        protected override void RunCommand(String actionParameter)
        {
            try
            {
                var excelApp = ExcelHelper.GetExcelApplication();
                if (excelApp == null)
                {
                    PluginLog.Error("Could not get Excel application");
                    return;
                }

                dynamic activeCell = excelApp.ActiveCell;
                if (activeCell == null)
                {
                    PluginLog.Error("Could not get active cell");
                    return;
                }

                try
                {
                    // Check if cell already has a comment
                    dynamic comment = activeCell.Comment;
                    
                    if (comment != null)
                    {
                        // Delete existing comment
                        activeCell.ClearComments();
                        PluginLog.Info("Comment removed from cell");
                    }
                    else
                    {
                        // Add new comment with placeholder text
                        activeCell.AddComment("Enter your comment here");
                        PluginLog.Info("Comment added to cell");
                        
                        // Try to edit the comment immediately
                        try
                        {
                            activeCell.Comment.Visible = true;
                        }
                        catch
                        {
                            // Ignore if we can't make it visible
                        }
                    }
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, $"Error managing comment: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Error in comment command: {ex.Message}");
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) =>
            "Add\nComment";
    }
}
