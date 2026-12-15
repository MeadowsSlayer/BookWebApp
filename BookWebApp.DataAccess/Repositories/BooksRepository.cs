using BookWebApp.Core.Models;
using BookWebApp.Core.Abstractions;
using BookWebApp.DataAccess;
using BookWebApp.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookWebApp.DataAccess.Repositories
{
    public class BooksRepository : IBooksRepository
    {
        private readonly BookDBContext _dbContext;

        public BooksRepository(BookDBContext context)
        {
            _dbContext = context;
        }

        public async Task<List<Book>> Get()
        {
            var bookEntities = await _dbContext.Books.AsNoTracking().ToListAsync();

            var books = bookEntities
                .Select(b => Book.Create(b.Id, b.Title, b.Description, b.Author, b.CoverImageUrl).book)
                .ToList();

            return books;
        }

        public async Task<Guid> Create(Book book)
        {
            var bookEntity = new BookEntity
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                Author = book.Author,
                CoverImageUrl = book.CoverImageUrl
            };

            await _dbContext.Books.AddAsync(bookEntity);
            await _dbContext.SaveChangesAsync();

            return bookEntity.Id;
        }

        public async Task<Guid> Update(Guid id, string title, string desc, string author, string cover_url)
        {
            await _dbContext.Books
                .Where(b => b.Id == id)
                .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.Title, b => title)
                .SetProperty(b => b.Description, b => desc)
                .SetProperty(b => b.Author, b => author)
                .SetProperty(b => b.CoverImageUrl, b => cover_url));

            return id;
        }

        public async Task<Guid> Delete(Guid id)
        {
            await _dbContext.Books
                .Where(b => b.Id == id)
                .ExecuteDeleteAsync();

            return id;
        }
    }
}
