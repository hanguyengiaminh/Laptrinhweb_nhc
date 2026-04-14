using System.Globalization;
using System.IO;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HaNguyenGiaMinh_4890_13.Data;
using HaNguyenGiaMinh_4890_13.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HaNguyenGiaMinh_4890_13.Services;

public sealed class HrDocumentExportService : IHrDocumentExportService
{
    private readonly ApplicationDbContext _context;

    public HrDocumentExportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<HrDocumentDashboardViewModel> BuildViewModelAsync(string? currentUserName, CancellationToken cancellationToken = default)
    {
        var profiles = await GetProfilesAsync(cancellationToken);
        var contracts = await GetContractsAsync(cancellationToken);
        var payroll = await GetPayrollAsync(cancellationToken);

        return new HrDocumentDashboardViewModel
        {
            CurrentUserName = currentUserName ?? string.Empty,
            EmployeeProfiles = profiles,
            EmploymentContracts = contracts,
            PayrollRecords = payroll
        };
    }

    public async Task<byte[]> CreateExcelAsync(FileExportSection section, CancellationToken cancellationToken = default)
    {
        var profiles = await GetProfilesAsync(cancellationToken);
        var contracts = await GetContractsAsync(cancellationToken);
        var payroll = await GetPayrollAsync(cancellationToken);

        using var workbook = new XLWorkbook();
        if (section is FileExportSection.Summary or FileExportSection.Profiles)
        {
            BuildProfilesSheet(workbook.Worksheets.Add("Hồ sơ"), profiles);
        }

        if (section is FileExportSection.Summary or FileExportSection.Contracts)
        {
            BuildContractsSheet(workbook.Worksheets.Add("Hợp đồng"), contracts);
        }

        if (section is FileExportSection.Summary or FileExportSection.Payroll)
        {
            BuildPayrollSheet(workbook.Worksheets.Add("Bảng lương"), payroll);
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> CreateWordAsync(FileExportSection section, CancellationToken cancellationToken = default)
    {
        var profiles = await GetProfilesAsync(cancellationToken);
        var contracts = await GetContractsAsync(cancellationToken);
        var payroll = await GetPayrollAsync(cancellationToken);

        using var stream = new MemoryStream();
        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document, true))
        {
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(new Body());
            var body = mainPart.Document.Body!;

            body.Append(
                CreateParagraph(GetSectionTitle(section), true, "32", JustificationValues.Center),
                CreateParagraph($"Ngày tạo: {DateTime.Now:dd/MM/yyyy HH:mm}", false, "22"),
                CreateParagraph("Dữ liệu được tạo tự động từ SQL Server để minh họa thao tác xuất tệp DOCX trong ASP.NET Core MVC.", false, "22"),
                CreateSpacerParagraph());

            if (section is FileExportSection.Summary or FileExportSection.Profiles)
            {
                body.Append(CreateParagraph("Bảng hồ sơ nhân sự", true, "26"));
                body.Append(BuildProfileWordTable(profiles));
                body.Append(CreateSpacerParagraph());
            }

            if (section is FileExportSection.Summary or FileExportSection.Contracts)
            {
                body.Append(CreateParagraph("Bảng hợp đồng lao động", true, "26"));
                body.Append(BuildContractWordTable(contracts));
                body.Append(CreateSpacerParagraph());
            }

            if (section is FileExportSection.Summary or FileExportSection.Payroll)
            {
                body.Append(CreateParagraph("Bảng lương", true, "26"));
                body.Append(BuildPayrollWordTable(payroll));
            }

            mainPart.Document.Save();
        }

        return stream.ToArray();
    }

