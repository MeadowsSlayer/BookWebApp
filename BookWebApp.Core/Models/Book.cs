namespace BookWebApp.Core.Models
{
    public class Book
    {
        public const int MAX_TITLE_LENGTH = 300;
        public const int MAX_DESC_LENGTH = 3000;
        public const int MAX_AUTHOR_LENGTH = 200;

        private Book(Guid id, string title, string desc, string author, string cover_url)
        {
            if (string.IsNullOrEmpty(cover_url))
            {
                cover_url = "blank_book_cover.jpg";
            }
            Id = id; Title = title; Description = desc; Author = author; CoverImageUrl = cover_url;
        }

        public Guid Id { get; }
        public string Title { get; } = string.Empty;
        public string Description { get; } = string.Empty;
        public string Author { get; } = string.Empty;
        public string CoverImageUrl { get; } = string.Empty;

        public static (Book book, string error) Create(Guid id, string title, string desc, string author, string cover_url)
        {
            var error = GetError(title, desc, author);

            var book = new Book(id, title, desc, author, cover_url);

            return (book, error);
        }

        private static string GetError(string title, string desc, string author)
        {
            if (string.IsNullOrEmpty(title))
            {
                return "Book Title cannot be empty";
            }
            else if (title.Length > MAX_TITLE_LENGTH)
            {
                return "Book Title cannot be longer than " + MAX_DESC_LENGTH.ToString();
            }

            if (string.IsNullOrEmpty(desc))
            {
                return "Description cannot be empty";
            }
            else if (desc.Length > MAX_DESC_LENGTH)
            {
                return "Description cannot be longer than " + MAX_DESC_LENGTH.ToString();
            }

            if (string.IsNullOrEmpty(author))
            {
                return "Author's name cannot be empty";
            }
            else if (author.Length > MAX_DESC_LENGTH)
            {
                return "Author's name cannot be longer than " + MAX_AUTHOR_LENGTH.ToString();
            }

            return string.Empty;
        }
    }
}
