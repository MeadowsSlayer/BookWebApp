namespace BookWebApp.Server.Contracts
{
    public record BooksRequest(
        string Title,
        string Description,
        string Author,
        IFormFile CoverImageFile
        //string CoverImageUrl,
        );
}
