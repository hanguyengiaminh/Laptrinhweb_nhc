using Microsoft.AspNetCore.Mvc;
using HaNguyenGiaMinh_4890.Models;
using HaNguyenGiaMinh_4890.Services;
using HaNguyenGiaMinh_4890.ViewModels;

namespace HaNguyenGiaMinh_4890.Controllers;

public class AdminController : Controller
{
    private readonly IPhanAnhRepository _repo;
    private readonly IWebHostEnvironment _env;

    public AdminController(IPhanAnhRepository repo, IWebHostEnvironment env)
    {
        _repo = repo;
        _env = env;
    }

    [HttpGet("/admin")]
    public IActionResult Index() => View(_repo.GetAll());

    [HttpGet("/admin/details/{id:int}")]
    public IActionResult Details(int id)
    {
        var item = _repo.GetById(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpGet("/admin/update")]
    public IActionResult Update(int id)
    {
        var item = _repo.GetById(id);
        if (item == null) return NotFound();

        var vm = new PhanAnhXuLyVm
        {
            Id = item.Id,
            TieuDe = item.TieuDe,
            ThoiGian = item.ThoiGian,
            NoiDung = item.NoiDung,
            HinhAnhPaths = item.ImagePaths.ToList(),
            VideoPath = item.VideoPath,
            KetQua = item.KetQua ?? ""
        };
        return View(vm);
    }

    [HttpPost("/admin/update")]
    public IActionResult UpdateSave(PhanAnhXuLyVm vm)
    {
        var item = _repo.GetById(vm.Id);
        if (item == null) return NotFound();

        if (string.IsNullOrWhiteSpace(vm.KetQua))
            ModelState.AddModelError(nameof(vm.KetQua), "Vui lòng nhập kết quả.");

        if (!ModelState.IsValid)
        {
            vm.HinhAnhPaths = item.ImagePaths.ToList();
            vm.VideoPath = item.VideoPath;
            vm.TieuDe = item.TieuDe;
            vm.ThoiGian = item.ThoiGian;
            vm.NoiDung = item.NoiDung;
            return View("Update", vm);
        }

        item.KetQua = vm.KetQua.Trim();
        item.TrangThai = TrangThaiPhanAnh.DaXuLy;
        _repo.Update(item);

        return Redirect("/admin");
    }

    [HttpGet("/admin/delete/{id:int}")]
    public IActionResult Delete(int id)
    {
        var item = _repo.GetById(id);
        if (item == null) return NotFound();

        var uploadDir = Path.Combine(_env.WebRootPath, "phananh");

        foreach (var p in item.ImagePaths)
        {
            var file = p.Replace("/phananh/", "", StringComparison.OrdinalIgnoreCase);
            var full = Path.Combine(uploadDir, file);
            if (System.IO.File.Exists(full)) System.IO.File.Delete(full);
        }

        if (!string.IsNullOrWhiteSpace(item.VideoPath))
        {
            var file = item.VideoPath.Replace("/phananh/", "", StringComparison.OrdinalIgnoreCase);
            var full = Path.Combine(uploadDir, file);
            if (System.IO.File.Exists(full)) System.IO.File.Delete(full);
        }

        _repo.Delete(id);
        return Redirect("/admin");
    }
}