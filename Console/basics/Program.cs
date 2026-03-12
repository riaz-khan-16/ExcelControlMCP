
using SpreadsheetGear;

class Program
{
    static void Main()
    {
        var workbook = Factory.GetWorkbook();
        var sheet = workbook.Worksheets[0];

        sheet.Cells["A1"].Value = "Hello Excel";
        sheet.Cells["B1"].Value = "Created with C#";

        workbook.SaveAs("test.xlsx", FileFormat.OpenXMLWorkbook);

        System.Console.WriteLine("Excel file created!");
    }
}