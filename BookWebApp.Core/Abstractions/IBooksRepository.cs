using BookWebApp.Core.Models;

namespace BookWebApp.Core.Abstractions
{
    public interface IBooksRepository
    {
        Task<Guid> Create(Book book);
        Task<Guid> Delete(Guid id);
        Task<List<Book>> Get();
        Task<Guid> Update(Guid id, string title, string desc, string author, string cover_url);
    }
}