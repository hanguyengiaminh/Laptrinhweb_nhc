using ASM5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASM5.Controllers
{
    public class CarsController : Controller
    {
        private readonly ASM5Context _context;

        public CarsController(ASM5Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create(string? type)
        {
            var vm = new CarCreateViewModel();
            if (!string.IsNullOrWhiteSpace(type))
            {
                vm.VehicleType = type;
            }

            BindBranches(vm.BranchId);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarCreateViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Model))
            {
                ModelState.AddModelError(nameof(vm.Model), "Tên xe là bắt buộc.");
            }

            if (vm.Price <= 0)
            {
                ModelState.AddModelError(nameof(vm.Price), "Giá phải lớn hơn 0.");
            }

            if (vm.VehicleType == "ElectricCar")
            {
                if (!vm.Battery.HasValue || vm.Battery <= 0)
                {
                    ModelState.AddModelError(nameof(vm.Battery), "Dung lượng pin là bắt buộc.");
                }

                if (!vm.RangeKm.HasValue || vm.RangeKm <= 0)
                {
                    ModelState.AddModelError(nameof(vm.RangeKm), "Quãng đường tối đa là bắt buộc.");
                }
            }
            else
            {
                if (!vm.FuelEff.HasValue || vm.FuelEff <= 0)
                {
                    ModelState.AddModelError(nameof(vm.FuelEff), "Hiệu suất nhiên liệu là bắt buộc.");
                }
            }

            if (!ModelState.IsValid)
            {
                BindBranches(vm.BranchId);
                return View(vm);
            }

            if (vm.VehicleType == "ElectricCar")
            {
                var electricCar = new ElectricCar
                {
                    Model = vm.Model,
                    BranchId = vm.BranchId,
                    Price = vm.Price,
                    ImageUrl = vm.ImageUrl,
                    Battery = vm.Battery ?? 0,
                    RangeKm = vm.RangeKm ?? 0
                };

                _context.ElectricCars.Add(electricCar);
            }
            else
            {
                var gasCar = new GasCar
                {
                    Model = vm.Model,
                    BranchId = vm.BranchId,
                    Price = vm.Price,
                    ImageUrl = vm.ImageUrl,
                    FuelEff = vm.FuelEff ?? 0
                };

                _context.GasCars.Add(gasCar);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }

        private void BindBranches(int selectedId)
        {
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name", selectedId);
        }
    }
}
