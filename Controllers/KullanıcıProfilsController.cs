using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _881sinav.Controllers
{
    public class KullanıcıProfilsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KullanıcıProfilsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: KullanıcıProfils
        public async Task<IActionResult> Index()
        {
            return View(await _context.UserProfiles.ToListAsync());
        }

        // GET: KullanıcıProfils/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kullanıcıProfil = await _context.UserProfiles
                .FirstOrDefaultAsync(m => m.Id == id);
            if (kullanıcıProfil == null)
            {
                return NotFound();
            }

            return View(kullanıcıProfil);
        }

        // GET: KullanıcıProfils/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: KullanıcıProfils/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AdSoyad,Email")] KullanıcıProfil kullanıcıProfil)
        {
            if (ModelState.IsValid)
            {
                _context.Add(kullanıcıProfil);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kullanıcıProfil);
        }

        // GET: KullanıcıProfils/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kullanıcıProfil = await _context.UserProfiles.FindAsync(id);
            if (kullanıcıProfil == null)
            {
                return NotFound();
            }
            return View(kullanıcıProfil);
        }

        // POST: KullanıcıProfils/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AdSoyad,Email")] KullanıcıProfil kullaniciProfil)
        {
            {
                // 🔒 ADMIN KONTROL
                if (!User.Identity.Name.Contains("admin"))
                {
                    return Unauthorized();
                }

                if (id != kullaniciProfil.Id)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    _context.Update(kullaniciProfil);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                return View(kullaniciProfil);
            }
        }

        // GET: KullanıcıProfils/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kullanıcıProfil = await _context.UserProfiles
                .FirstOrDefaultAsync(m => m.Id == id);
            if (kullanıcıProfil == null)
            {
                return NotFound();
            }

            return View(kullanıcıProfil);
        }

        // POST: KullanıcıProfils/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kullanıcıProfil = await _context.UserProfiles.FindAsync(id);
            if (kullanıcıProfil != null)
            {
                _context.UserProfiles.Remove(kullanıcıProfil);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool KullanıcıProfilExists(int id)
        {
            return _context.UserProfiles.Any(e => e.Id == id);
        }
    }
}
