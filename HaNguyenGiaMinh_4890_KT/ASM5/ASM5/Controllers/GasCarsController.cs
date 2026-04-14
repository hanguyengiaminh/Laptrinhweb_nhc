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
    public class GasCarsController : Controller
    {
        private readonly ASM5Context _context;

        public GasCarsController(ASM5Context context)
        {
            _context = context;
        }

        // GET: GasCars
        public async Task<IActionResult> Index()
        {
            var aSM5Context = _context.GasCars.Include(g => g.Branch);
            return View(await aSM5Context.ToListAsync());
        }

        // GET: GasCars/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gasCar = await _context.GasCars
                .Include(g => g.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gasCar == null)
            {
                return NotFound();
            }

            return View(gasCar);
        }

        // GET: GasCars/Create
        public IActionResult Create()
        {
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Country");
            return View();
        }

        // POST: GasCars/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FuelEff,Model,BranchId,Price,ImageUrl")] GasCar gasCar)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gasCar);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Country", gasCar.BranchId);
            return View(gasCar);
        }

        // GET: GasCars/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gasCar = await _context.GasCars.FindAsync(id);
            if (gasCar == null)
            {
                return NotFound();
            }
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Country", gasCar.BranchId);
            return View(gasCar);
        }

        // POST: GasCars/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FuelEff,Model,BranchId,Price,ImageUrl")] GasCar gasCar)
        {
            if (id != gasCar.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gasCar);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GasCarExists(gasCar.Id))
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
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Country", gasCar.BranchId);
            return View(gasCar);
        }

        // GET: GasCars/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gasCar = await _context.GasCars
                .Include(g => g.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gasCar == null)
            {
                return NotFound();
            }

            return View(gasCar);
        }

        // POST: GasCars/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gasCar = await _context.GasCars.FindAsync(id);
            if (gasCar != null)
            {
                _context.GasCars.Remove(gasCar);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GasCarExists(int id)
        {
            return _context.GasCars.Any(e => e.Id == id);
        }
    }
}

