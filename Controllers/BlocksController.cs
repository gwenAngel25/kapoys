using AttendanceSystem.Data;
using AttendanceSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Controllers
{
    public class BlocksController : Controller
    {
        private readonly AppDbContext _context;

        public BlocksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Blocks
        public async Task<IActionResult> Index()
        {
            var blocks = await _context.Blocks
                .Include(b => b.Department)
                .Include(b => b.Adviser)
                .OrderBy(b => b.YearLevel)
                .ThenBy(b => b.BlockNumber)
                .ToListAsync();
            return View(blocks);
        }

        // GET: Blocks/Create
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            ViewBag.Teachers = new SelectList(
                _context.Users.Where(u => u.Role == UserRole.Teacher && u.IsActive),
                "Id", "Name");
            return View();
        }

        // POST: Blocks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Block block)
        {
            if (ModelState.IsValid)
            {
                block.CreatedAt = DateTime.Now;
                block.UpdatedAt = DateTime.Now;
                _context.Blocks.Add(block);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Block created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", block.DepartmentId);
            ViewBag.Teachers = new SelectList(
                _context.Users.Where(u => u.Role == UserRole.Teacher && u.IsActive),
                "Id", "Name", block.AdviserUserId);
            return View(block);
        }

        // GET: Blocks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var block = await _context.Blocks.FindAsync(id);
            if (block == null) return NotFound();

            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", block.DepartmentId);
            ViewBag.Teachers = new SelectList(
                _context.Users.Where(u => u.Role == UserRole.Teacher && u.IsActive),
                "Id", "Name", block.AdviserUserId);
            return View(block);
        }

        // POST: Blocks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Block block)
        {
            if (id != block.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    block.UpdatedAt = DateTime.Now;
                    _context.Update(block);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Block updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BlockExists(block.Id))
                        return NotFound();
                    throw;
                }
            }
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", block.DepartmentId);
            ViewBag.Teachers = new SelectList(
                _context.Users.Where(u => u.Role == UserRole.Teacher && u.IsActive),
                "Id", "Name", block.AdviserUserId);
            return View(block);
        }

        // GET: Blocks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var block = await _context.Blocks
                .Include(b => b.Department)
                .Include(b => b.Adviser)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (block == null) return NotFound();

            return View(block);
        }

        // POST: Blocks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var block = await _context.Blocks.FindAsync(id);
            if (block != null)
            {
                _context.Blocks.Remove(block);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Block deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BlockExists(int id)
        {
            return _context.Blocks.Any(e => e.Id == id);
        }
    }
}