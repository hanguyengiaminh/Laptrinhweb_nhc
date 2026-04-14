using HaNguyenGiaMinh_4890_13.Data;
using HaNguyenGiaMinh_4890_13.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HaNguyenGiaMinh_4890_13.Controllers;

[Authorize]
public class FileManagerController : Controller
{
    private readonly IFileWorkbenchService _fileWorkbenchService;
    private readonly UserManager<IdentityUser> _userManager;

    public FileManagerController(IFileWorkbenchService fileWorkbenchService, UserManager<IdentityUser> userManager)
    {
        _fileWorkbenchService = fileWorkbenchService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await _fileWorkbenchService.BuildViewModelAsync(
            User.IsInRole(AppRoleNames.Admin),
            _userManager.GetUserName(User),
            User.Identity?.IsAuthenticated == true,
            cancellationToken);

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = AppRoleNames.Admin)]
    [ValidateAntiForgeryToken]
    [RequestFormLimits(MultipartBodyLengthLimit = 10 * 1024 * 1024)]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile? uploadFile, CancellationToken cancellationToken)
    {
        var result = await _fileWorkbenchService.SaveUploadAsync(
            uploadFile,
            _userManager.GetUserId(User),
            _userManager.GetUserName(User),
            cancellationToken);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Download(int id, CancellationToken cancellationToken)
    {
        var file = await _fileWorkbenchService.GetStoredUploadAsync(id, cancellationToken);
        if (file is null)
        {
            return NotFound();
        }

        return File(file.FileContents, file.ContentType, file.DownloadName);
    }

    public async Task<IActionResult> Preview(int id, CancellationToken cancellationToken)
    {
        var file = await _fileWorkbenchService.GetStoredUploadAsync(id, cancellationToken);
        if (file is null)
        {
            return NotFound();
        }

        var isPdf = file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase)
            || file.DownloadName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

        if (!isPdf)
        {
            return RedirectToAction(nameof(Download), new { id });
        }

        return File(file.FileContents, "application/pdf", enableRangeProcessing: true);
    }

    public async Task<IActionResult> DownloadText(int id, CancellationToken cancellationToken)
    {
        var file = await _fileWorkbenchService.GetPdfAsTextAsync(id, cancellationToken);
        if (file is null)
        {
            return NotFound();
        }

        return File(file.FileContents, file.ContentType, file.DownloadName);
    }

    public async Task<IActionResult> DownloadDocx(int id, CancellationToken cancellationToken)
    {
        var file = await _fileWorkbenchService.GetPdfAsWordAsync(id, cancellationToken);
        if (file is null)
        {
            return NotFound();
        }

        return File(file.FileContents, file.ContentType, file.DownloadName);
    }

    public async Task<IActionResult> DownloadIllustration(int id, CancellationToken cancellationToken)
    {
        var file = await _fileWorkbenchService.GetPdfIllustrationAsync(id, cancellationToken);
        if (file is null)
        {
            return NotFound();
        }

        return File(file.FileContents, file.ContentType, file.DownloadName);
    }

    [Authorize(Roles = AppRoleNames.Admin)]
    public async Task<IActionResult> ExportExcel(CancellationToken cancellationToken)
    {
        return File(
            await _fileWorkbenchService.CreateExcelReportAsync(cancellationToken),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "bao-cao-du-lieu.xlsx");
    }

    [Authorize(Roles = AppRoleNames.Admin)]
    public async Task<IActionResult> ExportWord(CancellationToken cancellationToken)
    {
        return File(
            await _fileWorkbenchService.CreateWordReportAsync(cancellationToken),
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "tong-hop-du-lieu.docx");
    }

    [Authorize(Roles = AppRoleNames.Admin)]
    public async Task<IActionResult> ExportPdf(CancellationToken cancellationToken)
    {
        return File(
            await _fileWorkbenchService.CreatePdfReportAsync(cancellationToken),
            "application/pdf",
            "bao-cao-du-lieu.pdf");
    }
}
