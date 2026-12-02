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
    public class LavagemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LavagemController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Lavagem
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Lavagem.Include(l => l.TipoLavagem).Include(l => l.Veiculo);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Lavagem/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null || _context.Lavagem == null)
            {
                return NotFound();
            }

            var lavagem = await _context.Lavagem
                .Include(l => l.TipoLavagem)
                .Include(l => l.Veiculo)
                .FirstOrDefaultAsync(m => m.LavagemId == id);
            if (lavagem == null)
            {
                return NotFound();
            }

            return View(lavagem);
        }

        // GET: Lavagem/Create
        public IActionResult Create()
        {
            ViewData["TipoLavagemId"] = new SelectList(_context.TipoLavagem, "TipoLavagemId", "DescTipoLav");
            ViewData["VeiculoId"] = new SelectList(_context.Veiculo, "VeiculoId", "CodCarro");
            return View();
        }

        // POST: Lavagem/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LavagemId,DataLavagem,VeiculoId,TipoLavagemId")] Lavagem lavagem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lavagem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TipoLavagemId"] = new SelectList(_context.TipoLavagem, "TipoLavagemId", "DescTipoLav", lavagem.TipoLavagemId);
            ViewData["VeiculoId"] = new SelectList(_context.Veiculo, "VeiculoId", "CodCarro", lavagem.VeiculoId);
            return View(lavagem);
        }

        // GET: Lavagem/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null || _context.Lavagem == null)
            {
                return NotFound();
            }

            var lavagem = await _context.Lavagem.FindAsync(id);
            if (lavagem == null)
            {
                return NotFound();
            }
            ViewData["TipoLavagemId"] = new SelectList(_context.TipoLavagem, "TipoLavagemId", "DescTipoLav", lavagem.TipoLavagemId);
            ViewData["VeiculoId"] = new SelectList(_context.Veiculo, "VeiculoId", "CodCarro", lavagem.VeiculoId);
            return View(lavagem);
        }

        // POST: Lavagem/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("LavagemId,DataLavagem,VeiculoId,TipoLavagemId")] Lavagem lavagem)
        {
            if (id != lavagem.LavagemId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lavagem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LavagemExists(lavagem.LavagemId))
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
            ViewData["TipoLavagemId"] = new SelectList(_context.TipoLavagem, "TipoLavagemId", "DescTipoLav", lavagem.TipoLavagemId);
            ViewData["VeiculoId"] = new SelectList(_context.Veiculo, "VeiculoId", "CodCarro", lavagem.VeiculoId);
            return View(lavagem);
        }

        // GET: Lavagem/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null || _context.Lavagem == null)
            {
                return NotFound();
            }

            var lavagem = await _context.Lavagem
                .Include(l => l.TipoLavagem)
                .Include(l => l.Veiculo)
                .FirstOrDefaultAsync(m => m.LavagemId == id);
            if (lavagem == null)
            {
                return NotFound();
            }

            return View(lavagem);
        }

        // POST: Lavagem/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            if (_context.Lavagem == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Lavagem'  is null.");
            }
            var lavagem = await _context.Lavagem.FindAsync(id);
            if (lavagem != null)
            {
                _context.Lavagem.Remove(lavagem);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LavagemExists(long id)
        {
          return (_context.Lavagem?.Any(e => e.LavagemId == id)).GetValueOrDefault();
        }
    }
}
