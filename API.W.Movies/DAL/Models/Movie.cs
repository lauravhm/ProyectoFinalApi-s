using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models
{
    public class Movie : AuditBase
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int Duration { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(10)]
        public string Clasification { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        // 🔥 Foreign key
        public int CategoryId { get; set; }

        // 🔥 Navigation property
        public Category? Category { get; set; }
    }
}
