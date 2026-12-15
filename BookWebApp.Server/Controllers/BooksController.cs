using BookWebApp.Application.Services;
using BookWebApp.Core.Abstractions;
using BookWebApp.Core.Models;
using BookWebApp.Server.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BookWebApp.Server.Controllers
{
    [ApiController]
    [Route("api/{controller}")]
    public class BooksController : ControllerBase
    {
        private readonly IBooksService _booksService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BooksController(IBooksService booksService, IWebHostEnvironment webHostEnvironment)
        {
            _booksService = booksService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<ActionResult<List<BooksResponse>>> GetBooks()
        {
            var books = await _booksService.GetAllBooks();

            var response = books.Select(b => new BooksResponse(
                b.Id,
                b.Title,
                b.Description,
                b.Author,
                b.CoverImageUrl
                ));

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateBook([FromForm] BooksRequest request)
        {
            Guid new_book_id = Guid.NewGuid();
            string CoverImageUrl = "blank_book_cover.jpg";

            if (request.CoverImageFile != null)
            {
                CoverImageUrl = new_book_id.ToString() + "_" + request.CoverImageFile.FileName;

                string folder = "D:/PetProjects/BookWebApp/BookWebApp/bookwebapp.client/images/books/";
                folder += CoverImageUrl;
                //string serverFolder = Path.Combine(_webHostEnvironment.WebRootPath, folder);

                await request.CoverImageFile.CopyToAsync(new FileStream(folder, FileMode.Create));
            }

            var (book, error) = Book.Create(
                new_book_id,
                request.Title,
                request.Description,
                request.Author,
                CoverImageUrl);

            if (!string.IsNullOrEmpty(error))
            {
                return BadRequest(error);
            }

            var book_id = await _booksService.CreateBook(book);

            return Ok(book_id);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Guid>> UpdateBook(Guid id, [FromBody] BooksRequest request)
        {
            string CoverImageUrl = "blank_book_cover.jpg";

            if (request.CoverImageFile != null)
            {
                CoverImageUrl = id.ToString() + "_" + request.CoverImageFile.FileName;
            }

            var book_id = await _booksService.UpdateBook(id,
                request.Title,
                request.Description,
                request.Author,
                CoverImageUrl);

            return Ok(book_id);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Guid>> DeleteBook(Guid id)
        {
            return Ok(await _booksService.DeleteBook(id));
        }
    }
}
