using LibraryManagementSystemAPI.DTO;
using LibraryManagementSystemAPI.Models;
using LibraryManagementSystemAPI.Repositories.Interface;

namespace LibraryManagementSystemAPI.Services.Interface {
    public class BookServices : IBookServices {
        private readonly IBookRepository _bookRepo;
        public BookServices(IBookRepository repository) {
            _bookRepo = repository;
        }

        public Result GetAll() {
            var books = _bookRepo.GetAll().ToList();
            if (books.Count <= 0) {
                return Result.Failure(ErrorType.NoContent);
            }
            return Result.Success(details: books);
        }

        public Result GetById(int id) {
            var book = _bookRepo.GetById(id);
            if (book == null) {
                return Result.Failure(ErrorType.NotFound);
            }
            return Result.Success(details: book);
        }

        public Result GetTopBorrowed() {
            var topBorrowed = _bookRepo.GetAll().OrderByDescending(b => b.TimesBorrowed).Take(3);
            return Result.Success(details: topBorrowed);
        }

        public async Task<Result> GetExernalDetails(int id) {
            var book = _bookRepo.GetById(id);
            if (book == null) {
                return Result.Failure(ErrorType.NotFound);
            }
            await Task.Delay(5000); //Simulating fetching data
            return Result.Success(details: new {
                note = "This is placeholder data returned by a simulated external API. The values below are for demonstration purposes only and do not necessarily represent the requested book.",

                summary = "A practical guide to writing cleaner, more maintainable software.",
                averageRating = 4.7,
                reviewCount = 18543,
                genres = new[]
                {
                    "Programming",
                    "Software Engineering"
                },
                publishedYear = 2008,
                publisher = "Prentice Hall",
                language = "English",
                pageCount = 464,
                coverImageUrl = "https://example.com/books/placeholder-cover.jpg",
                awards = new[]
                {
                    "Example Award"
                },
                availability = "Available from external catalogue"
            });
        }

        public Result GetGroupedByAuthor() {
            var books = _bookRepo.GetAll().ToList();
            var groupedBooks = books.SelectMany(b => b.Author.Split(',', StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries),
                (book, author) => new {author, book}).GroupBy(b => b.author);

            if (!groupedBooks.Any()) {
                return Result.Failure(ErrorType.NoContent);
            }
            return Result.Success(details: groupedBooks);
        }

        public async Task<Result> UploadBook(UploadBookDto dto) {
            if (dto == null) {
                return Result.Failure(ErrorType.BadRequest);
            }
            var book = new Book {
                Title = dto.Title,
                Author = dto.Author,
                ISBN = dto.ISBN,
                CopiesAvailable = dto.CopiesAvailable
            };

            await _bookRepo.AddBookAsync(book);
            return Result.Success("Book successfully uploaded", details: book);

        }

        public async Task<Result> UpdateBook(int id, UpdateBookDto dto) {
            if (dto == null) {
                return Result.Failure(ErrorType.BadRequest);
            }
            var book = _bookRepo.GetById(id);
            if (book == null) {
                return Result.Failure(ErrorType.NotFound);
            }

            book.Title = !string.IsNullOrWhiteSpace(dto.Title) ? dto.Title : book.Title;
            book.Author = !string.IsNullOrWhiteSpace(dto.Author) ? dto.Author : book.Author;
            book.ISBN = !string.IsNullOrWhiteSpace(dto.ISBN) ? dto.ISBN : book.ISBN;
            book.CopiesAvailable = dto.CopiesAvailable;
            book.TimesBorrowed = dto.TimesBorrowed;

            await _bookRepo.UpdateAsync();
            return Result.Success(message: $"Book {book.Id} Successfully updated", details: book);

        }

        public Result DeleteBook(int id) {
            var isDeleted = _bookRepo.Delete(id);
            if (!isDeleted) {
                return Result.Failure(ErrorType.NotFound);
            }
            return Result.Success(message: "Book {id = " + id + "} successfully deleted");
        }
    }
}
