using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreApi.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; } 
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; } 

        public string UserId { get; set; }
        public ApplicationUser User { get; set; } 
    }
}
