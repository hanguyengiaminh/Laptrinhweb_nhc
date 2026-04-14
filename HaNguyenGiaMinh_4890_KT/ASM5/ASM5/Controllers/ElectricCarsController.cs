using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASM5.Models;

namespace ASM5.Controllers
{
    public class ElectricCarsController : Controller
    {
        private readonly ASM5Context _context;

        public ElectricCarsController(ASM5Context context)
        {
            _context = context;
        }

        // GET: ElectricCars
        public async Task<IActionResult> Index()
        {
            var aSM5Context = _context.ElectricCars.Include(e => e.Branch);
            return View(await aSM5Context.ToListAsync());
        }

        // GET: ElectricCars/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var electricCar = await _context.ElectricCars
                .Include(e => e.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (electricCar == null)
            {
                return NotFound();
            }

            return View(electricCar);
        }

        // GET: ElectricCars/Create
        public IActionResult Create()
        {
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Country");
            return View();
        }

        // POST: ElectricCars/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Battery,RangeKm,Model,BranchId,Price,ImageUrl")] ElectricCar electricCar)
        {
            if (ModelState.IsValid)
            {
                _context.Add(electricCar);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Country", electricCar.BranchId);
            return View(electricCar);
        }

        // GET: ElectricCars/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var electricCar = await _context.ElectricCars.FindAsync(id);
            if (electricCar == null)
            {
                return NotFound();
            }
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Country", electricCar.BranchId);
            return View(electricCar);
        }

        // POST: ElectricCars/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Battery,RangeKm,Model,BranchId,Price,ImageUrl")] ElectricCar electricCar)
        {
            if (id != electricCar.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(electricCar);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ElectricCarExists(electricCar.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Country", electricCar.BranchId);
            return View(electricCar);
        }

        // GET: ElectricCars/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var electricCar = await _context.ElectricCars
                .Include(e => e.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (electricCar == null)
            {
                return NotFound();
            }

            return View(electricCar);
        }

        // POST: ElectricCars/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var electricCar = await _context.ElectricCars.FindAsync(id);
            if (electricCar != null)
            {
                _context.ElectricCars.Remove(electricCar);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ElectricCarExists(int id)
        {
            return _context.ElectricCars.Any(e => e.Id == id);
        }
    }
}
