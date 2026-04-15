namespace BaseIntroductionHomeTask1.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        public string SupplierName { get; set; } // Placeholder for display purposes.
        public Category Category { get; set; }
    }
}
