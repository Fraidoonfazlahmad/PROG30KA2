
// FRAIDOON FAZLAHMAD 991690488 PROG30000

using Prog30kA2.Models;

namespace BookManagementApp.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync(string? sortBy = null)
        {
            var books = await _repository.GetAllBooksAsync();

            return sortBy?.ToLower() switch
            {
                "title" => books.OrderBy(b => b.Title),
                "price" => books.OrderBy(b => b.DisplayPrice),
                _ => books.OrderBy(b => b.Id) // Default sort by ID
            };
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _repository.GetBookByIdAsync(id);
        }

        public async Task AddBookAsync(Book book)
        {
            await _repository.AddBookAsync(book);
        }

        public async Task UpdateBookAsync(Book book)
        {
            await _repository.UpdateBookAsync(book);
        }

        public async Task DeleteBookAsync(int id)
        {
            await _repository.DeleteBookAsync(id);
        }

        public async Task<bool> BookExistsAsync(int id)
        {
            return await _repository.BookExistsAsync(id);
        }
    }
}