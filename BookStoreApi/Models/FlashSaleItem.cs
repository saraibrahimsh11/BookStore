using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreApi.Models
{
    [PrimaryKey(nameof(FlashSaleId) , nameof(BookId))]
    public class FlashSaleItem
    {
        public int FlashSaleId { get; set; }
        [ForeignKey(nameof(FlashSaleId))]
        public FlashSale FlashSale { get; set; }

        public int BookId { get; set; }
        [ForeignKey(nameof(BookId))]
        public Book Book { get; set; }

        public decimal SalePrice { get; set; }
        public int QuantityLeft { get; set; }
    }
}
