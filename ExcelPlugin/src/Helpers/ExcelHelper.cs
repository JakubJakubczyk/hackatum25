namespace Loupedeck.ExcelPlugin
{
    using System;
    using System.Runtime.InteropServices;

    // Helper class for Excel COM operations
    internal static class ExcelHelper
    {
        // Import GetActiveObject from oleaut32.dll for COM automation
        [DllImport("oleaut32.dll")]
        private static extern int GetActiveObject(ref Guid rclsid, IntPtr pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

        private static dynamic _cachedExcelApp = null;
        private static readonly Object _lockObject = new Object();

        // Gets the Excel Application object, creating it if necessary
        public static dynamic GetExcelApplication()
        {
            lock (_lockObject)
            {
                try
                {
                    Type excelType = Type.GetTypeFromProgID("Excel.Application");
                    if (excelType == null)
                    {
                        PluginLog.Error("Excel is not installed or not available");
                        _cachedExcelApp = null;
                        return null;
                    }

                    // If we have a cached instance, verify it's still valid
                    if (_cachedExcelApp != null)
                    {
                        try
                        {
                            // Test if the cached instance is still alive
                            var _ = _cachedExcelApp.Name;
                            PluginLog.Verbose("Using cached Excel instance");
                            return _cachedExcelApp;
                        }
                        catch
                        {
                            // The cached instance is no longer valid
                            PluginLog.Verbose("Cached Excel instance is invalid, clearing cache");
                            _cachedExcelApp = null;
                        }
                    }

                    // Try to connect to an existing Excel instance first
                    dynamic excelApp = null;
                    try
                    {
                        // Excel's CLSID: {00024500-0000-0000-C000-000000000046}
                        Guid excelClsid = new Guid("{00024500-0000-0000-C000-000000000046}");
                        object excelObj;
                        int hr = GetActiveObject(ref excelClsid, IntPtr.Zero, out excelObj);
                        
                        if (hr >= 0 && excelObj != null)
                        {
                            excelApp = excelObj;
                            PluginLog.Verbose("Connected to existing Excel instance");
                            
                            // CRITICAL: Force the instance to be visible
                            // GetActiveObject might return a hidden instance, so we ensure it's visible
                            try
                            {
                                if (!excelApp.Visible)
                                {
                                    PluginLog.Warning("Excel instance was hidden, making it visible");
                                    excelApp.Visible = true;
                                }
                            }
                            catch (Exception visEx)
                            {
                                PluginLog.Warning($"Could not set Excel visibility: {visEx.Message}");
                            }
                        }
                        else
                        {
                            throw new COMException("No active Excel instance found");
                        }
                    }
                    catch (Exception ex)
                    {
                        // No existing instance, create a new one
                        PluginLog.Verbose($"No existing Excel instance found ({ex.Message}), creating new one");
                        excelApp = Activator.CreateInstance(excelType);
                        
                        // Make sure Excel is visible
                        try
                        {
                            excelApp.Visible = true;
                        }
                        catch
                        {
                            // Ignore if we can't set visible
                        }
                    }

                    // Cache the instance
                    _cachedExcelApp = excelApp;
                    PluginLog.Verbose("Got Excel instance (cached or new)");
                    return excelApp;
                }
                catch (COMException ex)
                {
                    PluginLog.Error(ex, "COM error while getting Excel application");
                    _cachedExcelApp = null;
                    return null;
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, $"Error getting Excel application: {ex.Message}");
                    _cachedExcelApp = null;
                    return null;
                }
            }
        }

        // Gets the active workbook and worksheet
        public static (dynamic workbook, dynamic worksheet) GetActiveWorkbookAndSheet()
        {
            var excelApp = GetExcelApplication();
            if (excelApp == null) return (null, null);

            try
            {
                dynamic workbook = excelApp.ActiveWorkbook;
                if (workbook == null)
                {
                    // Create a new workbook if none is open
                    workbook = excelApp.Workbooks.Add();
                }

                dynamic worksheet = workbook.ActiveSheet;
                return (workbook, worksheet);
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error getting active workbook/sheet");
                return (null, null);
            }
        }

        // Gets the selected range or active cell
        public static dynamic GetSelection()
        {
            var excelApp = GetExcelApplication();
            if (excelApp == null) return null;

            try
            {
                return excelApp.Selection;
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error getting selection");
                return null;
            }
        }

        // Gets the active cell
        public static dynamic GetActiveCell()
        {
            var (_, worksheet) = GetActiveWorkbookAndSheet();
            if (worksheet == null) return null;

            try
            {
                return worksheet.ActiveCell;
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Error getting active cell");
                return null;
            }
        }
    }
}

