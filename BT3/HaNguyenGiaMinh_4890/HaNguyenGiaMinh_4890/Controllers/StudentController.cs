using Microsoft.AspNetCore.Mvc;
using HaNguyenGiaMinh_4890.Models;

namespace HaNguyenGiaMinh_4890.Controllers
{
    public class StudentController : Controller
    {
        private static readonly List<StudentRegisterVM> _dsDangKy = new();

        [HttpGet]
        public IActionResult Index()
        {
            return View(new StudentRegisterVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ShowKQ(StudentRegisterVM model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            _dsDangKy.Add(model);

            ViewBag.ThongKe = BuildThongKe();
            return View(model);
        }

        // Trang menu: SV đã đăng ký (thống kê)
        [HttpGet]
        public IActionResult Stats()
        {
            ViewBag.ThongKe = BuildThongKe();
            return View();
        }

        private List<ThongKeCN> BuildThongKe()
        {
            return Enum.GetValues(typeof(ChuyenNganh))
                .Cast<ChuyenNganh>()
                .Select(cn => new ThongKeCN
                {
                    ChuyenNganh = cn,
                    SoLuong = _dsDangKy.Count(s => s.ChuyenNganh == cn)
                })
                .ToList();
        }
    }
}
