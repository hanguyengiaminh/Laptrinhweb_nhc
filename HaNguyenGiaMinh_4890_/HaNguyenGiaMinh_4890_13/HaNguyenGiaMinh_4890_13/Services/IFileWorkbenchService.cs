using HaNguyenGiaMinh_4890_13.Models;
using Microsoft.AspNetCore.Http;

namespace HaNguyenGiaMinh_4890_13.Services;

public interface IFileWorkbenchService
{
    Task<FileManagerViewModel> BuildViewModelAsync(bool isAdmin, string? currentUserName, bool isAuthenticated, CancellationToken cancellationToken = default);
    Task<UploadDocumentResult> SaveUploadAsync(IFormFile? uploadFile, string? uploadedByUserId, string? uploadedByUserName, CancellationToken cancellationToken = default);
    Task<StoredFileDownload?> GetStoredUploadAsync(int id, CancellationToken cancellationToken = default);
    Task<StoredFileDownload?> GetPdfAsTextAsync(int id, CancellationToken cancellationToken = default);
    Task<StoredFileDownload?> GetPdfAsWordAsync(int id, CancellationToken cancellationToken = default);
    Task<StoredFileDownload?> GetPdfIllustrationAsync(int id, CancellationToken cancellationToken = default);
    Task<byte[]> CreateExcelReportAsync(CancellationToken cancellationToken = default);
    Task<byte[]> CreateWordReportAsync(CancellationToken cancellationToken = default);
    Task<byte[]> CreatePdfReportAsync(CancellationToken cancellationToken = default);
}
