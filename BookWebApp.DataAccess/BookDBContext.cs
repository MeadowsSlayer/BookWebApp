using BookWebApp.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookWebApp.DataAccess
{
    public class BookDBContext : DbContext
    {
        public BookDBContext(DbContextOptions<BookDBContext> options) : base(options)
        {

        }

        public DbSet<BookEntity> Books { get; set; }
    }
}
