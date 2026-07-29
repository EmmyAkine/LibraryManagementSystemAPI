using LibraryManagementSystemAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemAPI.Data {
    public class LibraryDbContext : IdentityDbContext {

        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();


        protected override void OnModelCreating(ModelBuilder builder) {
            base.OnModelCreating(builder);
            builder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "The Pragmatic Programmer", Author = "Andrew Hunt, David Thomas", ISBN = "9780135957059", CopiesAvailable = 4, TimesBorrowed = 5 },
                new Book { Id = 2, Title = "Design Patterns", Author = "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides", ISBN = "9780201633610", CopiesAvailable = 5, TimesBorrowed = 2 },
                new Book { Id = 3, Title = "Refactoring", Author = "Martin Fowler", ISBN = "9780134757599", CopiesAvailable = 2, TimesBorrowed = 0 },
                new Book { Id = 4, Title = "Domain-Driven Design", Author = "Eric Evans", ISBN = "9780321125217", CopiesAvailable = 3, TimesBorrowed = 6 },
                new Book { Id = 5, Title = "Head First Design Patterns", Author = "Eric Freeman, Elisabeth Robson", ISBN = "9781492078005", CopiesAvailable = 6, TimesBorrowed = 1 }
            );
        }
    }
}
