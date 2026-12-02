using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LavoCar.Models;
using PROJETOAutoLavagem.Data;

namespace PROJETOAutoLavagem.Controllers
{
    public class TipoLavagemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TipoLavagemController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TipoLavagem
        public async Task<IActionResult> Index()
        {
              return _context.TipoLavagem != null ? 
                          View(await _context.TipoLavagem.ToListAsync()) :
                          Problem("Entity set 'ApplicationDbContext.TipoLavagem'  is null.");
        }

        // GET: TipoLavagem/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null || _context.TipoLavagem == null)
            {
                return NotFound();
            }

            var tipoLavagem = await _context.TipoLavagem
                .FirstOrDefaultAsync(m => m.TipoLavagemId == id);
            if (tipoLavagem == null)
            {
                return NotFound();
            }

            return View(tipoLavagem);
        }

        // GET: TipoLavagem/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipoLavagem/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TipoLavagemId,DescTipoLav,ValorLav")] TipoLavagem tipoLavagem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipoLavagem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipoLavagem);
        }

        // GET: TipoLavagem/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null || _context.TipoLavagem == null)
            {
                return NotFound();
            }

            var tipoLavagem = await _context.TipoLavagem.FindAsync(id);
            if (tipoLavagem == null)
            {
                return NotFound();
            }
            return View(tipoLavagem);
        }

        // POST: TipoLavagem/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("TipoLavagemId,DescTipoLav,ValorLav")] TipoLavagem tipoLavagem)
        {
            if (id != tipoLavagem.TipoLavagemId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoLavagem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoLavagemExists(tipoLavagem.TipoLavagemId))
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
            return View(tipoLavagem);
        }

        // GET: TipoLavagem/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null || _context.TipoLavagem == null)
            {
                return NotFound();
            }

            var tipoLavagem = await _context.TipoLavagem
                .FirstOrDefaultAsync(m => m.TipoLavagemId == id);
            if (tipoLavagem == null)
            {
                return NotFound();
            }

            return View(tipoLavagem);
        }

        // POST: TipoLavagem/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            if (_context.TipoLavagem == null)
            {
                return Problem("Entity set 'ApplicationDbContext.TipoLavagem'  is null.");
            }
            var tipoLavagem = await _context.TipoLavagem.FindAsync(id);
            if (tipoLavagem != null)
            {
                _context.TipoLavagem.Remove(tipoLavagem);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TipoLavagemExists(long id)
        {
          return (_context.TipoLavagem?.Any(e => e.TipoLavagemId == id)).GetValueOrDefault();
        }
    }
}
