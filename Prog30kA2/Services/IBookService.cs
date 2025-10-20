// FRAIDOON FAZLAHMAD 991690488 PROG30000

using Prog30kA2.Models;

public interface IBookService
{ 
        Task<IEnumerable<Book>> GetAllBooksAsync(string? sortBy = null); 
        Task<Book?> GetBookByIdAsync(int id);
        Task AddBookAsync(Book book);
        Task UpdateBookAsync(Book book);
        Task DeleteBookAsync(int id); 
        Task<bool> BookExistsAsync(int id);
}
