using Microsoft.AspNetCore.Mvc;
using HaNguyenGiaMinh_4890.Models;
using HaNguyenGiaMinh_4890.Services;
using HaNguyenGiaMinh_4890.ViewModels;

namespace HaNguyenGiaMinh_4890.Controllers;

public class PhanAnhController : Controller
{
    private readonly IPhanAnhRepository _repo;
    private readonly IWebHostEnvironment _env;

    public PhanAnhController(IPhanAnhRepository repo, IWebHostEnvironment env)
    {
        _repo = repo;
        _env = env;
    }

    [HttpGet("/phananh")]
    public IActionResult Index()
    {
        var vm = new PhanAnhCreateVm
        {
            Id = _repo.PeekNextId(),
            ThoiGian = DateTime.Now
        };
        return View(vm); // Views/PhanAnh/Index.cshtml
    }

    [HttpPost("/phananh")]
    [RequestSizeLimit(35_000_000)] // đủ video 30MB + ảnh
    public IActionResult Create(PhanAnhCreateVm vm)
    {
        if (string.IsNullOrWhiteSpace(vm.TieuDe))
            ModelState.AddModelError(nameof(vm.TieuDe), "Vui lòng nhập tiêu đề.");
        if (string.IsNullOrWhiteSpace(vm.NoiDung))
            ModelState.AddModelError(nameof(vm.NoiDung), "Vui lòng nhập nội dung.");
        if (vm.HinhAnh.Count > 3)
            ModelState.AddModelError(nameof(vm.HinhAnh), "Chỉ được chọn tối đa 3 hình ảnh.");
        if (vm.Video != null && vm.Video.Length > 30 * 1024 * 1024)
            ModelState.AddModelError(nameof(vm.Video), "Video vượt quá 30MB.");

        if (!ModelState.IsValid)
        {
            vm.Id = _repo.PeekNextId();
            return View("Index", vm);
        }

        var entity = new PhanAnh
        {
            TieuDe = vm.TieuDe.Trim(),
            ThoiGian = vm.ThoiGian,
            NoiDung = vm.NoiDung.Trim(),
            TrangThai = TrangThaiPhanAnh.ChuaXuLy
        };
        entity = _repo.Add(entity);

        var uploadDir = Path.Combine(_env.WebRootPath, "phananh");
        Directory.CreateDirectory(uploadDir);

        // Lưu ảnh (tối đa 3)
        foreach (var f in vm.HinhAnh.Where(x => x != null && x.Length > 0))
        {
            if (!f.ContentType.StartsWith("image/")) continue;

            var safeName = Path.GetFileName(f.FileName);
            var fileName = $"{entity.Id}_{safeName}";
            var fullPath = Path.Combine(uploadDir, fileName);

            using var stream = System.IO.File.Create(fullPath);
            f.CopyTo(stream);

            entity.ImagePaths.Add($"/phananh/{fileName}");
        }

        // Lưu video (nếu có)
        if (vm.Video != null && vm.Video.Length > 0 && vm.Video.ContentType.StartsWith("video/"))
        {
            var safeName = Path.GetFileName(vm.Video.FileName);
            var fileName = $"{entity.Id}_{safeName}";
            var fullPath = Path.Combine(uploadDir, fileName);

            using var stream = System.IO.File.Create(fullPath);
            vm.Video.CopyTo(stream);

            entity.VideoPath = $"/phananh/{fileName}";
        }

        _repo.Update(entity);

        return RedirectToAction(nameof(Thanks), new { id = entity.Id });
    }

    [HttpGet("/phananh/thanks")]
    public IActionResult Thanks(int id) => View(id);

    [HttpGet("/phananh/chitiet/{id:int}")]
    public IActionResult ChiTiet(int id)
    {
        var item = _repo.GetById(id);
        if (item == null) return NotFound();

        return View(new PhanAnhChiTietVm { Item = item });
    }
}