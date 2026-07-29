using LibraryManagementSystemAPI.DTO;
using LibraryManagementSystemAPI.Models;
using LibraryManagementSystemAPI.Services;
using LibraryManagementSystemAPI.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemAPI.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BooksController : ControllerBase {
        private readonly IBookServices _bookServices;

        public BooksController(IBookServices bookServices) {
            _bookServices = bookServices;
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin, User")]
        public IActionResult GetAllBooks() {
            var booksReq = _bookServices.GetAll();
            if (booksReq.IsSuccess) {
                return Ok(booksReq.Data);
            }

            return booksReq.ErrorType switch {
                ErrorType.NoContent => NoContent(),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "Unhandled Service Exception")
            };

        }

        [HttpGet("books-grouped-by-author")]
        [Authorize(Roles = "Admin, User")]
        public IActionResult GetBooksGroupedByAuthor() {
            var booksReq = _bookServices.GetGroupedByAuthor();
            if (!booksReq.IsSuccess && booksReq.ErrorType == ErrorType.NoContent) {
                return NoContent();
            }
            //var books = (IEnumerable<IGrouping<string, Book>>?)booksReq.Data;
            return Ok(booksReq.Data);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin, User")]
        public IActionResult GetBookById(int id) {
            var book = _bookServices.GetById(id);
            if (!book.IsSuccess && book.ErrorType == ErrorType.NotFound) {
                return NotFound();
            }
            return Ok(book.Data);
        }

        [HttpGet("top-borrowed")]
        [Authorize(Roles = "Admin, User")]
        public IActionResult GetTopBorrowed() {
            var book = _bookServices.GetTopBorrowed();
            return Ok(book.Data);
        }

        [HttpGet("{id}/external-details")]
        [Authorize(Roles = "Admin, User")]
        public async Task<IActionResult> GetExternalDetails(int id) {
            var details = await _bookServices.GetExernalDetails(id);
            if (details.IsSuccess) {
                return Ok(details.Data);
            }
            return details.ErrorType switch {
                ErrorType.NotFound => NotFound(),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "Unhandled service exeception")
            };
        }

        [HttpPost("upload")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UploadBook(UploadBookDto dto) {
            var upReq = await _bookServices.UploadBook(dto);
            if (upReq.IsSuccess) {
                var book = (Book?)upReq.Data;
                return CreatedAtAction(nameof(GetBookById), new { id = book?.Id }, new { upReq.SuccessMessage, book });
            }

            return upReq.ErrorType switch { 
                ErrorType.BadRequest => BadRequest(),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "Unhandled service exeception")
            };
        }

        [HttpPost("update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBook(int id, UpdateBookDto dto) {
            var upReq = await _bookServices.UpdateBook(id, dto);
            if (upReq.IsSuccess) {
                return Ok(upReq);
            }

            return upReq.ErrorType switch {
                ErrorType.BadRequest => BadRequest(),
                ErrorType.NotFound => NotFound(),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "Unhandled service exeception")
            };
        }


        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteBook(int id) {
            var delReq = _bookServices.DeleteBook(id);
            if (delReq.IsSuccess) {
                return Ok(delReq.SuccessMessage);
            }

            return delReq.ErrorType switch {
                ErrorType.NotFound => NotFound(),
                _ => StatusCode(StatusCodes.Status500InternalServerError, "Unhandled service exeception")
            };
        }

    }
}
