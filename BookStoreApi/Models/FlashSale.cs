namespace BookStoreApi.Models
{
    public class FlashSale
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime EndsAt { get; set; }

        public ICollection<FlashSaleItem> Items { get; set; } = new List<FlashSaleItem>();
    }
}
