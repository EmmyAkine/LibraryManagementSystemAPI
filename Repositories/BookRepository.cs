using LibraryManagementSystemAPI.Data;
using LibraryManagementSystemAPI.Models;
using LibraryManagementSystemAPI.Repositories.Interface;

namespace LibraryManagementSystemAPI.Repositories {
    public class BookRepository : IBookRepository {

        private readonly LibraryDbContext _dbContext;

        public BookRepository(LibraryDbContext dbContext) {
            _dbContext = dbContext;
        }
        public async Task AddBookAsync(Book book) {
            await _dbContext.Books.AddAsync(book);
            await _dbContext.SaveChangesAsync();
        }

        public bool Delete(int id) {
            var book = _dbContext.Books.FirstOrDefault(b => b.Id == id);
            if (book == null) {
                return false;
            }
            _dbContext.Books.Remove(book);
            _dbContext.SaveChanges();
            return true;

        }

        public IEnumerable<Book> GetAll() => [.. _dbContext.Books];

        public Book? GetById(int id) => _dbContext.Books.FirstOrDefault(b => b.Id == id);


        public async Task UpdateAsync() {
            await _dbContext.SaveChangesAsync();
        }
    }
}
