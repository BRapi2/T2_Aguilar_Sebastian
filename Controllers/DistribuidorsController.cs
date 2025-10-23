using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using T2_Aguilar_Sebastian.Data;
using T2_Aguilar_Sebastian.Models;

namespace T2_Aguilar_Sebastian.Controllers
{
    public class DistribuidorsController : Controller
    {
        private readonly AppDbContext _context;

        public DistribuidorsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Distribuidors
        public async Task<IActionResult> Index()
        {
              return _context.Distribuidores != null ? 
                          View(await _context.Distribuidores.ToListAsync()) :
                          Problem("Entity set 'AppDbContext.Distribuidores'  is null.");
        }

        // GET: Distribuidors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Distribuidores == null)
            {
                return NotFound();
            }

            var distribuidor = await _context.Distribuidores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (distribuidor == null)
            {
                return NotFound();
            }

            return View(distribuidor);
        }

        // GET: Distribuidors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Distribuidors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NombreDistribuidor,RazonSocial,Telefono,AnioInicioOperacion,Contacto")] Distribuidor distribuidor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(distribuidor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(distribuidor);
        }

        // GET: Distribuidors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Distribuidores == null)
            {
                return NotFound();
            }

            var distribuidor = await _context.Distribuidores.FindAsync(id);
            if (distribuidor == null)
            {
                return NotFound();
            }
            return View(distribuidor);
        }

        // POST: Distribuidors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombreDistribuidor,RazonSocial,Telefono,AnioInicioOperacion,Contacto")] Distribuidor distribuidor)
        {
            if (id != distribuidor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(distribuidor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DistribuidorExists(distribuidor.Id))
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
            return View(distribuidor);
        }

        // GET: Distribuidors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Distribuidores == null)
            {
                return NotFound();
            }

            var distribuidor = await _context.Distribuidores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (distribuidor == null)
            {
                return NotFound();
            }

            return View(distribuidor);
        }

        // POST: Distribuidors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Distribuidores == null)
            {
                return Problem("Entity set 'AppDbContext.Distribuidores'  is null.");
            }
            var distribuidor = await _context.Distribuidores.FindAsync(id);
            if (distribuidor != null)
            {
                _context.Distribuidores.Remove(distribuidor);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DistribuidorExists(int id)
        {
          return (_context.Distribuidores?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
