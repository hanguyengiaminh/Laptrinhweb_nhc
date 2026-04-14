namespace HaNguyenGiaMinh_4890_13.Models;

public enum FileExportSection
{
    Summary = 0,
    Profiles = 1,
    Contracts = 2,
    Payroll = 3
}

public sealed class FileManagerViewModel
{
    public IReadOnlyList<ManagedFileItemViewModel> UploadedFiles { get; init; } = Array.Empty<ManagedFileItemViewModel>();
    public IReadOnlyList<DemoProductViewModel> DemoProducts { get; init; } = Array.Empty<DemoProductViewModel>();
    public IReadOnlyList<PdfPreviewCardViewModel> PdfPreviewCards { get; init; } = Array.Empty<PdfPreviewCardViewModel>();
    public IReadOnlyList<EmployeeProfileItemViewModel> EmployeeProfiles { get; init; } = Array.Empty<EmployeeProfileItemViewModel>();
    public IReadOnlyList<EmploymentContractItemViewModel> EmploymentContracts { get; init; } = Array.Empty<EmploymentContractItemViewModel>();
    public IReadOnlyList<PayrollRecordItemViewModel> PayrollRecords { get; init; } = Array.Empty<PayrollRecordItemViewModel>();
    public string StorageDescription { get; init; } = string.Empty;
    public bool IsAdmin { get; init; }
    public bool IsAuthenticated { get; init; }
    public string CurrentUserName { get; init; } = string.Empty;
    public bool HasUploadedFiles => UploadedFiles.Count > 0;
    public bool HasPdfPreviewCards => PdfPreviewCards.Count > 0;
    public decimal TotalInventoryValue => DemoProducts.Sum(item => item.InventoryValue);
}

public sealed class ManagedFileItemViewModel
{
    public int Id { get; init; }
    public string OriginalFileName { get; init; } = string.Empty;
    public string Extension { get; init; } = string.Empty;
    public string FileTypeLabel { get; init; } = string.Empty;
    public string FileSizeText { get; init; } = string.Empty;
    public string UploadedByDisplayName { get; init; } = string.Empty;
    public DateTime UploadedAt { get; init; }
    public bool IsPdf { get; init; }
}

public sealed class PdfPreviewCardViewModel
{
    public int Id { get; init; }
    public string OriginalFileName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public int PageCount { get; init; }
    public string UploadedByDisplayName { get; init; } = string.Empty;
    public DateTime UploadedAt { get; init; }
    public string IllustrationDataUrl { get; init; } = string.Empty;
}

public sealed class DemoProductViewModel
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public int QuantityInStock { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal InventoryValue => QuantityInStock * UnitPrice;
}

public sealed class EmployeeProfileItemViewModel
{
    public string EmployeeCode { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Department { get; init; } = string.Empty;
    public string Position { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTime BirthDate { get; init; }
    public string Address { get; init; } = string.Empty;
    public decimal BaseSalary { get; init; }
    public string Status { get; init; } = string.Empty;
}

public sealed class EmploymentContractItemViewModel
{
    public string ContractCode { get; init; } = string.Empty;
    public string EmployeeCode { get; init; } = string.Empty;
    public string EmployeeName { get; init; } = string.Empty;
    public string ContractType { get; init; } = string.Empty;
    public DateTime EffectiveDate { get; init; }
    public DateTime ExpirationDate { get; init; }
    public decimal Salary { get; init; }
    public decimal Allowance { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Notes { get; init; } = string.Empty;
}

public sealed class PayrollRecordItemViewModel
{
    public string PayrollPeriod { get; init; } = string.Empty;
    public string EmployeeCode { get; init; } = string.Empty;
    public string EmployeeName { get; init; } = string.Empty;
    public decimal WorkingDays { get; init; }
    public decimal OvertimeHours { get; init; }
    public decimal Bonus { get; init; }
    public decimal Deduction { get; init; }
    public decimal NetAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime GeneratedAt { get; init; }
}

public sealed class UploadDocumentResult
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
}

public sealed class StoredFileDownload
{
    public byte[] FileContents { get; init; } = Array.Empty<byte>();
    public string DownloadName { get; init; } = string.Empty;
    public string ContentType { get; init; } = "application/octet-stream";
}
