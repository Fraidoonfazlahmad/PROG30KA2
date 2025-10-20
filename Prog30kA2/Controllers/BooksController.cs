using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Prog30kA2.Models;
using Prog30kA2.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookService _service;
        public BooksController(BookService service) => _service = service;

        // List all books with optional sorting
        public IActionResult Index(string sortBy) => View(_service.GetAll(sortBy).Result);

        // Show create form
        public IActionResult Create() => View();

        // Handle create post
        [HttpPost]
        public IActionResult Create(Book b)
        {
            _service.Add(b).Wait();
            return RedirectToAction(nameof(Index));
        }

        // Show edit form
        public IActionResult Edit(int id) => View(_service.Get(id).Result);

        // Handle edit post
        [HttpPost]
        public IActionResult Edit(Book b)
        {
            _service.Update(b).Wait();
            return RedirectToAction(nameof(Index));
        }

        // Show delete confirmation
        public IActionResult Delete(int id) => View(_service.Get(id).Result);

        // Handle delete post
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id).Wait();
            return RedirectToAction(nameof(Index));
        }
    }
}
