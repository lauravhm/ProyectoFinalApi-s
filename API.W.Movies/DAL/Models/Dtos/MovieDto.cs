namespace API.W.Movies.DAL.Models.Dtos
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string? Description { get; set; }
        public string Clasification { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        // 🔥 Se llena con el JOIN
        public string? CategoryName { get; set; }
    }
}
