using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Helpers
{
    public static class ExcelExporter
    {
        static ExcelExporter()
        {
 
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public static async Task<MemoryStream> ExportToExcelAsync<T>(IEnumerable<T> data, string sheetName = "Sheet1")
        {
            var stream = new MemoryStream();

            using (var package = new ExcelPackage(stream))
            {
                var ws = package.Workbook.Worksheets.Add(sheetName);
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                // Headers
                for (int i = 0; i < properties.Length; i++)
                {
                    ws.Cells[1, i + 1].Value = properties[i].Name;
                }

                // Data rows
                int row = 2;
                foreach (var item in data)
                {
                    for (int col = 0; col < properties.Length; col++)
                    {
                        var value = properties[col].GetValue(item);
                        ws.Cells[row, col + 1].Value = value;
                    }
                    row++;
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                await package.SaveAsync();
            }

            stream.Position = 0;
            return stream;
        }
    }
}
