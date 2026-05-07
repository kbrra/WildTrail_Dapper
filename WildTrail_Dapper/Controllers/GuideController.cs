using Microsoft.AspNetCore.Mvc;
using WildTrail_Dapper.Models.Entities;
using WildTrail_Dapper.Repositories.Interfaces;

namespace WildTrail_Dapper.Controllers
{
    public class GuideController : Controller
    {
        private readonly IGuideRepository _repo;
        public GuideController(IGuideRepository repo) => _repo = repo;

        public async Task<IActionResult> Index()
        {
            var data = await _repo.GetAllAsync();
            return View(data);
        }

        public IActionResult Create() => View(new Guide());

        [HttpPost]
        public async Task<IActionResult> Create(Guide model)
        {
            await _repo.AddAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guide model)
        {
            await _repo.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}