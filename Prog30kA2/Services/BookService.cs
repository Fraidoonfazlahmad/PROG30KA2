using Microsoft.EntityFrameworkCore;
using Prog30kA2.Data;
using Prog30kA2.Models;

namespace Prog30kA2.Services;

public class BookService
{
    private readonly AppDbContext _db;
    public BookService(AppDbContext db) => _db = db;

    public async Task<List<Book>> GetAll(string sortBy)
    {
        var books = await _db.Books.ToListAsync(); // fetch first (SQLite-safe)
        return sortBy switch
        {
            "Title" => books.OrderBy(b => b.Title).ToList(),
            "Price" => books.OrderBy(b => b.Price).ToList(),
            _ => books.OrderBy(b => b.Id).ToList()
        };
    }

    
    public async Task<Book> Get(int id) => await _db.Books.FindAsync(id);
    public async Task Add(Book b) { _db.Books.Add(b); await _db.SaveChangesAsync(); }
    public async Task Update(Book b) { _db.Books.Update(b); await _db.SaveChangesAsync(); }
    public async Task Delete(int id) {
        var b = await _db.Books.FindAsync(id);
        if (b != null) { _db.Books.Remove(b); await _db.SaveChangesAsync(); }
    }
}