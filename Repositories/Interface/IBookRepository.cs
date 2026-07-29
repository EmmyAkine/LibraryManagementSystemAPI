using LibraryManagementSystemAPI.Models;

namespace LibraryManagementSystemAPI.Repositories.Interface {
    public interface IBookRepository {
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        Task AddBookAsync(Book book);
        Task UpdateAsync();
        bool Delete(int id);
    }
}
