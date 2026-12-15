using BookWebApp.Core.Models;
using BookWebApp.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookWebApp.DataAccess.Configutrations
{
    public class BookConfiguration : IEntityTypeConfiguration<BookEntity>
    {
        public void Configure(EntityTypeBuilder<BookEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(b => b.Title)
                .HasMaxLength(Book.MAX_TITLE_LENGTH)
                .IsRequired();

            builder.Property(b => b.Description)
                .HasMaxLength(Book.MAX_DESC_LENGTH)
                .IsRequired();

            builder.Property(b => b.Author)
                .HasMaxLength(Book.MAX_AUTHOR_LENGTH)
                .IsRequired();

            builder.Property(b => b.CoverImageUrl);
        }
    }
}
