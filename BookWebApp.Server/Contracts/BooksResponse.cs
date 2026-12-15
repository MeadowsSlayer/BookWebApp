namespace BookWebApp.Server.Contracts
{
    public record BooksResponse(
        Guid Id,
        string Title,
        string Description,
        string Author,
        string CoverImageUrl
        );
}
