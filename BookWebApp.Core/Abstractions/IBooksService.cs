using BookWebApp.Core.Models;

namespace BookWebApp.Core.Abstractions
{
    public interface IBooksService
    {
        Task<Guid> CreateBook(Book book);
        Task<Guid> DeleteBook(Guid id);
        Task<List<Book>> GetAllBooks();
        Task<Guid> UpdateBook(Guid id, string title, string desc, string author, string cover_url);
    }
}