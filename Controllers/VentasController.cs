using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CRUDCLIENTES.Data;
using CRUDCLIENTES.Models;

namespace CRUDCLIENTES.Controllers
{
    public class VentasController : Controller
    {
        private readonly AplicationDbContext _context;

        public VentasController(AplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ventas
        public async Task<IActionResult> Index()
        {
            var aplicationDbContext = _context.Ventas.Include(e => e.Carros).Include(e => e.Clientes);
            return View(await _context.Ventas.ToListAsync());
        }

        // GET: Ventas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventas = await _context.Ventas
                .Include(e => e.Carros)
                .Include(e => e.Clientes)
                .FirstOrDefaultAsync(m => m.IdVenta == id);
            if (ventas == null)
            {
                return NotFound();
            }

            return View(ventas);
        }

        // GET: Ventas/Create
        public IActionResult Create()
        {
            ViewData["Placa"] = new SelectList(_context.Carros, "Placa", "Marca");
            ViewData["Documento"] = new SelectList(_context.Clientes, "Documento", "Nombre");
            return View();

        }

        // POST: Ventas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdVenta,Placa,Documento,FechaVenta,Monto")] Ventas ventas)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ventas);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Placa"] = new SelectList(_context.Carros, "Placa", "Marca");
            ViewData["Documento"] = new SelectList(_context.Clientes, "Documento", "Nombre");
            return View(ventas);
        }

        // GET: Ventas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventas = await _context.Ventas.FindAsync(id);
            if (ventas == null)
            {
                return NotFound();
            }
            ViewData["Placa"] = new SelectList(_context.Carros, "Placa", "Marca");
            ViewData["Documento"] = new SelectList(_context.Clientes, "Documento", "Nombre");
            return View(ventas);
        }

        // POST: Ventas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdVenta,Placa,Documento,FechaVenta,Monto")] Ventas ventas)
        {
            if (id != ventas.IdVenta)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ventas);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VentasExists(ventas.IdVenta))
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
            ViewData["Placa"] = new SelectList(_context.Carros, "Placa", "Marca");
            ViewData["Documento"] = new SelectList(_context.Clientes, "Documento", "Nombre");
            return View(ventas);
        }

        // GET: Ventas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventas = await _context.Ventas
                .FirstOrDefaultAsync(m => m.IdVenta == id);
            if (ventas == null)
            {
                return NotFound();
            }
            ViewData["Placa"] = new SelectList(_context.Carros, "Placa", "Marca");
            ViewData["Documento"] = new SelectList(_context.Clientes, "Documento", "Nombre");
            return View(ventas);
        }

        // POST: Ventas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ventas = await _context.Ventas.FindAsync(id);
            if (ventas != null)
            {
                _context.Ventas.Remove(ventas);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VentasExists(int id)
        {
            return _context.Ventas.Any(e => e.IdVenta == id);
        }
    }
}
