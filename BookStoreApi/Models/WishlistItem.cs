using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreApi.Models
{
    public class WishlistItem
    {
        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; }

        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }
    }
}
