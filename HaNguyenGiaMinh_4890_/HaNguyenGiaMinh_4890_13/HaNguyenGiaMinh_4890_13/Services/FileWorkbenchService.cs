using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HaNguyenGiaMinh_4890_13.Data;
using HaNguyenGiaMinh_4890_13.Models;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PdfTextExtractor = iTextSharp.text.pdf.parser.PdfTextExtractor;
using SimpleTextExtractionStrategy = iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy;

namespace HaNguyenGiaMinh_4890_13.Services;

public sealed class FileWorkbenchService : IFileWorkbenchService
{
    private const long MaxUploadBytes = 10 * 1024 * 1024;
    private const int PdfPreviewCardCount = 6;

    private static readonly IReadOnlyDictionary<string, string> AllowedExtensions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        [".xlsx"] = "Excel",
        [".xls"] = "Excel",
        [".pdf"] = "PDF",
        [".docx"] = "Word"
    };

    private readonly ApplicationDbContext _context;
    private readonly FileExtensionContentTypeProvider _contentTypeProvider = new();

    public FileWorkbenchService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<FileManagerViewModel> BuildViewModelAsync(bool isAdmin, string? currentUserName, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        var products = await GetProductsAsync(cancellationToken);
        var uploadedFiles = await _context.UploadedDocuments
            .AsNoTracking()
            .OrderByDescending(document => document.UploadedAt)
            .Select(document => new ManagedFileItemViewModel
            {
                Id = document.Id,
                OriginalFileName = document.OriginalFileName,
                Extension = document.Extension,
                FileTypeLabel = GetFileTypeLabel(document.Extension),
                FileSizeText = FormatFileSize(document.FileSize),
                UploadedByDisplayName = string.IsNullOrWhiteSpace(document.UploadedByUserName) ? "Hệ thống" : document.UploadedByUserName!,
                UploadedAt = document.UploadedAt,
                IsPdf = document.Extension.ToLower() == ".pdf"
            })
            .ToListAsync(cancellationToken);

        var pdfPreviewCards = await BuildPdfPreviewCardsAsync(cancellationToken);

        return new FileManagerViewModel
        {
            UploadedFiles = uploadedFiles,
            DemoProducts = products,
            PdfPreviewCards = pdfPreviewCards,
            StorageDescription = "SQL Server - dữ liệu gốc của tệp được lưu trong bảng UploadedDocuments, sau đó hệ thống đọc trực tiếp từ SQL để xem PDF, tạo TXT, DOCX và ảnh minh họa SVG.",
            IsAdmin = isAdmin,
            IsAuthenticated = isAuthenticated,
            CurrentUserName = currentUserName ?? string.Empty
        };
    }

    public async Task<UploadDocumentResult> SaveUploadAsync(IFormFile? uploadFile, string? uploadedByUserId, string? uploadedByUserName, CancellationToken cancellationToken = default)
    {
        if (uploadFile is null || uploadFile.Length == 0)
        {
            return new UploadDocumentResult
            {
                Success = false,
                Message = "Vui lòng chọn một tệp trước khi tải lên."
            };
        }

        if (uploadFile.Length > MaxUploadBytes)
        {
            return new UploadDocumentResult
            {
                Success = false,
                Message = "Kích thước tệp vượt quá giới hạn 10 MB."
            };
        }

        var extension = Path.GetExtension(uploadFile.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.ContainsKey(extension))
        {
            return new UploadDocumentResult
            {
                Success = false,
                Message = "Chỉ chấp nhận tệp Excel (.xlsx, .xls), PDF (.pdf) và Word (.docx)."
            };
        }

        await using var memoryStream = new MemoryStream();
        await uploadFile.CopyToAsync(memoryStream, cancellationToken);

        var contentType = uploadFile.ContentType;
        if (string.IsNullOrWhiteSpace(contentType) || contentType == "application/octet-stream")
        {
            if (!_contentTypeProvider.TryGetContentType(uploadFile.FileName, out contentType))
            {
                contentType = "application/octet-stream";
            }
        }

        var entity = new UploadedDocument
        {
            OriginalFileName = Path.GetFileName(uploadFile.FileName),
            Extension = extension.ToLowerInvariant(),
            ContentType = contentType,
            FileSize = uploadFile.Length,
            Content = memoryStream.ToArray(),
            UploadedAt = DateTime.Now,
            UploadedByUserId = uploadedByUserId,
            UploadedByUserName = uploadedByUserName
        };

        _context.UploadedDocuments.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        var successMessage = entity.Extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase)
            ? $"Đã tải lên tệp {entity.OriginalFileName}. Bạn có thể xem trực tiếp PDF, tải tệp gốc, hoặc chuyển sang TXT, DOCX và SVG từ dữ liệu đang lưu trong SQL Server."
            : $"Đã tải lên tệp {entity.OriginalFileName} và lưu vào SQL Server thành công.";

        return new UploadDocumentResult
        {
            Success = true,
            Message = successMessage
        };
    }

    public async Task<StoredFileDownload?> GetStoredUploadAsync(int id, CancellationToken cancellationToken = default)
    {
        var document = await _context.UploadedDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (document is null)
        {
            return null;
        }

        var contentType = document.ContentType;
        if (string.IsNullOrWhiteSpace(contentType))
        {
            if (!_contentTypeProvider.TryGetContentType(document.OriginalFileName, out contentType))
            {
                contentType = "application/octet-stream";
            }
        }

        return new StoredFileDownload
        {
            FileContents = document.Content,
            DownloadName = document.OriginalFileName,
            ContentType = contentType
        };
    }

    public async Task<StoredFileDownload?> GetPdfAsTextAsync(int id, CancellationToken cancellationToken = default)
    {
        var document = await GetPdfDocumentAsync(id, cancellationToken);
        if (document is null)
        {
            return null;
        }

        var analysis = AnalyzePdf(document.Content, document.OriginalFileName);
        var builder = new StringBuilder();
        builder.AppendLine("TRÍCH XUẤT NỘI DUNG TỪ PDF");
        builder.AppendLine($"Tệp gốc: {document.OriginalFileName}");
        builder.AppendLine($"Số trang đọc được: {analysis.PageCount}");
        builder.AppendLine($"Ngày tải lên: {document.UploadedAt:dd/MM/yyyy HH:mm}");
        builder.AppendLine();
        builder.AppendLine("TÓM TẮT");
        builder.AppendLine(analysis.Summary);
        builder.AppendLine();
        builder.AppendLine("NỘI DUNG");
        builder.AppendLine(string.IsNullOrWhiteSpace(analysis.ExtractedText)
            ? "Không trích xuất được văn bản từ PDF này. Bạn vẫn có thể xem hoặc tải tệp gốc."
            : analysis.ExtractedText);

        return new StoredFileDownload
        {
            FileContents = Encoding.UTF8.GetBytes(builder.ToString()),
            DownloadName = $"{Path.GetFileNameWithoutExtension(document.OriginalFileName)}-trich-xuat.txt",
            ContentType = "text/plain; charset=utf-8"
        };
    }

    public async Task<StoredFileDownload?> GetPdfAsWordAsync(int id, CancellationToken cancellationToken = default)
    {
        var document = await GetPdfDocumentAsync(id, cancellationToken);
        if (document is null)
        {
            return null;
        }

        var analysis = AnalyzePdf(document.Content, document.OriginalFileName);
        using var stream = new MemoryStream();

        using (var wordDocument = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document, true))
        {
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(new Body());
            var body = mainPart.Document.Body!;

            body.Append(
                CreateParagraph("CHUYỂN ĐỔI NỘI DUNG TỪ PDF", true, "32", JustificationValues.Center),
                CreateParagraph($"Tệp gốc: {document.OriginalFileName}", false, "22"),
                CreateParagraph($"Số trang đọc được: {analysis.PageCount}", false, "22"),
                CreateParagraph($"Ngày tải lên: {document.UploadedAt:dd/MM/yyyy HH:mm}", false, "22"),
                CreateSpacerParagraph(),
                CreateParagraph("Tóm tắt", true, "26"),
                CreateParagraph(analysis.Summary, false, "22"),
                CreateSpacerParagraph(),
                CreateParagraph("Nội dung trích xuất", true, "26"));

            var extractedText = string.IsNullOrWhiteSpace(analysis.ExtractedText)
                ? "Không trích xuất được văn bản từ PDF này. Bạn vẫn có thể xem hoặc tải tệp gốc."
                : analysis.ExtractedText;

            AppendParagraphsFromText(body, extractedText, 22);
            mainPart.Document.Save();
        }

        return new StoredFileDownload
        {
            FileContents = stream.ToArray(),
            DownloadName = $"{Path.GetFileNameWithoutExtension(document.OriginalFileName)}-trich-xuat.docx",
            ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        };
    }

    public async Task<StoredFileDownload?> GetPdfIllustrationAsync(int id, CancellationToken cancellationToken = default)
    {
        var document = await GetPdfDocumentAsync(id, cancellationToken);
        if (document is null)
        {
            return null;
        }

        var analysis = AnalyzePdf(document.Content, document.OriginalFileName);
        return new StoredFileDownload
        {
            FileContents = Encoding.UTF8.GetBytes(analysis.IllustrationSvg),
            DownloadName = $"{Path.GetFileNameWithoutExtension(document.OriginalFileName)}-minh-hoa.svg",
            ContentType = "image/svg+xml"
        };
    }

    public async Task<byte[]> CreateExcelReportAsync(CancellationToken cancellationToken = default)
    {
        var products = await GetProductsAsync(cancellationToken);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Báo cáo");

        worksheet.Cell("A1").Value = "BÁO CÁO THAO TÁC TỆP";
        worksheet.Range("A1:F1").Merge();
        worksheet.Cell("A1").Style.Font.Bold = true;
        worksheet.Cell("A1").Style.Font.FontSize = 16;
        worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        worksheet.Cell("A2").Value = $"Ngày tạo: {DateTime.Now:dd/MM/yyyy HH:mm}";
        worksheet.Range("A2:F2").Merge();
        worksheet.Cell("A2").Style.Font.FontColor = XLColor.FromHtml("#475569");

        var headers = new[] { "Mã SP", "Tên sản phẩm", "Danh mục", "Tồn kho", "Đơn giá", "Giá trị tồn" };
        for (var columnIndex = 0; columnIndex < headers.Length; columnIndex++)
        {
            var cell = worksheet.Cell(4, columnIndex + 1);
            cell.Value = headers[columnIndex];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#dbeafe");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        var row = 5;
        foreach (var item in products)
        {
            worksheet.Cell(row, 1).Value = item.Code;
            worksheet.Cell(row, 2).Value = item.Name;
            worksheet.Cell(row, 3).Value = item.Category;
            worksheet.Cell(row, 4).Value = item.QuantityInStock;
            worksheet.Cell(row, 5).Value = item.UnitPrice;
            worksheet.Cell(row, 6).Value = item.InventoryValue;
            worksheet.Range(row, 1, row, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            row++;
        }

        worksheet.Cell(row, 5).Value = "Tổng";
        worksheet.Cell(row, 5).Style.Font.Bold = true;
        worksheet.Cell(row, 6).FormulaA1 = $"SUM(F5:F{row - 1})";
        worksheet.Cell(row, 6).Style.Font.Bold = true;

        worksheet.Column(4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Columns(5, 6).Style.NumberFormat.Format = "#,##0";
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> CreateWordReportAsync(CancellationToken cancellationToken = default)
    {
        var products = await GetProductsAsync(cancellationToken);
        using var stream = new MemoryStream();

        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document, true))
        {
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(new Body());
            var body = mainPart.Document.Body!;

            body.Append(
                CreateParagraph("THAO TÁC VỚI TỆP TRONG ASP.NET CORE MVC", true, "32", JustificationValues.Center),
                CreateParagraph($"Thời gian tạo: {DateTime.Now:dd/MM/yyyy HH:mm}", false, "22"),
                CreateParagraph("Tài liệu này tổng hợp dữ liệu minh họa đang được lưu trong SQL Server và phân quyền quản trị viên của ứng dụng.", false, "22"),
                CreateSpacerParagraph(),
                CreateParagraph("Bảng dữ liệu minh họa", true, "26"),
                CreateWordTable(products),
                CreateSpacerParagraph(),
                CreateParagraph("Chức năng đã thực hiện", true, "26"),
                CreateParagraph("- Đăng ký, đăng nhập bằng ASP.NET Core Identity.", false, "22"),
                CreateParagraph("- Phân quyền Admin để tải tệp lên và xuất báo cáo.", false, "22"),
                CreateParagraph("- Tạo thêm TXT, DOCX và SVG từ nội dung PDF đang lưu trong SQL Server.", false, "22")
            );

            mainPart.Document.Save();
        }

        return stream.ToArray();
    }

    public async Task<byte[]> CreatePdfReportAsync(CancellationToken cancellationToken = default)
    {
        var products = await GetProductsAsync(cancellationToken);
        using var stream = new MemoryStream();
        var generatedAt = DateTime.Now;
        var totalValue = products.Sum(item => item.InventoryValue);

        QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(32);
                page.DefaultTextStyle(style => style.FontFamily("Arial").FontSize(11));

                page.Header().Column(column =>
                {
                    column.Spacing(4);
                    column.Item().Text("BÁO CÁO THAO TÁC TỆP").FontSize(20).Bold().FontColor("#0f172a");
                    column.Item().Text($"Ngày tạo: {generatedAt:dd/MM/yyyy HH:mm}").FontColor("#475569");
                });

                page.Content().PaddingVertical(16).Column(column =>
                {
                    column.Spacing(12);
                    column.Item().Text("Dữ liệu minh họa được đọc trực tiếp từ SQL Server để xuất tệp Excel, PDF và DOCX. Với PDF đã tải lên, hệ thống còn có thể tạo TXT, DOCX và ảnh SVG minh họa.").FontColor("#334155");
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCellStyle).Text("Mã").Bold();
                            header.Cell().Element(HeaderCellStyle).Text("Sản phẩm").Bold();
                            header.Cell().Element(HeaderCellStyle).Text("Danh mục").Bold();
                            header.Cell().Element(HeaderCellStyle).AlignCenter().Text("Tồn").Bold();
                            header.Cell().Element(HeaderCellStyle).AlignRight().Text("Giá trị tồn").Bold();
                        });

                        foreach (var item in products)
                        {
                            table.Cell().Element(DataCellStyle).Text(item.Code);
                            table.Cell().Element(DataCellStyle).Text(item.Name);
                            table.Cell().Element(DataCellStyle).Text(item.Category);
                            table.Cell().Element(DataCellStyle).AlignCenter().Text(item.QuantityInStock.ToString(CultureInfo.InvariantCulture));
                            table.Cell().Element(DataCellStyle).AlignRight().Text(FormatCurrency(item.InventoryValue));
                        }
                    });

                    column.Item().AlignRight().Text($"Tổng giá trị tồn kho: {FormatCurrency(totalValue)}").Bold().FontSize(12);
                });

                page.Footer().AlignCenter().DefaultTextStyle(textStyle => textStyle.FontSize(10).FontColor("#64748b")).Text(text =>
                {
                    text.Span("ASP.NET Core MVC | Trang ");
                    text.CurrentPageNumber();
                });
            });
        }).GeneratePdf(stream);

        return stream.ToArray();
    }

    private async Task<List<DemoProductViewModel>> GetProductsAsync(CancellationToken cancellationToken)
    {
        return await _context.InventoryProducts
            .AsNoTracking()
            .OrderBy(product => product.Code)
            .Select(product => new DemoProductViewModel
            {
                Id = product.Id,
                Code = product.Code,
                Name = product.Name,
                Category = product.Category,
                QuantityInStock = product.QuantityInStock,
                UnitPrice = product.UnitPrice
            })
            .ToListAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PdfPreviewCardViewModel>> BuildPdfPreviewCardsAsync(CancellationToken cancellationToken)
    {
        var pdfDocuments = await _context.UploadedDocuments
            .AsNoTracking()
            .Where(document => document.Extension.ToLower() == ".pdf")
            .OrderByDescending(document => document.UploadedAt)
            .Take(PdfPreviewCardCount)
            .Select(document => new
            {
                document.Id,
                document.OriginalFileName,
                document.Content,
                document.UploadedAt,
                document.UploadedByUserName
            })
            .ToListAsync(cancellationToken);

        return pdfDocuments
            .Select(document =>
            {
                var analysis = AnalyzePdf(document.Content, document.OriginalFileName);
                return new PdfPreviewCardViewModel
                {
                    Id = document.Id,
                    OriginalFileName = document.OriginalFileName,
                    Title = analysis.Title,
                    Summary = analysis.Summary,
                    PageCount = analysis.PageCount,
                    UploadedByDisplayName = string.IsNullOrWhiteSpace(document.UploadedByUserName) ? "Hệ thống" : document.UploadedByUserName!,
                    UploadedAt = document.UploadedAt,
                    IllustrationDataUrl = analysis.IllustrationDataUrl
                };
            })
            .ToList();
    }

    private async Task<PdfStoredDocument?> GetPdfDocumentAsync(int id, CancellationToken cancellationToken)
    {
        var document = await _context.UploadedDocuments
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new PdfStoredDocument
            {
                OriginalFileName = item.OriginalFileName,
                Extension = item.Extension,
                Content = item.Content,
                UploadedAt = item.UploadedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (document is null || !IsPdf(document.Extension))
        {
            return null;
        }

        return document;
    }

    private static PdfAnalysisResult AnalyzePdf(byte[] pdfBytes, string originalFileName)
    {
        try
        {
            using var reader = new PdfReader(pdfBytes);
            var pageCount = reader.NumberOfPages;
            var builder = new StringBuilder();

            for (var page = 1; page <= pageCount; page++)
            {
                var pageText = PdfTextExtractor.GetTextFromPage(reader, page, new SimpleTextExtractionStrategy());
                if (!string.IsNullOrWhiteSpace(pageText))
                {
                    builder.AppendLine(pageText);
                    builder.AppendLine();
                }

                if (builder.Length >= 28000)
                {
                    break;
                }
            }

            var extractedText = NormalizeExtractedText(builder.ToString());
            var title = DeterminePdfTitle(extractedText, originalFileName);
            var summary = DeterminePdfSummary(extractedText, originalFileName, pageCount);
            var illustrationSvg = BuildIllustrationSvg(title, summary, pageCount, originalFileName);

            return new PdfAnalysisResult
            {
                Title = title,
                Summary = summary,
                ExtractedText = extractedText,
                PageCount = pageCount,
                IllustrationSvg = illustrationSvg,
                IllustrationDataUrl = BuildSvgDataUrl(illustrationSvg)
            };
        }
        catch
        {
            var fallbackTitle = Path.GetFileNameWithoutExtension(originalFileName);
            const string fallbackSummary = "Không trích xuất được văn bản từ PDF này. Bạn vẫn có thể xem trực tiếp tệp gốc hoặc tải xuống từ SQL Server.";
            var fallbackSvg = BuildIllustrationSvg(fallbackTitle, fallbackSummary, 0, originalFileName);

            return new PdfAnalysisResult
            {
                Title = fallbackTitle,
                Summary = fallbackSummary,
                ExtractedText = string.Empty,
                PageCount = 0,
                IllustrationSvg = fallbackSvg,
                IllustrationDataUrl = BuildSvgDataUrl(fallbackSvg)
            };
        }
    }

    private static string NormalizeExtractedText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var normalized = text
            .Replace("\r\n", "\n")
            .Replace('\r', '\n');

        normalized = Regex.Replace(normalized, @"[^\S\n]+", " ");
        normalized = Regex.Replace(normalized, @"\n{3,}", "\n\n");

        return normalized.Trim();
    }

    private static string DeterminePdfTitle(string extractedText, string originalFileName)
    {
        if (string.IsNullOrWhiteSpace(extractedText))
        {
            return Path.GetFileNameWithoutExtension(originalFileName);
        }

        var lines = extractedText
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => !line.StartsWith("Trang ", StringComparison.OrdinalIgnoreCase))
            .ToList();

        var title = lines.FirstOrDefault(line => line.Length is >= 5 and <= 90)
            ?? Path.GetFileNameWithoutExtension(originalFileName);

        return Truncate(title, 90);
    }

    private static string DeterminePdfSummary(string extractedText, string originalFileName, int pageCount)
    {
        if (string.IsNullOrWhiteSpace(extractedText))
        {
            return $"Tệp {Path.GetFileName(originalFileName)} đã được lưu trong SQL Server. Hệ thống không đọc được lớp văn bản của PDF nên chỉ có thể mở hoặc tải tệp gốc.";
        }

        var compact = Regex.Replace(extractedText, @"\s+", " ").Trim();
        return Truncate(compact, 260);
    }

    private static string BuildIllustrationSvg(string title, string summary, int pageCount, string originalFileName)
    {
        var escapedTitle = EscapeSvgText(Truncate(title, 48));
        var escapedFileName = EscapeSvgText(Truncate(Path.GetFileName(originalFileName), 36));
        var summaryLines = WrapText(summary, 34, 4).Select(EscapeSvgText).ToList();

        var summaryTextBuilder = new StringBuilder();
        var startY = 170;
        for (var index = 0; index < summaryLines.Count; index++)
        {
            summaryTextBuilder.AppendLine($@"  <text x=""36"" y=""{startY + (index * 26)}"" font-size=""18"" font-family=""Segoe UI, Arial, sans-serif"" fill=""#334155"">{summaryLines[index]}</text>");
        }

        return $"""
<svg xmlns="http://www.w3.org/2000/svg" width="560" height="320" viewBox="0 0 560 320" role="img" aria-label="Minh họa nội dung PDF">
  <defs>
    <linearGradient id="bg" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#eff6ff" />
      <stop offset="100%" stop-color="#dbeafe" />
    </linearGradient>
    <linearGradient id="badge" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#0f6cbd" />
      <stop offset="100%" stop-color="#0b4f88" />
    </linearGradient>
  </defs>
  <rect width="560" height="320" rx="28" fill="url(#bg)" />
  <circle cx="468" cy="86" r="54" fill="#ffffff" opacity="0.75" />
  <rect x="32" y="28" width="96" height="38" rx="19" fill="url(#badge)" />
  <text x="80" y="52" text-anchor="middle" font-size="18" font-weight="700" font-family="Segoe UI, Arial, sans-serif" fill="#ffffff">PDF</text>
  <text x="36" y="104" font-size="34" font-weight="800" font-family="Segoe UI, Arial, sans-serif" fill="#0f172a">{escapedTitle}</text>
  <text x="36" y="136" font-size="15" font-family="Segoe UI, Arial, sans-serif" fill="#475569">{escapedFileName}</text>
{summaryTextBuilder}
  <text x="468" y="72" text-anchor="middle" font-size="16" font-weight="600" font-family="Segoe UI, Arial, sans-serif" fill="#475569">Số trang</text>
  <text x="468" y="108" text-anchor="middle" font-size="32" font-weight="800" font-family="Segoe UI, Arial, sans-serif" fill="#0f172a">{pageCount}</text>
  <rect x="36" y="264" width="488" height="28" rx="14" fill="#ffffff" opacity="0.65" />
  <text x="280" y="283" text-anchor="middle" font-size="14" font-weight="600" font-family="Segoe UI, Arial, sans-serif" fill="#334155">Dữ liệu minh họa được dựng từ nội dung PDF đang lưu trong SQL Server</text>
</svg>
""";
    }

    private static string BuildSvgDataUrl(string svg)
    {
        return $"data:image/svg+xml;base64,{Convert.ToBase64String(Encoding.UTF8.GetBytes(svg))}";
    }

    private static IEnumerable<string> WrapText(string text, int maxLineLength, int maxLines)
    {
        var words = Regex.Replace(text, @"\s+", " ").Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return ["Không có nội dung văn bản để hiển thị."];
        }

        var lines = new List<string>();
        var currentLine = new StringBuilder();

        foreach (var word in words)
        {
            var candidate = currentLine.Length == 0 ? word : $"{currentLine} {word}";
            if (candidate.Length <= maxLineLength)
            {
                currentLine.Clear();
                currentLine.Append(candidate);
                continue;
            }

            if (currentLine.Length > 0)
            {
                lines.Add(currentLine.ToString());
                currentLine.Clear();
            }

            currentLine.Append(word);

            if (lines.Count == maxLines - 1)
            {
                break;
            }
        }

        if (currentLine.Length > 0 && lines.Count < maxLines)
        {
            lines.Add(currentLine.ToString());
        }

        if (lines.Count > maxLines)
        {
            lines = lines.Take(maxLines).ToList();
        }

        if (lines.Count == maxLines)
        {
            lines[^1] = Truncate(lines[^1], maxLineLength);
        }

        return lines;
    }

    private static string EscapeSvgText(string text)
    {
        return SecurityElement.Escape(text) ?? string.Empty;
    }

    private static string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length <= maxLength)
        {
            return text;
        }

        return $"{text[..Math.Max(0, maxLength - 1)].TrimEnd()}…";
    }

    private static void AppendParagraphsFromText(Body body, string text, int fontSize)
    {
        var lines = text
            .Split('\n', StringSplitOptions.None)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .DefaultIfEmpty("Không có dữ liệu để hiển thị.");

        foreach (var line in lines)
        {
            body.Append(CreateParagraph(line, false, fontSize.ToString(CultureInfo.InvariantCulture)));
        }
    }

    private static bool IsPdf(string extension)
    {
        return extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase);
    }

    private static string GetFileTypeLabel(string extension)
    {
        return AllowedExtensions.TryGetValue(extension, out var label) ? label : "Tệp khác";
    }

    private static string FormatFileSize(long byteCount)
    {
        string[] units = ["B", "KB", "MB", "GB"];
        double size = byteCount;
        var unitIndex = 0;

        while (size >= 1024 && unitIndex < units.Length - 1)
        {
            size /= 1024;
            unitIndex++;
        }

        return $"{size:0.##} {units[unitIndex]}";
    }

    private static string FormatCurrency(decimal value)
    {
        return string.Format(CultureInfo.InvariantCulture, "{0:#,##0} VNĐ", value);
    }

    private static Paragraph CreateParagraph(string text, bool bold, string fontSize, JustificationValues? alignment = null)
    {
        var runProperties = new RunProperties(new FontSize { Val = fontSize });
        if (bold)
        {
            runProperties.Append(new Bold());
        }

        var paragraphProperties = new ParagraphProperties(
            new Justification { Val = alignment ?? JustificationValues.Left },
            new SpacingBetweenLines { After = "140" });

        return new Paragraph(
            paragraphProperties,
            new Run(
                runProperties,
                new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
    }

    private static Paragraph CreateSpacerParagraph()
    {
        return new Paragraph(new ParagraphProperties(new SpacingBetweenLines { After = "120" }));
    }

    private static Table CreateWordTable(IEnumerable<DemoProductViewModel> products)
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

        table.Append(CreateWordHeaderRow());

        foreach (var item in products)
        {
            table.Append(new TableRow(
                CreateWordCell(item.Code),
                CreateWordCell(item.Name),
                CreateWordCell(item.Category),
                CreateWordCell(item.QuantityInStock.ToString(CultureInfo.InvariantCulture)),
                CreateWordCell(FormatCurrency(item.InventoryValue))));
        }

        return table;
    }

    private static TableRow CreateWordHeaderRow()
    {
        return new TableRow(
            CreateWordCell("Mã", true),
            CreateWordCell("Sản phẩm", true),
            CreateWordCell("Danh mục", true),
            CreateWordCell("Tồn kho", true),
            CreateWordCell("Giá trị tồn", true));
    }

    private static TableCell CreateWordCell(string text, bool header = false)
    {
        var runProperties = new RunProperties(new FontSize { Val = "20" });
        if (header)
        {
            runProperties.Append(new Bold());
        }

        return new TableCell(
            new TableCellProperties(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }),
            new Paragraph(
                new ParagraphProperties(new SpacingBetweenLines { After = "80" }),
                new Run(runProperties, new Text(text) { Space = SpaceProcessingModeValues.Preserve })));
    }

    private static IContainer HeaderCellStyle(IContainer container)
    {
        return container
            .Background("#dbeafe")
            .BorderBottom(1)
            .BorderColor("#93c5fd")
            .PaddingVertical(6)
            .PaddingHorizontal(6);
    }

    private static IContainer DataCellStyle(IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor("#e2e8f0")
            .PaddingVertical(5)
            .PaddingHorizontal(6);
    }

    private sealed class PdfStoredDocument
    {
        public string OriginalFileName { get; init; } = string.Empty;
        public string Extension { get; init; } = string.Empty;
        public byte[] Content { get; init; } = Array.Empty<byte>();
        public DateTime UploadedAt { get; init; }
    }

    private sealed class PdfAnalysisResult
    {
        public string Title { get; init; } = string.Empty;
        public string Summary { get; init; } = string.Empty;
        public string ExtractedText { get; init; } = string.Empty;
        public int PageCount { get; init; }
        public string IllustrationSvg { get; init; } = string.Empty;
        public string IllustrationDataUrl { get; init; } = string.Empty;
    }
}
