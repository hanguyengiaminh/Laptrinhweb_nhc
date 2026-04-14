using HaNguyenGiaMinh_4890_13.Models;

namespace HaNguyenGiaMinh_4890_13.Services;

public interface IHrDocumentExportService
{
    Task<HrDocumentDashboardViewModel> BuildViewModelAsync(string? currentUserName, CancellationToken cancellationToken = default);
    Task<byte[]> CreateExcelAsync(FileExportSection section, CancellationToken cancellationToken = default);
    Task<byte[]> CreateWordAsync(FileExportSection section, CancellationToken cancellationToken = default);
    Task<byte[]> CreatePdfAsync(FileExportSection section, CancellationToken cancellationToken = default);
}
