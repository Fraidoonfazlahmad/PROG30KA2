using Microsoft.AspNetCore.Mvc;
using Prog30kA2.Models;
using Prog30kA2.Services;

namespace BookApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookService _service;
        public BooksController(BookService service) => _service = service;

        public async Task<IActionResult> Index(string sortBy) => View(await _service.GetAll(sortBy));
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Book b)
        {
            await _service.Add(b);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id) => View(await _service.Get(id));

        [HttpPost]
        public async Task<IActionResult> Edit(Book b)
        {
            await _service.Update(b);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id) => View(await _service.Get(id));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
