using ClosedXML.Excel;
using MesClasses.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PdfDocument = QuestPDF.Fluent.Document;

namespace EmployeeWebbApi.Services
{
    public interface IExportService
    {
        byte[] GenerateEmployeeListPdf(List<Employee> employees);
        byte[] GenerateEmployeeListExcel(List<Employee> employees);
        byte[] GenerateEmployeeDetailPdf(Employee employee);
    }

    public class ExportService : IExportService
    {
        public byte[] GenerateEmployeeListPdf(List<Employee> employees)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = PdfDocument.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);

                    page.Header().Element(ComposeHeader);

                    page.Content().Element(content =>
                    {
                        content.Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40);  // ID
                                columns.RelativeColumn(2);    // Name
                                columns.RelativeColumn(2);    // Email
                                columns.RelativeColumn(1.5f); // Department
                                columns.RelativeColumn(1.5f); // Position
                                columns.RelativeColumn(1);    // Status
                                columns.RelativeColumn(1.5f); // Hire Date
                            });

                            // Header
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("ID").Bold();
                                header.Cell().Element(CellStyle).Text("Full Name").Bold();
                                header.Cell().Element(CellStyle).Text("Email").Bold();
                                header.Cell().Element(CellStyle).Text("Department").Bold();
                                header.Cell().Element(CellStyle).Text("Job Title").Bold();
                                header.Cell().Element(CellStyle).Text("Status").Bold();
                                header.Cell().Element(CellStyle).Text("Hire Date").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container
                                        .Background(Colors.Blue.Lighten3)
                                        .Padding(5)
                                        .AlignMiddle()
                                        .AlignCenter();
                                }
                            });

                            // Rows
                            foreach (var employee in employees)
                            {
                                table.Cell().Element(CellStyle).Text(employee.EmployeeId.ToString());
                                table.Cell().Element(CellStyle).Text($"{employee.FirstName} {employee.LastName}");
                                table.Cell().Element(CellStyle).Text(employee.Email ?? "-");
                                table.Cell().Element(CellStyle).Text(employee.Department?.DepartmentName ?? "-");
                                table.Cell().Element(CellStyle).Text(employee.JobTitle ?? "-");
                                table.Cell().Element(CellStyle).Text(employee.Status ?? "Active");
                                table.Cell().Element(CellStyle).Text(employee.HireDate.ToString("dd/MM/yyyy"));

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container
                                        .Border(0.5f)
                                        .BorderColor(Colors.Grey.Lighten2)
                                        .Padding(5)
                                        .AlignMiddle();
                                }
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                        text.Span($" - Generated on {DateTime.Now:dd/MM/yyyy HH:mm}");
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateEmployeeDetailPdf(Employee employee)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = PdfDocument.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);

                    page.Header().Element(ComposeHeader);

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        // Employee Title
                        column.Item().Text($"{employee.FirstName} {employee.LastName}")
                            .FontSize(24)
                            .Bold()
                            .FontColor(Colors.Blue.Darken2);

                        column.Item().Text($"{employee.JobTitle ?? "N/A"}")
                            .FontSize(14)
                            .FontColor(Colors.Grey.Darken1);

                        column.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        // Personal Information Section
                        column.Item().PaddingTop(15).Text("Personal Information").FontSize(16).Bold();
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                            });

                            AddDetailRow(table, "Email:", employee.Email ?? "N/A");
                            AddDetailRow(table, "Phone:", employee.PhoneNumber ?? "N/A");
                            AddDetailRow(table, "Birth Date:", employee.BirthDate?.ToString("dd/MM/yyyy") ?? "N/A");
                            AddDetailRow(table, "Nationality:", employee.Nationality ?? "N/A");
                            AddDetailRow(table, "Marital Status:", employee.MaritalStatus ?? "N/A");
                        });

                        // Employment Information
                        column.Item().PaddingTop(15).Text("Employment Information").FontSize(16).Bold();
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                            });

                            AddDetailRow(table, "Department:", employee.Department?.DepartmentName ?? "N/A");
                            AddDetailRow(table, "Position:", employee.Position?.Title ?? "N/A");
                            AddDetailRow(table, "Status:", employee.Status ?? "Active");
                            AddDetailRow(table, "Employment Type:", employee.EmploymentType ?? "N/A");
                            AddDetailRow(table, "Hire Date:", employee.HireDate.ToString("dd/MM/yyyy"));
                            AddDetailRow(table, "Years of Service:", employee.YearsOfService.ToString());
                            if (employee.Salary.HasValue)
                                AddDetailRow(table, "Salary:", $"${employee.Salary:N2}");
                        });

                        // Education & Skills
                        if (!string.IsNullOrEmpty(employee.HighestDegree) || !string.IsNullOrEmpty(employee.Skills))
                        {
                            column.Item().PaddingTop(15).Text("Education & Skills").FontSize(16).Bold();
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                });

                                if (!string.IsNullOrEmpty(employee.HighestDegree))
                                    AddDetailRow(table, "Highest Degree:", employee.HighestDegree);
                                if (!string.IsNullOrEmpty(employee.University))
                                    AddDetailRow(table, "University:", employee.University);
                                if (!string.IsNullOrEmpty(employee.Skills))
                                    AddDetailRow(table, "Skills:", employee.Skills);
                                if (!string.IsNullOrEmpty(employee.Certifications))
                                    AddDetailRow(table, "Certifications:", employee.Certifications);
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text($"Generated on {DateTime.Now:dd/MM/yyyy HH:mm}");
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateEmployeeListExcel(List<Employee> employees)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Employees");

            // Headers
            var headers = new[]
            {
                "ID", "First Name", "Last Name", "Email", "Phone", "Department",
                "Position", "Job Title", "Status", "Employment Type", "Hire Date",
                "Birth Date", "Age", "Years of Service", "Salary", "Manager",
                "Nationality", "Marital Status", "Education", "Skills"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightBlue;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            // Data
            for (int i = 0; i < employees.Count; i++)
            {
                var employee = employees[i];
                int row = i + 2;

                worksheet.Cell(row, 1).Value = employee.EmployeeId;
                worksheet.Cell(row, 2).Value = employee.FirstName;
                worksheet.Cell(row, 3).Value = employee.LastName;
                worksheet.Cell(row, 4).Value = employee.Email ?? "";
                worksheet.Cell(row, 5).Value = employee.PhoneNumber ?? "";
                worksheet.Cell(row, 6).Value = employee.Department?.DepartmentName ?? "";
                worksheet.Cell(row, 7).Value = employee.Position?.Title ?? "";
                worksheet.Cell(row, 8).Value = employee.JobTitle ?? "";
                worksheet.Cell(row, 9).Value = employee.Status ?? "Active";
                worksheet.Cell(row, 10).Value = employee.EmploymentType ?? "";
                worksheet.Cell(row, 11).Value = employee.HireDate.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 12).Value = employee.BirthDate?.ToString("dd/MM/yyyy") ?? "";
                worksheet.Cell(row, 13).Value = employee.Age?.ToString() ?? "";
                worksheet.Cell(row, 14).Value = employee.YearsOfService;
                worksheet.Cell(row, 15).Value = employee.Salary?.ToString("C") ?? "";
                worksheet.Cell(row, 16).Value = employee.Manager != null && employee.Manager.FirstName != null && employee.Manager.LastName != null ? $"{employee.Manager.FirstName} {employee.Manager.LastName}" : "";
                worksheet.Cell(row, 17).Value = employee.Nationality ?? "";
                worksheet.Cell(row, 18).Value = employee.MaritalStatus ?? "";
                worksheet.Cell(row, 19).Value = employee.HighestDegree ?? "";
                worksheet.Cell(row, 20).Value = employee.Skills ?? "";
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            // Add filters
            worksheet.RangeUsed().SetAutoFilter();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("HR Management System")
                        .FontSize(20)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    column.Item().Text("Employee Directory Report")
                        .FontSize(12)
                        .FontColor(Colors.Grey.Darken1);
                });

                row.ConstantItem(100).Height(50).Placeholder();
            });
        }

        private static void AddDetailRow(TableDescriptor table, string label, string value)
        {
            table.Cell().Element(LabelStyle).Text(label);
            table.Cell().Element(ValueStyle).Text(value);

            static IContainer LabelStyle(IContainer container)
            {
                return container.Padding(5).AlignMiddle().Background(Colors.Grey.Lighten3);
            }

            static IContainer ValueStyle(IContainer container)
            {
                return container.Padding(5).AlignMiddle();
            }
        }
    }
}
