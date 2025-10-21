namespace ApiContracts.DTOs
{
    public class CreatePostDto
    {
        public required string Title { get; set; }
        public required string Body { get; set; }         // Changed from Content to Body
        public required int UserId { get; set; }          // Changed from AuthorId to UserId
    }
}