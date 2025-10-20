using Microsoft.EntityFrameworkCore;
using Prog30kA2.Models;

namespace Prog30kA2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision for Price
            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasPrecision(18, 2);

            // Seed initial data (optional)
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Fiction",
                    Price = 12.99m, IsPremium = false
                },
                new Book
                {
                    Id = 2, Title = "Clean Code", Author = "Robert C. Martin", Genre = "Technology", Price = 45.00m,
                    IsPremium = true
                },
                new Book
                {
                    Id = 3, Title = "1984", Author = "George Orwell", Genre = "Dystopian", Price = 14.99m,
                    IsPremium = false
                }
            );
        }
    }
}
