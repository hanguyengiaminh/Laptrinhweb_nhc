using ASM5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ASM5.Controllers
{
    public class HomeController : Controller
    {
        private readonly ASM5Context _context;

        public HomeController(ASM5Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var allCars = await BuildAllCarsQuery()
                .OrderBy(c => c.Price)
                .ToListAsync();

            return View(allCars);
        }

        [HttpGet]
        public async Task<IActionResult> Search(CarSearchViewModel filter)
        {
            ViewData["BranchId"] = new SelectList(_context.Branches.OrderBy(b => b.Name), "Id", "Name", filter.BranchId);

            var query = BuildAllCarsQuery();

            if (filter.BranchId.HasValue)
            {
                query = query.Where(c => c.BranchId == filter.BranchId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.VehicleType))
            {
                query = query.Where(c => c.VehicleType == filter.VehicleType);
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(c => c.Price >= filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(c => c.Price <= filter.MaxPrice.Value);
            }

            filter.Results = await query.OrderBy(c => c.Price).ToListAsync();
            filter.HasSearched = filter.BranchId.HasValue
                || !string.IsNullOrWhiteSpace(filter.VehicleType)
                || filter.MinPrice.HasValue
                || filter.MaxPrice.HasValue;

            return View(filter);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private IQueryable<AllCarItemViewModel> BuildAllCarsQuery()
        {
            var gasCars = _context.GasCars
                .Include(g => g.Branch)
                .Select(g => new AllCarItemViewModel
                {
                    Id = g.Id,
                    Model = g.Model,
                    BranchId = g.BranchId,
                    BranchName = g.Branch != null ? g.Branch.Name : string.Empty,
                    Price = g.Price,
                    ImageUrl = g.ImageUrl,
                    VehicleType = "GasCar"
                });

            var electricCars = _context.ElectricCars
                .Include(e => e.Branch)
                .Select(e => new AllCarItemViewModel
                {
                    Id = e.Id,
                    Model = e.Model,
                    BranchId = e.BranchId,
                    BranchName = e.Branch != null ? e.Branch.Name : string.Empty,
                    Price = e.Price,
                    ImageUrl = e.ImageUrl,
                    VehicleType = "ElectricCar"
                });

            return gasCars.Concat(electricCars);
        }
    }
}
