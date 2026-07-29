using LibraryManagementSystemAPI.DTO;

namespace LibraryManagementSystemAPI.Services.Interface {
    public interface IBookServices {
        Result GetAll();
        Result GetById(int id);
        Result GetTopBorrowed();
        Task<Result> GetExernalDetails(int id);
        Result GetGroupedByAuthor();
        Task<Result> UploadBook(UploadBookDto dto);
        Task<Result> UpdateBook(int id, UpdateBookDto dto);
        Result DeleteBook(int id);

    }
}
