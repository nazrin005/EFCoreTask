namespace EFCoreTask.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ImageURL { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
    }
}
