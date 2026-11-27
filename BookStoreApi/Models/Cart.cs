using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreApi.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
