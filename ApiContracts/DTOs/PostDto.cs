namespace ApiContracts.DTOs
{
    public class PostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;  // Changed from Content to Body
        public int UserId { get; set; }                   // Changed from AuthorId to UserId
        // Removed CreatedAt since your Post entity doesn't have it
    }
}