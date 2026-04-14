using HaNguyenGiaMinh_4890_13.Models;
using HaNguyenGiaMinh_4890_13.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HaNguyenGiaMinh_4890_13.Controllers;

[Authorize]
public class HrDocumentsController : Controller
{
    private readonly IHrDocumentExportService _service;
    private readonly UserManager<IdentityUser> _userManager;

    public HrDocumentsController(IHrDocumentExportService service, UserManager<IdentityUser> userManager)
    {
        _service = service;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await _service.BuildViewModelAsync(_userManager.GetUserName(User), cancellationToken);
        return View(model);
    }

    public async Task<IActionResult> ExportProfilesExcel(CancellationToken cancellationToken)
        => File(await _service.CreateExcelAsync(FileExportSection.Profiles, cancellationToken), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ho-so-nhan-su.xlsx");

    public async Task<IActionResult> ExportProfilesWord(CancellationToken cancellationToken)
        => File(await _service.CreateWordAsync(FileExportSection.Profiles, cancellationToken), "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "ho-so-nhan-su.docx");

    public async Task<IActionResult> ExportProfilesPdf(CancellationToken cancellationToken)
        => File(await _service.CreatePdfAsync(FileExportSection.Profiles, cancellationToken), "application/pdf", "ho-so-nhan-su.pdf");

    public async Task<IActionResult> ExportContractsExcel(CancellationToken cancellationToken)
        => File(await _service.CreateExcelAsync(FileExportSection.Contracts, cancellationToken), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "hop-dong-lao-dong.xlsx");

    public async Task<IActionResult> ExportContractsWord(CancellationToken cancellationToken)
        => File(await _service.CreateWordAsync(FileExportSection.Contracts, cancellationToken), "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "hop-dong-lao-dong.docx");

    public async Task<IActionResult> ExportContractsPdf(CancellationToken cancellationToken)
        => File(await _service.CreatePdfAsync(FileExportSection.Contracts, cancellationToken), "application/pdf", "hop-dong-lao-dong.pdf");

    public async Task<IActionResult> ExportPayrollExcel(CancellationToken cancellationToken)
        => File(await _service.CreateExcelAsync(FileExportSection.Payroll, cancellationToken), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "bang-luong.xlsx");

    public async Task<IActionResult> ExportPayrollWord(CancellationToken cancellationToken)
        => File(await _service.CreateWordAsync(FileExportSection.Payroll, cancellationToken), "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "bang-luong.docx");

    public async Task<IActionResult> ExportPayrollPdf(CancellationToken cancellationToken)
        => File(await _service.CreatePdfAsync(FileExportSection.Payroll, cancellationToken), "application/pdf", "bang-luong.pdf");

    public async Task<IActionResult> ExportSummaryExcel(CancellationToken cancellationToken)
        => File(await _service.CreateExcelAsync(FileExportSection.Summary, cancellationToken), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "tong-hop-nhan-su.xlsx");

    public async Task<IActionResult> ExportSummaryWord(CancellationToken cancellationToken)
        => File(await _service.CreateWordAsync(FileExportSection.Summary, cancellationToken), "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "tong-hop-nhan-su.docx");

    public async Task<IActionResult> ExportSummaryPdf(CancellationToken cancellationToken)
        => File(await _service.CreatePdfAsync(FileExportSection.Summary, cancellationToken), "application/pdf", "tong-hop-nhan-su.pdf");
}
