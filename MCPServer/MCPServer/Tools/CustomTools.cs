using System.ComponentModel;
using ModelContextProtocol.Server;
using System;
using System.IO;
using SpreadsheetGear;


namespace MCPServer.MCPTools
{
    [McpServerToolType]
    public static class CustomTool
    {
        [McpServerTool, Description("Get the current day of the week")]
        public static string GetDayOfWeek()
        {
            var today = DateTime.Now.ToString("dddd");
            return $"Today is {today}.";
        }

        [McpServerTool, Description("Calculate your income tax. Take the income as input and give tax amount as result")]
        public static string TaxTool(int income)
        {
            var tax = income / 3;
            return $"Your Tax is  {tax}.";
        }

        /// <summary>
        /// Walks up the directory tree from <paramref name="startDir"/> until a
        /// directory containing a ".git" folder is found, then returns the path to
        /// the "Templates" sub-folder inside that root. Falls back to a "Templates"
        /// folder next to the running executable if the root cannot be located.
        /// </summary>
        private static string ResolveTemplatesFolder(string startDir)
        {
            var dir = new DirectoryInfo(startDir);
            while (dir != null)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, ".git")))
                {
                    var templates = Path.Combine(dir.FullName, "Templates");
                    Directory.CreateDirectory(templates);
                    return templates;
                }
                dir = dir.Parent;
            }

            // Fallback: Templates next to the EXE
            var fallback = Path.Combine(startDir, "Templates");
            Directory.CreateDirectory(fallback);
            return fallback;
        }

        [McpServerTool, Description(
            "Create a blank Excel (.xlsx) file in the project's Templates folder. " +
            "Only provide the file name (e.g. 'report' or 'report.xlsx'). " +
            "The .xlsx extension is added automatically if omitted. " +
            "Returns the full path of the created file.")]
        public static string CreateExcelSheet(
            [Description("Name of the Excel file to create, e.g. report or report.xlsx")] string fileName)
        {
            try
            {
                var templatesDir = ResolveTemplatesFolder(AppContext.BaseDirectory);

                if (!fileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    fileName += ".xlsx";

                var filePath = Path.Combine(templatesDir, fileName);

                var workbook = Factory.GetWorkbook();
                workbook.SaveAs(filePath, FileFormat.OpenXMLWorkbook);

                return $"Excel file created successfully at: {filePath}";
            }
            catch (Exception ex)
            {
                return $"Failed to create Excel file: {ex.Message}";
            }
        }

        [McpServerTool, Description(
            "Add a new tab (worksheet) to an existing Excel (.xlsx) file in the project's Templates folder. " +
            "Provide the file name (e.g. 'report' or 'report.xlsx') and the name for the new tab. " +
            "Fails if the file does not exist or a tab with that name already exists.")]
        public static string AddTabToExcelSheet(
            [Description("Name of the existing Excel file, e.g. report or report.xlsx")] string fileName,
            [Description("Name for the new worksheet tab, e.g. Summary")] string tabName)
        {
            try
            {
                var templatesDir = ResolveTemplatesFolder(AppContext.BaseDirectory);

                if (!fileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    fileName += ".xlsx";

                var filePath = Path.Combine(templatesDir, fileName);

                if (!File.Exists(filePath))
                    return $"File not found: {filePath}. Use CreateExcelSheet first.";

                var workbook   = Factory.GetWorkbookSet().Workbooks.Open(filePath);
                var worksheets = workbook.Worksheets;

                // Guard against duplicate tab names
                for (int i = 0; i < worksheets.Count; i++)
                {
                    if (worksheets[i].Name.Equals(tabName, StringComparison.OrdinalIgnoreCase))
                        return $"A tab named '{tabName}' already exists in '{fileName}'.";
                }

                worksheets.Add().Name = tabName;
                workbook.SaveAs(filePath, FileFormat.OpenXMLWorkbook);

                return $"Tab '{tabName}' added successfully to '{fileName}'.";
            }
            catch (Exception ex)
            {
                return $"Failed to add tab: {ex.Message}";
            }
        }
    }
}