    public async Task<byte[]> CreatePdfAsync(FileExportSection section, CancellationToken cancellationToken = default)
    {
        var profiles = await GetProfilesAsync(cancellationToken);
        var contracts = await GetContractsAsync(cancellationToken);
        var payroll = await GetPayrollAsync(cancellationToken);
        using var stream = new MemoryStream();

        QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(style => style.FontFamily("Arial").FontSize(10));

                page.Header().Column(column =>
                {
                    column.Spacing(4);
                    column.Item().Text(GetSectionTitle(section)).FontSize(18).Bold().FontColor("#0f172a");
                    column.Item().Text($"Ngày tạo: {DateTime.Now:dd/MM/yyyy HH:mm}").FontColor("#475569");
                });

                page.Content().Column(column =>
                {
                    column.Spacing(14);

                    if (section is FileExportSection.Summary or FileExportSection.Profiles)
                    {
                        column.Item().Text("Hồ sơ nhân sự").FontSize(13).Bold();
                        column.Item().Table(table => BuildProfilePdfTable(table, profiles));
                    }

                    if (section is FileExportSection.Summary or FileExportSection.Contracts)
                    {
                        column.Item().Text("Hợp đồng lao động").FontSize(13).Bold();
                        column.Item().Table(table => BuildContractPdfTable(table, contracts));
                    }

                    if (section is FileExportSection.Summary or FileExportSection.Payroll)
                    {
                        column.Item().Text("Bảng lương").FontSize(13).Bold();
                        column.Item().Table(table => BuildPayrollPdfTable(table, payroll));
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("ASP.NET Core MVC | Trang ");
                    text.CurrentPageNumber();
                });
            });
        }).GeneratePdf(stream);

        return stream.ToArray();
    }

    private Task<List<EmployeeProfileItemViewModel>> GetProfilesAsync(CancellationToken cancellationToken)
        => _context.EmployeeProfiles.AsNoTracking().OrderBy(item => item.EmployeeCode).Select(item => new EmployeeProfileItemViewModel
        {
            EmployeeCode = item.EmployeeCode,
            FullName = item.FullName,
            Department = item.Department,
            Position = item.Position,
            PhoneNumber = item.PhoneNumber,
            Email = item.Email,
            BirthDate = item.BirthDate,
            Address = item.Address,
            BaseSalary = item.BaseSalary,
            Status = item.Status
        }).ToListAsync(cancellationToken);

    private Task<List<EmploymentContractItemViewModel>> GetContractsAsync(CancellationToken cancellationToken)
        => _context.EmploymentContracts.AsNoTracking().OrderBy(item => item.ContractCode).Select(item => new EmploymentContractItemViewModel
        {
            ContractCode = item.ContractCode,
            EmployeeCode = item.EmployeeCode,
            EmployeeName = item.EmployeeName,
            ContractType = item.ContractType,
            EffectiveDate = item.EffectiveDate,
            ExpirationDate = item.ExpirationDate,
            Salary = item.Salary,
            Allowance = item.Allowance,
            Status = item.Status,
            Notes = item.Notes
        }).ToListAsync(cancellationToken);

    private Task<List<PayrollRecordItemViewModel>> GetPayrollAsync(CancellationToken cancellationToken)
        => _context.PayrollRecords.AsNoTracking().OrderByDescending(item => item.GeneratedAt).ThenBy(item => item.EmployeeCode).Select(item => new PayrollRecordItemViewModel
        {
            PayrollPeriod = item.PayrollPeriod,
            EmployeeCode = item.EmployeeCode,
            EmployeeName = item.EmployeeName,
            WorkingDays = item.WorkingDays,
            OvertimeHours = item.OvertimeHours,
            Bonus = item.Bonus,
            Deduction = item.Deduction,
            NetAmount = item.NetAmount,
            Status = item.Status,
            GeneratedAt = item.GeneratedAt
        }).ToListAsync(cancellationToken);

    private static string GetSectionTitle(FileExportSection section)
        => section switch
        {
            FileExportSection.Profiles => "BÁO CÁO HỒ SƠ NHÂN SỰ",
            FileExportSection.Contracts => "BÁO CÁO HỢP ĐỒNG LAO ĐỘNG",
            FileExportSection.Payroll => "BÁO CÁO BẢNG LƯƠNG",
            _ => "BÁO CÁO TỔNG HỢP HỒ SƠ - HỢP ĐỒNG - BẢNG LƯƠNG"
        };

    private static void BuildProfilesSheet(IXLWorksheet sheet, IReadOnlyList<EmployeeProfileItemViewModel> items)
    {
        sheet.Cell("A1").Value = "BẢNG HỒ SƠ NHÂN SỰ";
        sheet.Range("A1:I1").Merge();
        sheet.Cell("A1").Style.Font.Bold = true;
        sheet.Cell("A1").Style.Font.FontSize = 16;
        sheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        WriteHeaders(sheet, 3, ["Mã NV", "Họ và tên", "Phòng ban", "Chức vụ", "SĐT", "Email", "Ngày sinh", "Địa chỉ", "Lương cơ bản"]);

        var row = 4;
        foreach (var item in items)
        {
            sheet.Cell(row, 1).Value = item.EmployeeCode;
            sheet.Cell(row, 2).Value = item.FullName;
            sheet.Cell(row, 3).Value = item.Department;
            sheet.Cell(row, 4).Value = item.Position;
            sheet.Cell(row, 5).Value = item.PhoneNumber;
            sheet.Cell(row, 6).Value = item.Email;
            sheet.Cell(row, 7).Value = item.BirthDate;
            sheet.Cell(row, 8).Value = item.Address;
            sheet.Cell(row, 9).Value = item.BaseSalary;
            row++;
        }

        sheet.Column(7).Style.DateFormat.Format = "dd/MM/yyyy";
        sheet.Column(9).Style.NumberFormat.Format = "#,##0";
        sheet.Columns().AdjustToContents();
    }

    private static void BuildContractsSheet(IXLWorksheet sheet, IReadOnlyList<EmploymentContractItemViewModel> items)
    {
        sheet.Cell("A1").Value = "BẢNG HỢP ĐỒNG LAO ĐỘNG";
        sheet.Range("A1:I1").Merge();
        sheet.Cell("A1").Style.Font.Bold = true;
        sheet.Cell("A1").Style.Font.FontSize = 16;
        sheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        WriteHeaders(sheet, 3, ["Mã HĐ", "Mã NV", "Nhân viên", "Loại HĐ", "Hiệu lực", "Hết hạn", "Lương", "Phụ cấp", "Trạng thái"]);

        var row = 4;
        foreach (var item in items)
        {
            sheet.Cell(row, 1).Value = item.ContractCode;
            sheet.Cell(row, 2).Value = item.EmployeeCode;
            sheet.Cell(row, 3).Value = item.EmployeeName;
            sheet.Cell(row, 4).Value = item.ContractType;
            sheet.Cell(row, 5).Value = item.EffectiveDate;
            sheet.Cell(row, 6).Value = item.ExpirationDate;
            sheet.Cell(row, 7).Value = item.Salary;
            sheet.Cell(row, 8).Value = item.Allowance;
            sheet.Cell(row, 9).Value = item.Status;
            row++;
        }

        sheet.Columns(5, 6).Style.DateFormat.Format = "dd/MM/yyyy";
        sheet.Columns(7, 8).Style.NumberFormat.Format = "#,##0";
        sheet.Columns().AdjustToContents();
    }

    private static void BuildPayrollSheet(IXLWorksheet sheet, IReadOnlyList<PayrollRecordItemViewModel> items)
    {
        sheet.Cell("A1").Value = "BẢNG LƯƠNG";
        sheet.Range("A1:I1").Merge();
        sheet.Cell("A1").Style.Font.Bold = true;
        sheet.Cell("A1").Style.Font.FontSize = 16;
        sheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        WriteHeaders(sheet, 3, ["Kỳ lương", "Mã NV", "Nhân viên", "Ngày công", "Tăng ca", "Thưởng", "Khấu trừ", "Thực lĩnh", "Trạng thái"]);

        var row = 4;
        foreach (var item in items)
        {
            sheet.Cell(row, 1).Value = item.PayrollPeriod;
            sheet.Cell(row, 2).Value = item.EmployeeCode;
            sheet.Cell(row, 3).Value = item.EmployeeName;
            sheet.Cell(row, 4).Value = item.WorkingDays;
            sheet.Cell(row, 5).Value = item.OvertimeHours;
            sheet.Cell(row, 6).Value = item.Bonus;
            sheet.Cell(row, 7).Value = item.Deduction;
            sheet.Cell(row, 8).Value = item.NetAmount;
            sheet.Cell(row, 9).Value = item.Status;
            row++;
        }

        sheet.Columns(4, 5).Style.NumberFormat.Format = "0.##";
        sheet.Columns(6, 8).Style.NumberFormat.Format = "#,##0";
        sheet.Columns().AdjustToContents();
    }

    private static void WriteHeaders(IXLWorksheet sheet, int row, IReadOnlyList<string> headers)
    {
        for (var i = 0; i < headers.Count; i++)
        {
            var cell = sheet.Cell(row, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#dbeafe");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }
    }

    private static Table BuildProfileWordTable(IEnumerable<EmployeeProfileItemViewModel> items)
        => BuildWordTable(["Mã NV", "Họ và tên", "Phòng ban", "Chức vụ", "Lương"], items.Select(item => new[]
        {
            item.EmployeeCode,
            item.FullName,
            item.Department,
            item.Position,
            FormatCurrency(item.BaseSalary)
        }));

    private static Table BuildContractWordTable(IEnumerable<EmploymentContractItemViewModel> items)
        => BuildWordTable(["Mã HĐ", "Nhân viên", "Loại HĐ", "Hiệu lực", "Hết hạn", "Trạng thái"], items.Select(item => new[]
        {
            item.ContractCode,
            item.EmployeeName,
            item.ContractType,
            item.EffectiveDate.ToString("dd/MM/yyyy"),
            item.ExpirationDate.ToString("dd/MM/yyyy"),
            item.Status
        }));

    private static Table BuildPayrollWordTable(IEnumerable<PayrollRecordItemViewModel> items)
        => BuildWordTable(["Kỳ lương", "Nhân viên", "Ngày công", "Tăng ca", "Thưởng", "Thực lĩnh"], items.Select(item => new[]
        {
            item.PayrollPeriod,
            item.EmployeeName,
            item.WorkingDays.ToString(CultureInfo.InvariantCulture),
            item.OvertimeHours.ToString(CultureInfo.InvariantCulture),
            FormatCurrency(item.Bonus),
            FormatCurrency(item.NetAmount)
        }));

    private static Table BuildWordTable(IReadOnlyList<string> headers, IEnumerable<string[]> rows)
    {
        var table = new Table();
        table.AppendChild(new TableProperties(
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 8 },
                new BottomBorder { Val = BorderValues.Single, Size = 8 },
                new LeftBorder { Val = BorderValues.Single, Size = 8 },
                new RightBorder { Val = BorderValues.Single, Size = 8 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 8 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 8 })));

        table.Append(new TableRow(headers.Select(item => CreateWordCell(item, true)).ToArray()));
        foreach (var row in rows)
        {
            table.Append(new TableRow(row.Select(item => CreateWordCell(item)).ToArray()));
        }

        return table;
    }

    private static Paragraph CreateParagraph(string text, bool bold, string fontSize, JustificationValues? alignment = null)
    {
        var runProperties = new RunProperties(new FontSize { Val = fontSize });
        if (bold)
        {
            runProperties.Append(new Bold());
        }

        return new Paragraph(
            new ParagraphProperties(new Justification { Val = alignment ?? JustificationValues.Left }, new SpacingBetweenLines { After = "120" }),
            new Run(runProperties, new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
    }

    private static Paragraph CreateSpacerParagraph()
        => new(new ParagraphProperties(new SpacingBetweenLines { After = "120" }));

    private static TableCell CreateWordCell(string text, bool header = false)
    {
        var runProperties = new RunProperties(new FontSize { Val = "20" });
        if (header)
        {
            runProperties.Append(new Bold());
        }

        return new TableCell(
            new TableCellProperties(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }),
            new Paragraph(new Run(runProperties, new Text(text) { Space = SpaceProcessingModeValues.Preserve })));
    }

    private static void BuildProfilePdfTable(TableDescriptor table, IReadOnlyList<EmployeeProfileItemViewModel> items)
    {
        table.ColumnsDefinition(columns =>
        {
            columns.RelativeColumn(2);
            columns.RelativeColumn(3);
            columns.RelativeColumn(2);
            columns.RelativeColumn(2);
            columns.RelativeColumn(2);
        });

        table.Header(header =>
        {
            header.Cell().Element(HeaderCellStyle).Text("Mã NV").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Họ và tên").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Phòng ban").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Chức vụ").Bold();
            header.Cell().Element(HeaderCellStyle).AlignRight().Text("Lương cơ bản").Bold();
        });

        foreach (var item in items)
        {
            table.Cell().Element(DataCellStyle).Text(item.EmployeeCode);
            table.Cell().Element(DataCellStyle).Text(item.FullName);
            table.Cell().Element(DataCellStyle).Text(item.Department);
            table.Cell().Element(DataCellStyle).Text(item.Position);
            table.Cell().Element(DataCellStyle).AlignRight().Text(FormatCurrency(item.BaseSalary));
        }
    }

    private static void BuildContractPdfTable(TableDescriptor table, IReadOnlyList<EmploymentContractItemViewModel> items)
    {
        table.ColumnsDefinition(columns =>
        {
            columns.RelativeColumn(2);
            columns.RelativeColumn(3);
            columns.RelativeColumn(2);
            columns.RelativeColumn(2);
            columns.RelativeColumn(2);
            columns.RelativeColumn(2);
        });

        table.Header(header =>
        {
            header.Cell().Element(HeaderCellStyle).Text("Mã HĐ").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Nhân viên").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Loại HĐ").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Hiệu lực").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Hết hạn").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Trạng thái").Bold();
        });

        foreach (var item in items)
        {
            table.Cell().Element(DataCellStyle).Text(item.ContractCode);
            table.Cell().Element(DataCellStyle).Text(item.EmployeeName);
            table.Cell().Element(DataCellStyle).Text(item.ContractType);
            table.Cell().Element(DataCellStyle).Text(item.EffectiveDate.ToString("dd/MM/yyyy"));
            table.Cell().Element(DataCellStyle).Text(item.ExpirationDate.ToString("dd/MM/yyyy"));
            table.Cell().Element(DataCellStyle).Text(item.Status);
        }
    }

    private static void BuildPayrollPdfTable(TableDescriptor table, IReadOnlyList<PayrollRecordItemViewModel> items)
    {
        table.ColumnsDefinition(columns =>
        {
            columns.RelativeColumn(2);
            columns.RelativeColumn(3);
            columns.RelativeColumn(2);
            columns.RelativeColumn(2);
            columns.RelativeColumn(2);
            columns.RelativeColumn(2);
        });

        table.Header(header =>
        {
            header.Cell().Element(HeaderCellStyle).Text("Kỳ lương").Bold();
            header.Cell().Element(HeaderCellStyle).Text("Nhân viên").Bold();
            header.Cell().Element(HeaderCellStyle).AlignCenter().Text("Ngày công").Bold();
            header.Cell().Element(HeaderCellStyle).AlignCenter().Text("Tăng ca").Bold();
            header.Cell().Element(HeaderCellStyle).AlignRight().Text("Thưởng").Bold();
            header.Cell().Element(HeaderCellStyle).AlignRight().Text("Thực lĩnh").Bold();
        });

        foreach (var item in items)
        {
            table.Cell().Element(DataCellStyle).Text(item.PayrollPeriod);
            table.Cell().Element(DataCellStyle).Text(item.EmployeeName);
            table.Cell().Element(DataCellStyle).AlignCenter().Text(item.WorkingDays.ToString(CultureInfo.InvariantCulture));
            table.Cell().Element(DataCellStyle).AlignCenter().Text(item.OvertimeHours.ToString(CultureInfo.InvariantCulture));
            table.Cell().Element(DataCellStyle).AlignRight().Text(FormatCurrency(item.Bonus));
            table.Cell().Element(DataCellStyle).AlignRight().Text(FormatCurrency(item.NetAmount));
        }
    }

    private static IContainer HeaderCellStyle(IContainer container)
        => container.Background("#dbeafe").BorderBottom(1).BorderColor("#93c5fd").PaddingVertical(6).PaddingHorizontal(6);

    private static IContainer DataCellStyle(IContainer container)
        => container.BorderBottom(1).BorderColor("#e2e8f0").PaddingVertical(5).PaddingHorizontal(6);

    private static string FormatCurrency(decimal value)
        => string.Format(CultureInfo.InvariantCulture, "{0:#,##0} VNĐ", value);
}

