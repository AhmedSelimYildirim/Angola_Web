using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Angola_Web.Data;
using Angola_Web.Models;
using Microsoft.AspNetCore.Authorization; // 1. KİLİT KÜTÜPHANESİ

namespace Angola_Web.Controllers
{
    [Authorize] // 2. KİLİT BURAYA TAKILDI! (Giriş yapmayan giremez)
    public class TuristikYerlerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TuristikYerlerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TuristikYerler
        public async Task<IActionResult> Index()
        {
            return View(await _context.TuristikYerler.ToListAsync());
        }

        // GET: TuristikYerler/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turistikYer = await _context.TuristikYerler
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turistikYer == null)
            {
                return NotFound();
            }

            return View(turistikYer);
        }

        // GET: TuristikYerler/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TuristikYerler/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Baslik,Aciklama,ResimYolu,Tarihce")] TuristikYer turistikYer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(turistikYer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(turistikYer);
        }

        // GET: TuristikYerler/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turistikYer = await _context.TuristikYerler.FindAsync(id);
            if (turistikYer == null)
            {
                return NotFound();
            }
            return View(turistikYer);
        }

        // POST: TuristikYerler/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Baslik,Aciklama,ResimYolu,Tarihce")] TuristikYer turistikYer)
        {
            if (id != turistikYer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(turistikYer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TuristikYerExists(turistikYer.Id))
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
            return View(turistikYer);
        }

        // GET: TuristikYerler/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turistikYer = await _context.TuristikYerler
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turistikYer == null)
            {
                return NotFound();
            }

            return View(turistikYer);
        }

        // POST: TuristikYerler/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var turistikYer = await _context.TuristikYerler.FindAsync(id);
            if (turistikYer != null)
            {
                _context.TuristikYerler.Remove(turistikYer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TuristikYerExists(int id)
        {
            return _context.TuristikYerler.Any(e => e.Id == id);
        }
    }
}