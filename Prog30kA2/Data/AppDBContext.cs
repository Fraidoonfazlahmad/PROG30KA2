using Microsoft.EntityFrameworkCore;
using Prog30kA2.Models;

namespace Prog30kA2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
    }
}
