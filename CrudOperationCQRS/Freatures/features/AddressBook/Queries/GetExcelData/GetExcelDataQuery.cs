using CoreApplication.Enums;
using CoreApplication.Interface.AddressBook;
using CoreApplication.wrapers;
using MediatR;
using OfficeOpenXml; // EPPlus
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;


namespace CoreApplication.features.AddressBook.Queries.GetExcelData
{
    public class GetExcelDataQuery : IRequest<Response<object>>
    {
        public string? UserId { get; set; }
    }

    public class GetExcelDataQueryHandler : IRequestHandler<GetExcelDataQuery, Response<object>>
    {
        private readonly IQueryAddressBookRepoAsync _repo;

        public GetExcelDataQueryHandler(IQueryAddressBookRepoAsync repo)
        {
            _repo = repo;
        }

        public async Task<Response<object>> Handle(GetExcelDataQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repo.GetAllAddressBooksAsync(request.UserId);
                if (data == null || !data.Any())
                {
                    return new Response<object>
                    {
                        Succeeded = false,
                        Message = "No data found to export.",
                        StatusCode = HttpStatuses.Status400BadRequest
                    };
                }

                var stream = ExcelHelper.ExportToExcel(data, "AddressBook");
                string base64File = Convert.ToBase64String(stream.ToArray());
                string fileName = $"AddressBook_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                return new Response<object>
                {
                    Succeeded = true,
                    Message = "Excel exported successfully",
                    StatusCode = HttpStatuses.Status200OK,
                    Data = new
                    {
                        FileName = fileName,
                        FileBase64 = base64File,
                        ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    }
                };
            }
            catch (Exception ex)
            {
                return new Response<object>
                {
                    Succeeded = false,
                    Message = "An error occurred while exporting Excel.",
                    Errors = new List<string> { ex.Message },
                    StatusCode = HttpStatuses.Status500InternalServerError
                };
            }
        }
    }

    public static class ExcelHelper
    {
        static ExcelHelper()
        {
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public static MemoryStream ExportToExcel<T>(IEnumerable<T> data, string sheetName = "Sheet1")
        {
            var stream = new MemoryStream();

            using (var package = new ExcelPackage(stream))
            {
                var ws = package.Workbook.Worksheets.Add(sheetName);
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                int totalColumns = properties.Length;
                int totalRows = data.Count() + 1; // +1 للرؤوس

                // Header
                for (int i = 0; i < totalColumns; i++)
                {
                    ws.Cells[1, i + 1].Value = properties[i].Name;
                }

                // Data
                int row = 2;
                foreach (var item in data)
                {
                    for (int col = 0; col < totalColumns; col++)
                    {
                        var value = properties[col].GetValue(item);
                        ws.Cells[row, col + 1].Value = value;
                    }
                    row++;
                }

                // ✅ AutoFit بدون استخدام Dimension
                ws.Cells[1, 1, totalRows, totalColumns].AutoFitColumns();

                package.Save();
            }

            stream.Position = 0;
            return stream;
        }


    }
}
